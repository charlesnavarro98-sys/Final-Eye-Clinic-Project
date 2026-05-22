using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Eye_Clinic_Management_System
{
    public partial class ReceptionistSales : Form
    {
        private int currentUserID;
        private string currentFirstName = string.Empty;
        private string currentLastName = string.Empty;
        private string currentRole = "Receptionist";

        // MS Access connection string (ACE OLEDB provider) — same DB as other forms
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        // In-memory table used by dataGridView1 for added items
        private DataTable salesTable;

        private void SetActiveButton(Button btn)
        {
            var navButtons = new[] { button4, button1, button3 };
            foreach (var b in navButtons)
            {
                b.BackColor = ColorTranslator.FromHtml("#1e3a5f");
                b.ForeColor = ColorTranslator.FromHtml("#b8d0ea");
            }

            btn.BackColor = ColorTranslator.FromHtml("#163050");
            btn.ForeColor = Color.White;

            var navPanel = btn.Parent;
            if (navPanel == null) return;

            // Remove old indicator
            var old = navPanel.Controls["activeIndicator"];
            if (old != null) navPanel.Controls.Remove(old);

            var indicator = new Panel
            {
                Size = new Size(5, btn.Height),
                Location = new Point(0, btn.Top),   // left edge, same Y as button
                BackColor = Color.FromArgb(74, 158, 255),
                Name = "activeIndicator"
            };

            navPanel.Controls.Add(indicator);
            navPanel.Controls.SetChildIndex(indicator, 0); // force to front
            indicator.BringToFront();
            indicator.Visible = true;
            indicator.Refresh();
        }

        // Price list (₱)
        private readonly Dictionary<string, decimal> priceList = new()
        {
            ["Prescription glasses"] = 2500m,
            ["Reading glasses"] = 800m,
            ["Fashion frames (without prescription)"] = 1200m,
            ["Single vision lenses"] = 1500m,
            ["Progressive lenses"] = 4000m,
            ["Bifocal lenses"] = 2500m
        };

        private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }
        public ReceptionistSales()
        {
            InitializeComponent();

            // wire load and controls
            this.Load += ReceptionistSales_Load;
            button6.Click += button6_Click; // +Add Item

            // Cancel, Complete Sale wiring (Designer buttons)
            button5.Click += button5_Click;   // Cancel
            button10.Click += button10_Click; // Complete Sale

            // allow Delete key to clear selected row
            dataGridView1.KeyDown += dataGridView1_KeyDown;
        }

        // new constructor that accepts firstName and updates the welcome label
        public ReceptionistSales(string firstName)
        {
            InitializeComponent();
            currentFirstName = firstName ?? string.Empty;
            if (label10 != null)
                label10.Text = string.IsNullOrEmpty(currentFirstName) ? "Welcome, " : $"Welcome, {currentFirstName}!";

            // wire load and controls
            this.Load += ReceptionistSales_Load;
            button6.Click += button6_Click; // +Add Item
            button5.Click += button5_Click;   // Cancel
            button10.Click += button10_Click; // Complete Sale
            dataGridView1.KeyDown += dataGridView1_KeyDown;
        }

        public ReceptionistSales(
    int userID,
    string firstName,
    string lastName
)
        {
            InitializeComponent();

            currentUserID = userID;

            currentFirstName = firstName ?? string.Empty;

            currentLastName = lastName ?? string.Empty;

            if (label10 != null)
            {
                label10.Text =
                    string.IsNullOrEmpty(currentFirstName)
                    ? "Welcome, "
                    : $"Welcome, {currentFirstName}!";
            }

            // wire load and controls
            this.Load += ReceptionistSales_Load;

            button6.Click += button6_Click;

            button5.Click += button5_Click;

            button10.Click += button10_Click;

            dataGridView1.KeyDown += dataGridView1_KeyDown;
        }

        private void ReceptionistSales_Load(object? sender, EventArgs e)
        {
            // populate patients into comboBox2
            LoadPatientsIntoComboBox();

            // ensure product list matches requested set (override Designer items to be exact)
            comboBox3.Items.Clear();
            comboBox3.Items.AddRange(new object[]
            {
                "Prescription glasses",
                "Reading glasses",
                "Fashion frames (without prescription)",
                "Single vision lenses",
                "Progressive lenses",
                "Bifocal lenses"
            });

            // populate quantity options up to 100
            comboBox4.Items.Clear();
            for (int i = 1; i <= 100; i++)
                comboBox4.Items.Add(i.ToString());

            // default selections
            if (comboBox3.Items.Count > 0) comboBox3.SelectedIndex = 0;
            if (comboBox4.Items.Count > 0) comboBox4.SelectedIndex = 0;

            // prepare the in-memory sales table and bind to grid
            salesTable = new DataTable();
            salesTable.Columns.Add("Product", typeof(string));
            salesTable.Columns.Add("Qty", typeof(int));
            salesTable.Columns.Add("UnitPrice", typeof(decimal));
            salesTable.Columns.Add("Subtotal", typeof(decimal));
            // optional context columns
            salesTable.Columns.Add("Patient", typeof(string));
            salesTable.Columns.Add("Date", typeof(DateTime));

            dataGridView1.DataSource = salesTable;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // format currency columns
            if (dataGridView1.Columns["UnitPrice"] != null)
                dataGridView1.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
            if (dataGridView1.Columns["Subtotal"] != null)
                dataGridView1.Columns["Subtotal"].DefaultCellStyle.Format = "C2";

            // add context menu for clearing selected row
            var ctx = new ContextMenuStrip();
            var miClear = new ToolStripMenuItem("Clear Selected Row");
            miClear.Click += (_, __) => ClearSelectedRow();
            ctx.Items.Add(miClear);
            dataGridView1.ContextMenuStrip = ctx;
        }

        private void LoadPatientsIntoComboBox()
        {
            try
            {
                using var conn = new OleDbConnection(connectionString);
                const string sql = "SELECT FullName FROM [Patients] ORDER BY FullName";
                using var adapter = new OleDbDataAdapter(sql, conn);
                var dt = new DataTable();
                adapter.Fill(dt);

                // If FullName column exists, bind it. Otherwise fallback to first column.
                if (dt.Columns.Contains("FullName"))
                {
                    comboBox2.DataSource = dt;
                    comboBox2.DisplayMember = "FullName";
                    comboBox2.ValueMember = "FullName";
                }
                else if (dt.Columns.Count > 0)
                {
                    comboBox2.DataSource = dt;
                    comboBox2.DisplayMember = dt.Columns[0].ColumnName;
                    comboBox2.ValueMember = dt.Columns[0].ColumnName;
                }
                else
                {
                    comboBox2.Items.Clear();
                }

                if (comboBox2.Items.Count > 0)
                    comboBox2.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load patients: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object? sender, EventArgs e)
        {
            // +Add Item: validate and add a row to the in-memory table including unit price and subtotal
            var patient = comboBox2.SelectedItem switch
            {
                DataRowView drv when drv.Row.Table.Columns.Contains("FullName") => drv["FullName"]?.ToString() ?? string.Empty,
                string s => s,
                _ => comboBox2.Text
            };

            if (string.IsNullOrWhiteSpace(patient))
            {
                MessageBox.Show("Select a patient before adding an item.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var product = comboBox3.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(product))
            {
                MessageBox.Show("Select a product.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(comboBox4.Text, out int qty) || qty <= 0 || qty > 100)
            {
                MessageBox.Show("Select a valid quantity (1-100).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var date = dateTimePicker1.Value.Date;

            decimal unitPrice = GetUnitPrice(product);
            if (unitPrice <= 0)
            {
                MessageBox.Show("Unit price for selected product is not defined.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal subtotal = unitPrice * qty;

            salesTable.Rows.Add(product, qty, unitPrice, subtotal, patient, date);

            // ensure currency format applied (in case columns were created after binding)
            if (dataGridView1.Columns["UnitPrice"] != null)
                dataGridView1.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
            if (dataGridView1.Columns["Subtotal"] != null)
                dataGridView1.Columns["Subtotal"].DefaultCellStyle.Format = "C2";
        }

        private decimal GetUnitPrice(string product)
        {
            if (string.IsNullOrWhiteSpace(product))
                return 0m;

            // direct match
            if (priceList.TryGetValue(product, out var price))
                return price;

            // relaxed matching: remove parenthesis content and compare startswith/contains
            var normalized = product.ToLowerInvariant();
            foreach (var kv in priceList)
            {
                if (normalized.Contains(kv.Key.ToLowerInvariant()) || kv.Key.ToLowerInvariant().Contains(normalized))
                    return kv.Value;
            }

            return 0m;
        }

        // Cancel button — empties all inputs and the current in-memory cart
        private void button5_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Clear all inputs and current items?", "Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            // Clear entry fields
            comboBox2.SelectedIndex = -1;
            comboBox2.Text = string.Empty;
            if (comboBox3.Items.Count > 0) comboBox3.SelectedIndex = 0;
            if (comboBox4.Items.Count > 0) comboBox4.SelectedIndex = 0;
            dateTimePicker1.Value = DateTime.Now;

            // Clear grid / sales table
            salesTable?.Clear();
        }

        // Clear selected row from the grid (used by context menu and Delete key)
        private void ClearSelectedRow()
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select a row to clear.", "Clear Row", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var drv = dataGridView1.CurrentRow.DataBoundItem as DataRowView;
            if (drv != null)
            {
                drv.Row.Delete();
            }
            else
            {
                // fallback: remove by index
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
            }
        }

        // Clear button handler referenced by Designer
        private void button2_Click(object sender, EventArgs e)
        {
            ClearSelectedRow();
        }

        // Delete key support to clear highlighted row
        private void dataGridView1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                ClearSelectedRow();
                e.Handled = true;
            }
        }

        // Complete Sale — insert all rows from salesTable into Products table in the database
        // Complete Sale — insert all rows from salesTable into Products table in the database
        private void button10_Click(object? sender, EventArgs e)
        {
            if (salesTable == null || salesTable.Rows.Count == 0)
            {
                MessageBox.Show("There are no items to complete.", "Complete Sale",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Complete sale and save items to database?", "Complete Sale",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var conn = new OleDbConnection(connectionString);
                conn.Open();

                // ── Step 1: Stock check ───────────────────────────────────────────
                var insufficientItems = new List<string>();

                foreach (DataRow row in salesTable.Rows)
                {
                    if (row.RowState == DataRowState.Deleted) continue;

                    var product = row.Field<string>("Product") ?? string.Empty;
                    var qtyNeeded = row.Field<int>("Qty");

                    using var checkCmd = conn.CreateCommand();
                    checkCmd.CommandText =
                        "SELECT [StockRemaining] FROM [Inventory] " +
                        "WHERE LCase([ProductName]) = LCase(?)";
                    checkCmd.Parameters.AddWithValue("p1", product);

                    var result = checkCmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        insufficientItems.Add($"• {product} — not found in Inventory");
                    else
                    {
                        int stock = Convert.ToInt32(result);
                        if (stock < qtyNeeded)
                            insufficientItems.Add($"• {product} — only {stock} in stock, {qtyNeeded} requested");
                    }
                }

                if (insufficientItems.Count > 0)
                {
                    MessageBox.Show(
                        "Insufficient stock for:\n\n" + string.Join("\n", insufficientItems),
                        "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ── Step 2: Discover Products table columns ───────────────────────
                var availableCols = GetTableColumns(conn, "Products");
                if (availableCols.Count == 0)
                {
                    MessageBox.Show("Table 'Products' not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var mapping = new Dictionary<string, string?>
                {
                    ["Product"] = FindColumn(availableCols, new[] { "ProductName", "Product", "Item", "Name", "Description" }),
                    ["Quantity"] = FindColumn(availableCols, new[] { "Quantity", "Qty", "QTY" }),
                    ["UnitPrice"] = FindColumn(availableCols, new[] { "Price", "UnitPrice", "Unit_Price" }),
                    ["Subtotal"] = FindColumn(availableCols, new[] { "Subtotal", "Sub_Total", "Total" }),
                    ["PatientName"] = FindColumn(availableCols, new[] { "Patient" }),
                    ["SaleDate"] = FindColumn(availableCols, new[] { "Date Added", "DateAdded", "Date", "SaleDate" }),
                };

                // ── Step 3: Payment method per row ────────────────────────────────
                string refNo = "EC-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                using var trans = conn.BeginTransaction();
                try
                {
                    foreach (DataRow row in salesTable.Rows)
                    {
                        if (row.RowState == DataRowState.Deleted) continue;

                        var product = row.Field<string>("Product") ?? string.Empty;
                        var qtyNeeded = row.Field<int>("Qty");
                        var unitPrice = row.Field<decimal>("UnitPrice");
                        var subtotal = row.Field<decimal>("Subtotal");
                        var patient = row.Field<string>("Patient") ?? string.Empty;
                        var date = row.Field<DateTime>("Date");

                        // ── Show payment method dialog per item ───────────────────
                        using (PaymentMethodForm methodForm = new PaymentMethodForm())
                        {
                            methodForm.Text = $"Payment for: {product}";
                            if (methodForm.ShowDialog(this) != DialogResult.OK)
                            {
                                trans.Rollback();
                                MessageBox.Show("Sale cancelled.", "Cancelled",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            if (methodForm.ChosenMethod == PaymentMethod.Online)
                            {
                                using (QRCodeForm qrForm = new QRCodeForm(product, qtyNeeded, subtotal, refNo))
                                    qrForm.ShowDialog(this);
                            }
                            else
                            {
                                ReceiptGenerator.GenerateAndOpen(
                                    product, qtyNeeded, unitPrice, subtotal, refNo, patient);
                            }
                        }

                        // ── Insert sale record ────────────────────────────────────
                        var cols = new List<string>();
                        var values = new List<object>();

                        void AddIfMapped(string logical, object? value)
                        {
                            if (mapping.TryGetValue(logical, out var actual) && !string.IsNullOrEmpty(actual))
                            {
                                cols.Add(actual!);
                                values.Add(value ?? DBNull.Value);
                            }
                        }

                        AddIfMapped("Product", product);
                        AddIfMapped("Quantity", qtyNeeded);
                        AddIfMapped("UnitPrice", unitPrice);
                        AddIfMapped("Subtotal", subtotal);
                        AddIfMapped("PatientName", patient);
                        AddIfMapped("SaleDate", date);

                        if (cols.Count > 0)
                        {
                            using var insCmd = conn.CreateCommand();
                            insCmd.Transaction = trans;
                            var columnList = string.Join(", ", cols.Select(c => $"[{c}]"));
                            var placeholders = string.Join(", ", Enumerable.Range(0, cols.Count).Select(_ => "?"));
                            insCmd.CommandText = $"INSERT INTO [Products] ({columnList}) VALUES ({placeholders})";
                            for (int i = 0; i < values.Count; i++)
                                insCmd.Parameters.AddWithValue($"p{i + 1}", values[i]);
                            insCmd.ExecuteNonQuery();
                        }

                        // ── Deduct inventory ──────────────────────────────────────
                        using var deductCmd = conn.CreateCommand();
                        deductCmd.Transaction = trans;
                        deductCmd.CommandText =
                            "UPDATE [Inventory] SET [StockRemaining] = [StockRemaining] - ? " +
                            "WHERE LCase([ProductName]) = LCase(?)";
                        deductCmd.Parameters.AddWithValue("p1", qtyNeeded);
                        deductCmd.Parameters.AddWithValue("p2", product);
                        deductCmd.ExecuteNonQuery();
                    }

                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }

                MessageBox.Show("Sale completed successfully!", "Complete Sale",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                salesTable.Clear();
            }
            catch (OleDbException dbEx)
            {
                MessageBox.Show($"Database error: {dbEx.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // helper: get table column names (case-insensitive set)
        private static HashSet<string> GetTableColumns(OleDbConnection conn, string tableName)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                // restrictions: {catalog, owner, table, column}
                var restrictions = new string[4];
                restrictions[2] = tableName;
                var schema = conn.GetSchema("Columns", restrictions);
                foreach (DataRow r in schema.Rows)
                {
                    var col = r["COLUMN_NAME"]?.ToString();
                    if (!string.IsNullOrEmpty(col))
                        set.Add(col);
                }
            }
            catch
            {
                // ignore - return what we have
            }
            return set;
        }

        // helper: find first candidate present in columns set
        private static string? FindColumn(HashSet<string> columns, IEnumerable<string> candidates)
        {
            foreach (var c in candidates)
            {
                if (columns.Contains(c))
                    return c;
            }

            // try heuristic: contains substring
            var lower = columns.ToList();
            foreach (var cand in candidates)
            {
                var lowCand = cand.ToLowerInvariant();
                var found = lower.FirstOrDefault(col => col.ToLowerInvariant().Contains(lowCand) || lowCand.Contains(col.ToLowerInvariant()));
                if (found != null)
                    return found;
            }

            return null;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ReceptionistPatient form8 =
                new ReceptionistPatient(
                    currentUserID,
                    currentFirstName,
                    currentLastName
                );

            form8.Show();

            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ReceptionistSales form9 =
    new ReceptionistSales(
        currentUserID,
        currentFirstName,
        currentLastName
    );

            form9.Show();

            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ReceptionistSearch form10 =
    new ReceptionistSearch(
        currentUserID,
        currentFirstName,
        currentLastName
    );

            form10.Show();

            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Login form1 = new Login();
            form1.Show();
            this.Hide(); // hides this form
        }

        // If you need to react to patient selection, implement logic here.
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            // optional: preload patient-specific defaults
        }

        private void ReceptionistSales_Load_1(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None; // IMPORTANT
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));

            SetActiveButton(button1);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ReceptionistInventory form11 =
    new ReceptionistInventory(
        currentUserID,
        currentFirstName,
        currentLastName
    );

            form11.Show();

            this.Hide();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button10_Click_1(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            ChatModule chat = new ChatModule(
                currentUserID,
                currentRole,
                currentFirstName + " " + currentLastName
            );

            chat.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            NotificationsForm notif =
    new NotificationsForm(
    currentUserID,
    currentFirstName,
    currentLastName,
    currentRole);

            notif.Show();
        }
    }
}
