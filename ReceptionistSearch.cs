using System;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Eye_Clinic_Management_System
{
    public partial class ReceptionistSearch : Form
    {
        private int currentUserID;
        private string currentFirstName = string.Empty;
        private string currentLastName = string.Empty;
        private string currentRole = "Receptionist";

        // MS Access connection string (ACE OLEDB provider) — same DB as other forms
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        public ReceptionistSearch()
        {
            InitializeComponent();
            if (label10 != null)
                label10.Text = "Welcome, ";

            // wire search buttons
            button2.Click += SearchPatient_Click;
            button6.Click += SearchPatient_Click;

        }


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

        // New constructor that accepts first name and updates the welcome label
        public ReceptionistSearch(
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

            button2.Click += SearchPatient_Click;
            button6.Click += SearchPatient_Click;
        }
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

        // Shared handler that dispatches either patient lookup or product date-range lookup.
        private void SearchPatient_Click(object? sender, EventArgs e)
        {
            // If the caller is the date-range Search button (button2) perform product/date search.
            // Otherwise, if textbox has a name, perform patient search.
            if (sender == button2)
            {
                SearchProductsByDateRange();
                return;
            }

            // If sender is the top search (button6) but textbox is empty, treat as product search only if date pickers have values.
            string fullName = textBox1?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Enter the patient's full name to search, or use the date range Search button to query products.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Otherwise do patient lookup
            SearchPatientByFullname(fullName);
        }

        private void SearchPatientByFullname(string fullName)
        {
            try
            {
                using var conn = new OleDbConnection(connectionString);
                using var cmd = conn.CreateCommand();

                // Exact full-name match, case-insensitive using UCase()
                cmd.CommandText = "SELECT UserID, Fullname, DateOfBirth, ContactNumber, Address, Email FROM [Patients] WHERE UCase([Fullname]) = UCase(?)";
                cmd.Parameters.AddWithValue("p1", fullName);

                using var adapter = new OleDbDataAdapter(cmd);
                var table = new DataTable();
                adapter.Fill(table);

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("Patient does not exist or has been typed incorrectly", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView1.DataSource = null;
                    return;
                }

                dataGridView1.DataSource = table;

                // Ensure columns appear in the exact order requested
                var desiredOrder = new[] { "UserID", "Fullname", "DateOfBirth", "ContactNumber", "Address", "Email" };
                for (int i = 0; i < desiredOrder.Length; i++)
                {
                    if (dataGridView1.Columns.Contains(desiredOrder[i]))
                        dataGridView1.Columns[desiredOrder[i]].DisplayIndex = i;
                }

                // friendly column sizing
                foreach (DataGridViewColumn c in dataGridView1.Columns)
                    c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search failed: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Search products in Products table between dateTimePicker1 and dateTimePicker2 and show in dataGridView2
        private void SearchProductsByDateRange()
        {
            var start = dateTimePicker1.Value.Date;
            var end = dateTimePicker2.Value.Date;
            if (end < start)
            {
                MessageBox.Show("The end date must be the same or later than the start date.", "Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var conn = new OleDbConnection(connectionString);
                conn.Open();

                // discover Products table columns
                var columns = GetTableColumns(conn, "Products");
                if (columns.Count == 0)
                {
                    MessageBox.Show("Products table not found or has no columns. Verify the database schema.", "Search Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // find suitable column names
                string? productCol = FindColumn(columns, new[] { "Product", "ProductName", "Name", "Item", "Description" });
                string? priceCol = FindColumn(columns, new[] { "Price", "UnitPrice", "Unit_Price", "Amount" });
                string? qtyCol = FindColumn(columns, new[] { "Quantity", "Qty", "QTY", "Amount" });
                string? dateCol = FindColumn(columns, new[] { "DateAdded", "Date", "SaleDate", "TransactionDate", "Sale_Date", "Date_Added" });

                if (dateCol == null)
                {
                    MessageBox.Show("Could not find a date column in Products table (expected names: DateAdded, Date, SaleDate, TransactionDate).", "Search Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Build SELECT. If specific columns missing, still select available ones.
                var selectList = new System.Text.StringBuilder();
                void AppendSelect(string actualName, string alias)
                {
                    if (selectList.Length > 0) selectList.Append(", ");
                    selectList.Append($"[{actualName}] AS [{alias}]");
                }

                if (productCol != null) AppendSelect(productCol, "ProductName");
                if (priceCol != null) AppendSelect(priceCol, "Price");
                if (qtyCol != null) AppendSelect(qtyCol, "Quantity");
                AppendSelect(dateCol, "DateAdded"); // dateCol always present

                string sql = $"SELECT {selectList} FROM [Products] WHERE [{dateCol}] >= ? AND [{dateCol}] <= ? ORDER BY [{dateCol}]";

                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;

                // Use explicit OleDbParameter with OleDbType.Date to avoid provider type inference issues
                var p1 = new OleDbParameter("p1", OleDbType.Date) { Value = start };
                var p2 = new OleDbParameter("p2", OleDbType.Date) { Value = end.AddDays(1).AddTicks(-1) }; // inclusive end of day
                cmd.Parameters.Add(p1);
                cmd.Parameters.Add(p2);

                using var adapter = new OleDbDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No products found in the specified date range.", "Search Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView2.DataSource = null;
                    return;
                }

                dataGridView2.DataSource = dt;

                // Ensure columns order ProductName, Price, Quantity, DateAdded if present
                var desired = new[] { "ProductName", "Price", "Quantity", "DateAdded" };
                int displayIndex = 0;
                foreach (var d in desired)
                {
                    if (dataGridView2.Columns.Contains(d))
                    {
                        dataGridView2.Columns[d].DisplayIndex = displayIndex++;
                        if (d == "Price")
                            dataGridView2.Columns[d].DefaultCellStyle.Format = "C2";
                    }
                }

                dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Product search failed: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // helper: get table column names (case-insensitive set)
        private static HashSet<string> GetTableColumns(OleDbConnection conn, string tableName)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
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
                // ignore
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

            // heuristic: contains substring
            var list = columns.ToList();
            foreach (var cand in candidates)
            {
                var low = cand.ToLowerInvariant();
                var found = list.FirstOrDefault(col => col.ToLowerInvariant().Contains(low) || low.Contains(col.ToLowerInvariant()));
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

        private void button8_Click(object sender, EventArgs e)
        {
            Login form1 = new Login();
            form1.Show();
            this.Hide(); // hides this form
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void ReceptionistSearch_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None; // IMPORTANT
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));

            SetActiveButton(button3);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            dataGridView2.DataSource = null;
            dataGridView2.Rows.Clear();
            dataGridView2.Columns.Clear();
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

        private void button5_Click(object sender, EventArgs e)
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

        private void button9_Click(object sender, EventArgs e)
        {
            ChatModule chat = new ChatModule(
                currentUserID,
                currentRole,
                currentFirstName + " " + currentLastName
            );

            chat.Show();
        }

        private void button10_Click(object sender, EventArgs e)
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
