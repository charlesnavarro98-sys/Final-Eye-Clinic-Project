using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Eye_Clinic_Management_System
{
    public partial class OptometristPrescriptions : Form
    {
        private string currentFirstName = string.Empty;
        private int currentUserID;
        private string currentLastName = string.Empty;
        private string currentRole = "Optometrist";

        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";
        private void OptometristPrescriptions_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None; // IMPORTANT
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));

            LoadPatients();

            SetActiveButton(button3);


            // Round all input controls
            int radius = 8; // adjust to taste — try 6–12
            RoundControl(textBox1, radius);
            RoundControl(textBox2, radius);
            RoundControl(textBox3, radius);
            RoundControl(textBox4, radius);
            RoundControl(textBox5, radius);
            RoundControl(textBox6, radius);

            RoundControl(button6, radius);
        }

        private void RoundControl(Control ctrl, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            Rectangle r = ctrl.ClientRectangle;

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            ctrl.Region = new Region(path);
        }

        public OptometristPrescriptions()
        {
            InitializeComponent();

            this.Load += OptometristPrescriptions_Load;
            button6.Click += Button6_Click;
            comboBox2.SelectedIndexChanged += ComboBox2_SelectedIndexChanged;
            textBox1.KeyDown += TextBox_KeyDown;
            textBox2.KeyDown += TextBox_KeyDown;
            textBox3.KeyDown += TextBox_KeyDown;
            textBox4.KeyDown += TextBox_KeyDown;
            textBox5.KeyDown += TextBox_KeyDown;
            textBox6.KeyDown += TextBox_KeyDown;

            textBox1.PlaceholderText = "Enter ADD";
            textBox1.ForeColor = Color.Gray;

            textBox2.PlaceholderText = "Enter Age";
            textBox2.ForeColor = Color.Gray;

            textBox3.PlaceholderText = "Enter SPH";
            textBox3.ForeColor = Color.Gray;

            textBox4.PlaceholderText = "Enter CYL";
            textBox4.ForeColor = Color.Gray;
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

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Button6_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }
        public OptometristPrescriptions(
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

        // ── Navigation ───────────────────────────────────────────────────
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
        private void label9_Click(object sender, EventArgs e) { }

        // ── Form Load ────────────────────────────────────────────────────


        private void LoadPatients()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = new OleDbCommand("SELECT DISTINCT Patient FROM Consultations ORDER BY Patient", conn))
                {
                    conn.Open();
                    var dt = new DataTable();
                    new OleDbDataAdapter(cmd).Fill(dt);

                    comboBox2.SelectedIndexChanged -= ComboBox2_SelectedIndexChanged;
                    comboBox2.DataSource = dt;
                    comboBox2.DisplayMember = "Patient";
                    comboBox2.ValueMember = "Patient";
                    comboBox2.SelectedIndex = -1;
                    comboBox2.SelectedIndexChanged += ComboBox2_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load patients: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ── Patient selected → load consultation date ────────────────────
        private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == -1 || comboBox2.SelectedItem == null) return;
            string patient = comboBox2.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(patient)) return;
            LoadConsultationDate(patient);
        }

        private void LoadConsultationDate(string patient)
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = new OleDbCommand(@"
            SELECT TOP 1 DateConsultation
            FROM   Consultations
            WHERE  Patient = ?
            ORDER  BY DateConsultation DESC", conn))
                {
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = patient;
                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    dateTimePicker1.Value = (result != null && result != DBNull.Value)
                        ? Convert.ToDateTime(result)
                        : DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load consultation date: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ── button6: Compute + Save ──────────────────────────────────────
        private void Button6_Click(object sender, EventArgs e)
        {
            // ── Validate patient ──────────────────────────────────────────
            if (comboBox2.SelectedIndex == -1 || comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Please select a patient.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── Parse inputs ──────────────────────────────────────────────
            if (!double.TryParse(textBox3.Text.Trim(), out double sph))
            {
                MessageBox.Show("Please enter a valid Sphere (SPH) value in textBox3.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(textBox4.Text.Trim(), out double cyl))
            {
                MessageBox.Show("Please enter a valid CYL value in textBox4.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(textBox1.Text.Trim(), out double add))
            {
                MessageBox.Show("Please enter a valid ADD value in textBox1.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox2.Text.Trim(), out int age))
            {
                MessageBox.Show("Please enter a valid Age in textBox2.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── Scores ────────────────────────────────────────────────────
            double absSph = Math.Abs(sph);
            double absCyl = Math.Abs(cyl);

            int sphScore = absSph < 1.00 ? 0 : absSph < 4.00 ? 1 : 2;
            int cylScore = absCyl < 0.75 ? 0 : absCyl < 2.00 ? 1 : 2;
            int addScore = add == 0 ? 0 : add <= 1.50 ? 2 : add <= 2.50 ? 4 : 5;
            int ageScore = age < 40 ? 0 : age <= 45 ? 1 : age <= 55 ? 2 : 3;

            int totalScore = sphScore + cylScore + addScore + ageScore;

            // ── Lens type (maps to your 6 products) ───────────────────────
            string lensType;

            bool hasPrescription = (absSph >= 0.25 || absCyl >= 0.25);
            bool hasAdd = (add > 0);

            if (!hasPrescription && !hasAdd)
            {
                // No prescription, no ADD → Fashion Frames
                lensType = "Fashion Frames (Without Prescription)";
            }
            else if (!hasAdd)
            {
                // Has prescription, no ADD → needs a lens
                if (absSph >= 1.00 || absCyl >= 0.75)
                    // Stronger prescription → Single Vision Lens (mounted in Prescription Glasses)
                    lensType = "Prescription Glasses (Single Vision Lenses)";
                else
                    // Mild prescription → basic Single Vision Lens
                    lensType = "Single Vision Lenses";
            }
            else
            {
                // Has ADD value → multifocal territory
                if (add <= 1.50 && totalScore < 5)
                    lensType = "Reading Glasses";
                else if (add <= 2.50 && totalScore < 7)
                    lensType = "Bifocal Lenses";
                else
                    lensType = "Progressive Lenses";
            }

            // ── Modifiers ─────────────────────────────────────────────────
            var modBuilder = new System.Text.StringBuilder();
            if (absCyl >= 0.75) modBuilder.AppendLine("Astigmatism Correction");
            if (absSph >= 4.00) modBuilder.AppendLine("High Index Lens");
            string modifiers = modBuilder.Length > 0
                ? modBuilder.ToString().Trim()
                : "None";

            // ── Show results ──────────────────────────────────────────────
            textBox5.Text = lensType;
            textBox6.Text = modifiers;

            // ── Save to Lens table ────────────────────────────────────────
            string patientName = comboBox2.SelectedValue.ToString();
            DateTime dateIssued = dateTimePicker1.Value.Date;

            const string sql = @"
        INSERT INTO Lens
            (Patient, [DateIssued], SphereScore, CYLScore, ADDScore, AgeScore, LensType, [Progressive Modifiers])
        VALUES
            (?, ?, ?, ?, ?, ?, ?, ?)";

            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = new OleDbCommand(sql, conn))
                {
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = patientName;
                    cmd.Parameters.Add("?", OleDbType.Date).Value = dateIssued;
                    cmd.Parameters.Add("?", OleDbType.Double).Value = sph;
                    cmd.Parameters.Add("?", OleDbType.Double).Value = cyl;
                    cmd.Parameters.Add("?", OleDbType.Double).Value = add;
                    cmd.Parameters.Add("?", OleDbType.Integer).Value = age;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = lensType;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = modifiers;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Prescription saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Login form1 = new Login();
            form1.Show();
            this.Hide(); // hides Form1
        }

        private void button6_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            NotificationsForm notif =
    new NotificationsForm(
    currentUserID,
    currentFirstName,
    currentLastName,
    currentRole);

            notif.Show();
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
    }
}

