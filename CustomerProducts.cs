using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Eye_Clinic_Management_System
{
    public partial class CustomerProducts : Form
    {
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        private int currentUserID;
        private string currentRole = "Customer";
        private readonly Dictionary<TextBox, string> productMap;
        private readonly string customerFirstName;
        private readonly string customerLastName;



        public CustomerProducts(
    int userID,
    string firstName,
    string lastName
)
        {
            InitializeComponent();

            currentUserID = userID;

            customerFirstName =
                firstName ?? "Customer";

            customerLastName =
                lastName ?? string.Empty;

            label10.Text =
                $"Welcome, {customerFirstName}";

            productMap = new Dictionary<TextBox, string>
    {
        { textBox1, "Bifocal Lenses" },
        { textBox2, "Fashion frames (without prescription)" },
        { textBox4, "Prescription Glasses" },
        { textBox3, "Reading Glasses" },
        { textBox5, "Single vision lenses" },
        { textBox6, "Progressive Lenses" }
    };

            button2.Click += button2_Click;
            button3.Click += button3_Click;
            button5.Click += button5_Click;
            button6.Click += button6_Click;
            button7.Click += button7_Click;
            button9.Click += button9_Click;
        }


        private bool InsertProductRecord(string productName, int quantity, decimal price)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Products 
                    (ProductName, Price, Quantity, [Date Added], Patient) 
                 VALUES 
                    (@productName, @price, @quantity, @dateAdded, @patient)";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        string fullName = $"{customerFirstName} {customerLastName}".Trim();

                        cmd.Parameters.AddWithValue("@productName", productName);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@quantity", quantity);
                        cmd.Parameters.Add("@dateAdded", OleDbType.Date).Value = DateTime.Now;
                        cmd.Parameters.AddWithValue("@patient", fullName);

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving purchase record:\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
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

        private void CustomerProducts_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));

            LoadInventoryStock();
            SetRoundedTextBoxes();
            SetRoundedPanels();
            SetRoundedButtons();
        }

        // ── Purchase button handlers ──────────────────────────────────────────
        private void button2_Click(object sender, EventArgs e)
        {
            HandlePurchase("Bifocal Lenses", textBox1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            HandlePurchase("Fashion frames (without prescription)", textBox2);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            HandlePurchase("Prescription Glasses", textBox4);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            HandlePurchase("Reading Glasses", textBox3);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            HandlePurchase("Single vision lenses", textBox5);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            HandlePurchase("Progressive Lenses", textBox6);
        }

        // ── Core purchase logic ───────────────────────────────────────────────
        private void HandlePurchase(string productName, TextBox stockTextBox)
        {
            // Price map
            var prices = new Dictionary<string, decimal>
            {
                { "Bifocal Lenses",                          2500m },
                { "Fashion frames (without prescription)",   1200m },
                { "Prescription Glasses",                    2500m },
                { "Reading Glasses",                          800m },
                { "Single vision lenses",                   1500m },
                { "Progressive Lenses",                     4000m }
            };

            int currentStock = GetCurrentStock(productName);

            if (currentStock < 0)
            {
                MessageBox.Show("Could not retrieve stock.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (currentStock == 0)
            {
                MessageBox.Show("This product is out of stock.", "Out of Stock",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Step 1: Pick quantity
            using (QuantityPickerForm picker = new QuantityPickerForm(productName, currentStock))
            {
                if (picker.ShowDialog(this) != DialogResult.OK) return;

                int quantity = picker.SelectedQuantity;
                decimal unitPrice = prices.ContainsKey(productName) ? prices[productName] : 0m;
                decimal total = unitPrice * quantity;
                string refNo = "EC-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                // Step 2: Choose payment method
                using (PaymentMethodForm methodForm = new PaymentMethodForm())
                {
                    if (methodForm.ShowDialog(this) != DialogResult.OK) return;

                    // Step 3: Deduct stock
                    int newStock = currentStock - quantity;
                    bool success = UpdateStock(productName, newStock);

                    if (!success)
                    {
                        MessageBox.Show("Failed to update inventory.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // ── Record the purchase in the Products table ──
                    InsertProductRecord(productName, quantity, unitPrice);

                    stockTextBox.Text = $"  {newStock}";

                    // Step 4: Online or Counter
                    if (methodForm.ChosenMethod == PaymentMethod.Online)
                    {
                        using (QRCodeForm qrForm = new QRCodeForm(productName, quantity, total, refNo))
                        {
                            qrForm.ShowDialog(this);
                        }
                    }
                    else
                    {
                        ReceiptGenerator.GenerateAndOpen(
                            productName, quantity, unitPrice, total, refNo);
                    }
                }
            }
        }

        // ── Database helpers ──────────────────────────────────────────────────
        private int GetCurrentStock(string productName)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT [StockRemaining] FROM Inventory WHERE [ProductName] = @name";
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", productName);
                        object result = cmd.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading stock:\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        private bool UpdateStock(string productName, int newStock)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Inventory SET [StockRemaining] = @stock WHERE [ProductName] = @name";
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@stock", newStock);
                        cmd.Parameters.AddWithValue("@name", productName);
                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating stock:\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ── UI helpers ────────────────────────────────────────────────────────
        private void SetRoundedButtons()
        {
            foreach (Button btn in new[]
            {
                button2, button3, button5,
                button6, button7, button9
            })
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.UseVisualStyleBackColor = false;
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;

                int radius = 20;
                GraphicsPath path = GetRoundedRect(
                    new Rectangle(0, 0, btn.Width, btn.Height), radius);
                btn.Region = new Region(path);

                btn.Paint += (s, ev) =>
                {
                    Graphics g = ev.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    Rectangle rect = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
                    using (GraphicsPath roundedPath = GetRoundedRect(rect, radius))
                    using (Pen pen = new Pen(Color.FromArgb(180, 180, 180), 1.5f))
                    {
                        g.DrawPath(pen, roundedPath);
                    }
                };
            }
        }

        private void SetRoundedPanels()
        {
            foreach (var panel in new[] { panel1, panel4, panel6, panel8, panel10, panel12 })
            {
                panel.Paint += (s, ev) =>
                {
                    Graphics g = ev.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                    int radius = 15;
                    using (GraphicsPath path = GetRoundedRect(rect, radius))
                    using (SolidBrush brush = new SolidBrush(panel.BackColor))
                    using (Pen pen = new Pen(Color.FromArgb(180, 180, 180), 1.5f))
                    {
                        g.FillPath(brush, path);
                        g.DrawPath(pen, path);
                    }
                };

                panel.Region = new Region(GetRoundedRect(
                    new Rectangle(0, 0, panel.Width, panel.Height), 15));
            }
        }

        private void LoadInventoryStock()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT [ProductName], [StockRemaining] FROM Inventory";
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string productName = reader["ProductName"].ToString().Trim();
                            int stockRemaining = Convert.ToInt32(reader["StockRemaining"]);
                            string display = $"  {stockRemaining}";

                            foreach (var entry in productMap)
                            {
                                if (string.Equals(entry.Value, productName, StringComparison.OrdinalIgnoreCase))
                                {
                                    entry.Key.Text = display;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory:\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetRoundedTextBoxes()
        {
            foreach (var tb in new[] { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6 })
            {
                tb.BorderStyle = BorderStyle.None;
                tb.BackColor = Color.White;

                Panel panel = new Panel();
                panel.Size = new Size(tb.Width + 10, tb.Height + 10);
                panel.Location = new Point(tb.Left - 5, tb.Top - 5);
                panel.Parent = tb.Parent;
                panel.BackColor = Color.White;

                panel.Paint += (s, ev) =>
                {
                    Graphics g = ev.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                    int radius = 12;
                    using (GraphicsPath path = GetRoundedRect(rect, radius))
                    using (Pen pen = new Pen(Color.FromArgb(180, 180, 180), 1.5f))
                    {
                        g.FillPath(Brushes.White, path);
                        g.DrawPath(pen, path);
                    }
                };

                tb.Parent = panel;
                tb.Location = new Point(5, 5);
                panel.BringToFront();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }

        private void button3_Click_1(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            new Login().Show(); this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            new CustomerProducts(
    currentUserID,
    customerFirstName,
    customerLastName
).Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new CustomerAppointment(
    currentUserID,
    customerFirstName,
    customerLastName
).Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            ChatModule chat = new ChatModule(
                currentUserID,
                currentRole,
                customerFirstName + " " + customerLastName
            );

            chat.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            NotificationsForm notif =
    new NotificationsForm(
    currentUserID,
    customerFirstName,
    customerLastName,
    currentRole);

            notif.Show();
        }
    }
}