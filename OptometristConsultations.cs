using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;

namespace Eye_Clinic_Management_System
{
    public partial class OptometristConsultations : Form
    {
        private string currentFirstName = string.Empty;
        private int currentUserID;
        private string currentLastName = string.Empty;
        private string currentRole = "Optometrist";

        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        public OptometristConsultations()
        {
            InitializeComponent();

            button6.Click += button6_Click;
            button5.Click += button5_Click;
            textBox2.KeyDown += TextBox2_KeyDown;

            StyleTextBox(textBox2);
            StyleButton(button6,
                Color.FromArgb(30, 120, 210),
                Color.FromArgb(20, 80, 160),
                "Save");
            StyleButton(button5,
                Color.FromArgb(90, 100, 115),
                Color.FromArgb(60, 70, 82),
                "Clear");

            LoadPatientsIntoComboBox();
            LoadConsultations();
        }

        // ── Rounded TextBox via owner-draw panel wrapper ──────────────────────
        private void StyleTextBox(TextBox tb)
        {
            tb.BorderStyle = BorderStyle.None;
            tb.Font = new Font("Segoe UI", 10f);
            tb.BackColor = Color.FromArgb(245, 248, 252);
            tb.ForeColor = Color.FromArgb(30, 40, 55);

            // Wrap the textbox in a rounded panel
            var wrapper = new Panel
            {
                Size = new Size(tb.Width + 20, tb.Height + 16),
                Location = new Point(tb.Left - 10, tb.Top - 8),
                BackColor = Color.Transparent,
                Cursor = Cursors.IBeam
            };

            var parent = tb.Parent;
            if (parent == null) return;

            parent.Controls.Add(wrapper);
            wrapper.BringToFront();

            // Move textbox inside wrapper
            tb.Parent = wrapper;
            tb.Location = new Point(14, 9);
            tb.Width = wrapper.Width - 28;
            tb.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;

            wrapper.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                var rect = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1);

                // White fill
                using (var path = GetRoundedRect(rect, 10))
                using (var fill = new SolidBrush(Color.FromArgb(245, 248, 252)))
                    g.FillPath(fill, path);

                // Border — changes color on focus
                var borderColor = tb.Focused
                    ? Color.FromArgb(30, 120, 210)
                    : Color.FromArgb(200, 210, 225);

                using (var path = GetRoundedRect(rect, 10))
                using (var pen = new Pen(borderColor, 1.5f))
                    g.DrawPath(pen, path);
            };

            // Redraw border on focus/leave
            tb.Enter += (s, e) => wrapper.Invalidate();
            tb.Leave += (s, e) => wrapper.Invalidate();

            wrapper.Click += (s, e) => tb.Focus();
        }

        // ── Rounded gradient Button ───────────────────────────────────────────
        private void StyleButton(Button btn, Color topColor, Color bottomColor, string label)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.Transparent; // hide default text; drawn manually
            btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Text = label;

            Color hoverTop = Lighten(topColor, 20);
            Color hoverBot = Lighten(bottomColor, 20);
            Color pressTop = Darken(topColor, 20);
            Color pressBot = Darken(bottomColor, 20);

            bool isHovered = false;
            bool isPressed = false;

            btn.MouseEnter += (s, e) => { isHovered = true; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { isHovered = false; isPressed = false; btn.Invalidate(); };
            btn.MouseDown += (s, e) => { isPressed = true; btn.Invalidate(); };
            btn.MouseUp += (s, e) => { isPressed = false; btn.Invalidate(); };

            btn.Region = new Region(GetRoundedRect(new Rectangle(0, 0, btn.Width, btn.Height), 10));

            btn.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                var rect = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
                int radius = 10;

                Color cTop = isPressed ? pressTop : isHovered ? hoverTop : topColor;
                Color cBot = isPressed ? pressBot : isHovered ? hoverBot : bottomColor;

                // Gradient fill
                using (var path = GetRoundedRect(rect, radius))
                using (var brush = new LinearGradientBrush(rect, cTop, cBot, 90f))
                    g.FillPath(brush, path);

                // Gloss sheen
                var glossRect = new Rectangle(3, 3, btn.Width - 6, btn.Height / 2);
                using (var glossPath = GetRoundedRect(glossRect, radius - 2))
                using (var glossBrush = new SolidBrush(Color.FromArgb(35, 255, 255, 255)))
                    g.FillPath(glossBrush, glossPath);

                // Inner border
                using (var borderPath = GetRoundedRect(rect, radius))
                using (var pen = new Pen(Color.FromArgb(50, 255, 255, 255), 1f))
                    g.DrawPath(pen, borderPath);

                // Draw text
                using (var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                using (var textBrush = new SolidBrush(Color.White))
                {
                    g.DrawString(btn.Text, btn.Font, textBrush,
                        new RectangleF(0, 0, btn.Width, btn.Height), sf);
                }
            };
        }

        // ── Color helpers ─────────────────────────────────────────────────────
        private Color Lighten(Color c, int amount) =>
            Color.FromArgb(
                Math.Min(255, c.R + amount),
                Math.Min(255, c.G + amount),
                Math.Min(255, c.B + amount));

        private Color Darken(Color c, int amount) =>
            Color.FromArgb(
                Math.Max(0, c.R - amount),
                Math.Max(0, c.G - amount),
                Math.Max(0, c.B - amount));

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

        private void TextBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button6_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        public OptometristConsultations(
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

        private void OptometristConsultations_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));
            SetActiveButton(button1);
        }

        // ── Navigation ────────────────────────────────────────────────────────
        private void button4_Click(object sender, EventArgs e)
        {
            new OptometristDashboard(
    currentUserID,
    currentFirstName,
    currentLastName
).Show();
            this.Hide();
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

        // ── Data ──────────────────────────────────────────────────────────────
        private void LoadPatientsIntoComboBox()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var adapter = new OleDbDataAdapter("SELECT Fullname FROM Patients ORDER BY Fullname", conn))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    comboBox2.DataSource = dt;
                    comboBox2.DisplayMember = "Fullname";
                    comboBox2.ValueMember = "Fullname";

                    if (comboBox2.Items.Count > 0)
                        comboBox2.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load patients: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            comboBox2.SelectedIndex = -1;
            comboBox2.Text = string.Empty;
            textBox2.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string patient = string.Empty;
            if (comboBox2.SelectedItem is DataRowView drv)
                patient = drv["Fullname"]?.ToString() ?? string.Empty;
            else
                patient = comboBox2.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(patient))
            {
                MessageBox.Show("Select a patient before saving the consultation.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime consultDate = dateTimePicker1.Value;
            string notes = textBox2.Text?.Trim() ?? string.Empty;
            string optometrist = currentFirstName;

            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO Consultations
                                            (Patient, DateConsultation, Notes, Optometrist)
                                        VALUES (?, ?, ?, ?)";

                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = patient;
                    cmd.Parameters.Add("?", OleDbType.Date).Value = consultDate;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = notes;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = optometrist;

                    conn.Open();
                    int affected = cmd.ExecuteNonQuery();

                    if (affected <= 0)
                    {
                        MessageBox.Show("Failed to save consultation to the database.", "Save Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                LoadConsultations();
                textBox2.Clear();
                MessageBox.Show("Consultation saved.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save consultation: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadConsultations()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var adapter = new OleDbDataAdapter(
                    @"SELECT UserID, Patient, DateConsultation, Notes, Optometrist
                      FROM   Consultations
                      ORDER  BY DateConsultation DESC", conn))
                {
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
                dataGridView1.DataSource = null;
                MessageBox.Show($"Failed to load consultations: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ChatModule chat = new ChatModule(
                currentUserID,
                currentRole,
                currentFirstName + " " + currentLastName
            );

            chat.Show();
        }

        private void button7_Click(object sender, EventArgs e)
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