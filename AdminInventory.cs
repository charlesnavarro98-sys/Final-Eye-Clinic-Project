using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Eye_Clinic_Management_System
{
    public partial class AdminInventory : Form
    {
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        private readonly Dictionary<TextBox, string> productMap;
        private int currentUserID;
        private string currentFirstName;
        private string currentLastName;
        public AdminInventory(
    int userID,
    string firstName,
    string lastName)
        {
            InitializeComponent();

            currentUserID = userID;
            currentFirstName = firstName;
            currentLastName = lastName;

            productMap = new Dictionary<TextBox, string>
    {
        { textBox1, "Bifocal Lenses" },
        { textBox2, "Fashion frames (without prescription)" },
        { textBox4, "Prescription Glasses" },
        { textBox3, "Reading Glasses" },
        { textBox5, "Single vision lenses" },
        { textBox6, "Progressive Lenses" }
    };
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

        private void AdminInventory_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));

            LoadInventoryStock();
            SetRoundedTextBoxes();
            SetRoundedPanels();  // ← add this
        }

        private void SetRoundedPanels()
        {
            foreach (var panel in new[] { panel1, panel4, panel6, panel8, panel10, panel12 })
            {
                panel.Paint += (s, e) =>
                {
                    Graphics g = e.Graphics;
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

                panel.Paint += (s, e) =>
                {
                    Graphics g = e.Graphics;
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
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void label14_Click(object sender, EventArgs e) { }

        private void button11_Click(object sender, EventArgs e)
        {
            new AdminInventory(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            new AdminDashboard(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new AdminPatient(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new AdminConsultation(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new AdminSales(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            new AdminReports(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ChatModule chat = new ChatModule(
                currentUserID,
                currentFirstName,
                currentLastName
            );

            chat.Show();
        }
    }
}