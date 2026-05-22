using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Runtime.Intrinsics.X86;
using System.Windows.Forms;
using System.Drawing.Drawing2D;


namespace Eye_Clinic_Management_System
{
    public partial class AdminDashboard : Form
    {

        private int currentUserID;
        private string currentFirstName;
        private string currentLastName;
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

        private void SetActiveButton(Button btn)
        {
            var navButtons = new[] { button4, button1, button3, button2, button7 };
            foreach (var b in navButtons)
            {
                b.BackColor = ColorTranslator.FromHtml("#1e3a5f");
                b.ForeColor = ColorTranslator.FromHtml("#b8d0ea");
            }

            btn.BackColor = ColorTranslator.FromHtml("#163050");
            btn.ForeColor = Color.White;

            // Remove old indicator if exists
            var old = panel1.Controls["activeIndicator"];
            if (old != null) panel1.Controls.Remove(old);

            // Create fresh indicator
            var indicator = new Panel
            {
                Size = new Size(4, btn.Height),
                Location = new Point(0, btn.Top),
                BackColor = Color.FromArgb(74, 158, 255),
                Name = "activeIndicator"
            };
            panel1.Controls.Add(indicator);
            indicator.BringToFront();
        }

        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        public AdminDashboard(
    int userID,
    string firstName,
    string lastName)
        {
            InitializeComponent();

            currentUserID = userID;
            currentFirstName = firstName;
            currentLastName = lastName;

            this.Load += AdminDashboard_Load;
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None; // IMPORTANT
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));

            SetupSummaryCard(panel3, "Total Patients", GetCount("SELECT COUNT(*) FROM Patients"), Color.FromArgb(41, 128, 185));
            SetupSummaryCard(panel5, "Total Consultations", GetCount("SELECT COUNT(*) FROM Consultations"), Color.FromArgb(39, 174, 96));
            SetupSummaryCard(panel4, "Total Revenue", GetRevenue(), Color.FromArgb(230, 126, 34), isCurrency: true);
            SetupSummaryCard(panel6, "Items Sold", GetCount("SELECT SUM(Quantity) FROM Products"), Color.FromArgb(142, 68, 173));

            LoadRecentConsultations();
        }

        private void SetupSummaryCard(Panel panel, string title, decimal value, Color color, bool isCurrency = false)
        {
            panel.BackColor = color;
            panel.Controls.Clear();

            var lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Arial", 8.5f, FontStyle.Bold),
                AutoSize = false,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Dock = DockStyle.None,
                Size = new Size(panel.Width - 4, 55),
                Location = new Point(2, 8),
                UseMnemonic = false
            };

            string displayValue = isCurrency
                ? $"₱ {value:N0}"      // plain P instead of ₱ to avoid encoding issues
                : value.ToString("N0");

            var lblValue = new Label
            {
                Text = displayValue,
                ForeColor = Color.White,
                Font = new Font("Arial", 22f, FontStyle.Bold),
                AutoSize = false,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Dock = DockStyle.None,
                Size = new Size(panel.Width - 4, 55),
                Location = new Point(2, 62)
            };

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblValue);
        }
        private decimal GetCount(string sql)
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = new OleDbCommand(sql, conn))
                {
                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    return (result == null || result == DBNull.Value) ? 0 : Convert.ToDecimal(result);
                }
            }
            catch { return 0; }
        }

        private decimal GetRevenue()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = new OleDbCommand("SELECT SUM(Price * Quantity) FROM Products", conn))
                {
                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    return (result == null || result == DBNull.Value) ? 0 : Convert.ToDecimal(result);
                }
            }
            catch { return 0; }
        }

        private void LoadRecentConsultations()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = new OleDbCommand(
                    @"SELECT TOP 5 Patient, DateConsultation, Notes, Optometrist
                      FROM Consultations
                      ORDER BY DateConsultation DESC", conn))
                {
                    var adapter = new OleDbDataAdapter(cmd);
                    var table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridView1.ReadOnly = true;
                    dataGridView1.RowHeadersVisible = false;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.BackgroundColor = Color.White;
                    dataGridView1.BorderStyle = BorderStyle.None;
                    dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10f, FontStyle.Bold);
                    dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 95);
                    dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dataGridView1.DefaultCellStyle.Font = new Font("Arial", 9f);
                    dataGridView1.RowTemplate.Height = 35;

                    if (dataGridView1.Columns.Contains("DateConsultation"))
                        dataGridView1.Columns["DateConsultation"].DefaultCellStyle.Format = "g";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load recent consultations: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowPanel(Panel panelToShow, Button activeBtn)
        {
            patientspanel.Visible = false;
            salespanel.Visible = false;
            consultationspanel.Visible = false;
            reportspanel.Visible = false;

            button4.BackColor = ColorTranslator.FromHtml("#1e3a5f");
            button1.BackColor = ColorTranslator.FromHtml("#1e3a5f");
            button3.BackColor = ColorTranslator.FromHtml("#1e3a5f");
            button2.BackColor = ColorTranslator.FromHtml("#1e3a5f");
            button7.ForeColor = ColorTranslator.FromHtml("#b8d0ea");
            button4.ForeColor = ColorTranslator.FromHtml("#b8d0ea");
            button1.ForeColor = ColorTranslator.FromHtml("#b8d0ea");
            button3.ForeColor = ColorTranslator.FromHtml("#b8d0ea");
            button2.ForeColor = ColorTranslator.FromHtml("#b8d0ea");
            button7.ForeColor = ColorTranslator.FromHtml("#b8d0ea");

            panelToShow.Visible = true;
            activeBtn.BackColor = ColorTranslator.FromHtml("#163050");
            activeBtn.ForeColor = Color.White;
        }

        // ── Navigation ───────────────────────────────────────────────────
        private void button7_Click(object sender, EventArgs e)
        {
            new AdminReports(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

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

        private void button8_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Hide();
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            SetActiveButton(button4);
        }
        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void button11_Click(object sender, EventArgs e)
        {
            new AdminInventory(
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

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}