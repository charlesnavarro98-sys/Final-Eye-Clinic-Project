using System;
using System.Data.OleDb;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Eye_Clinic_Management_System
{
    public partial class OptometristDashboard : Form
    {
        private string currentFirstName = string.Empty;
        private int currentUserID;
        private string currentLastName = string.Empty;
        private string currentRole = "Optometrist";

        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        public OptometristDashboard()
        {
            InitializeComponent();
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

            var old = navPanel.Controls["activeIndicator"];
            if (old != null) navPanel.Controls.Remove(old);

            var indicator = new Panel
            {
                Size = new Size(5, btn.Height),
                Location = new Point(0, btn.Top),
                BackColor = Color.FromArgb(74, 158, 255),
                Name = "activeIndicator"
            };

            navPanel.Controls.Add(indicator);
            navPanel.Controls.SetChildIndex(indicator, 0);
            indicator.BringToFront();
            indicator.Visible = true;
            indicator.Refresh();
        }

        public OptometristDashboard(
    int userID,
    string firstName,
    string lastName
) : this()
        {
            currentUserID = userID;

            currentFirstName = firstName ?? string.Empty;

            currentLastName = lastName ?? string.Empty;

            if (!string.IsNullOrEmpty(currentFirstName) && label10 != null)
            {
                label10.Text =
                    $"Welcome, {currentFirstName}!";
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

        private void StyleStatLabel(Label lbl, Color topColor, Color bottomColor)
        {
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lbl.TextAlign = ContentAlignment.BottomLeft;
            lbl.Padding = new Padding(12, 0, 8, 10);

            // Clip label to rounded shape
            lbl.Region = new Region(GetRoundedRect(new Rectangle(0, 0, lbl.Width, lbl.Height), 16));

            lbl.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                var rect = new Rectangle(0, 0, lbl.Width - 1, lbl.Height - 1);
                int radius = 16;

                // Gradient background
                using (var path = GetRoundedRect(rect, radius))
                using (var brush = new LinearGradientBrush(rect, topColor, bottomColor, 130f))
                    g.FillPath(brush, path);

                // Top gloss sheen
                var glossRect = new Rectangle(4, 4, lbl.Width - 8, lbl.Height / 2);
                using (var glossPath = GetRoundedRect(glossRect, radius - 4))
                using (var glossBrush = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                    g.FillPath(glossBrush, glossPath);

                // Subtle inner border
                using (var borderPath = GetRoundedRect(rect, radius))
                using (var pen = new Pen(Color.FromArgb(50, 255, 255, 255), 1f))
                    g.DrawPath(pen, borderPath);

                // Draw text manually
                using (var sf = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Far
                })
                using (var textBrush = new SolidBrush(Color.White))
                {
                    var textRect = new RectangleF(14, 0, lbl.Width - 20, lbl.Height - 8);
                    g.DrawString(lbl.Text, lbl.Font, textBrush, textRect, sf);
                }
            };
        }

        private void OptometristDashboard_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));

            // Style the 3 stat labels as rounded gradient cards
            StyleStatLabel(label3,
                Color.FromArgb(30, 120, 210),
                Color.FromArgb(20, 80, 160));

            StyleStatLabel(label7,
                Color.FromArgb(30, 180, 100),
                Color.FromArgb(20, 130, 70));

            StyleStatLabel(label11,
                Color.FromArgb(130, 60, 180),
                Color.FromArgb(90, 30, 140));

            LoadConsultations();
            LoadTodayCount();
            LoadMonthCount();
            LoadTotalCount();

            SetActiveButton(button4);
        }

        private void LoadConsultations()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT UserID, Patient, DateConsultation, Notes, Optometrist
                                        FROM   Consultations
                                        WHERE  Optometrist = ?
                                        ORDER  BY DateConsultation DESC";

                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = currentFirstName;

                    var adapter = new OleDbDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    if (dataGridView1.Columns.Contains("DateConsultation"))
                        dataGridView1.Columns["DateConsultation"].DefaultCellStyle.Format = "g";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load consultations: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTotalCount()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT COUNT(*)
                        FROM   Consultations
                        WHERE  Optometrist = ?";

                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = currentFirstName;

                    conn.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    label11.Text = $"{count} Total Consultation{(count != 1 ? "s" : "")}";
                    label11.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
                    label11.Invalidate();
                }
            }
            catch (Exception ex)
            {
                label11.Text = "0 Total Consultations";
                label11.Invalidate();
                MessageBox.Show($"Failed to load total count: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTodayCount()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT COUNT(*)
                        FROM   Consultations
                        WHERE  Optometrist = ?
                          AND  DateValue(DateConsultation) = DateValue(Now())";

                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = currentFirstName;

                    conn.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    label3.Text = $"{count} Consultation{(count != 1 ? "s" : "")} Today";
                    label3.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
                    label3.Invalidate();
                }
            }
            catch (Exception ex)
            {
                label3.Text = "0 Consultations Today";
                label3.Invalidate();
                MessageBox.Show($"Failed to load today's count: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMonthCount()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT COUNT(*)
                        FROM   Consultations
                        WHERE  Optometrist = ?
                          AND  Month(DateConsultation) = Month(Now())
                          AND  Year(DateConsultation)  = Year(Now())";

                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = currentFirstName;

                    conn.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    label7.Text = $"{count} Consultation{(count != 1 ? "s" : "")} This Month";
                    label7.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
                    label7.Invalidate();
                }
            }
            catch (Exception ex)
            {
                label7.Text = "0 Consultations This Month";
                label7.Invalidate();
                MessageBox.Show($"Failed to load month's count: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Navigation
        private void button4_Click(object sender, EventArgs e)
        {
            LoadConsultations();
            LoadTodayCount();
            LoadMonthCount();
            LoadTotalCount();
            SetActiveButton(button4);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new OptometristConsultations(
    currentUserID,
    currentFirstName,
    currentLastName
).Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new OptometristPrescriptions(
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

        private void button8_Click_1(object sender, EventArgs e)
        {
            new Login().Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            var scheduleForm = new SetScheduleForm(currentFirstName);
            scheduleForm.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ChatModule chat = new ChatModule(
                currentUserID,
                currentRole,
                currentFirstName + " " + currentLastName
            );

            chat.Show();

        }

        private void button6_Click(object sender, EventArgs e)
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