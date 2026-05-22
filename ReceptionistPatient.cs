using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Eye_Clinic_Management_System
{
    public partial class ReceptionistPatient : Form
    {
        private int currentUserID;
        private string currentFirstName = string.Empty;
        private string currentLastName = string.Empty;
        private string currentRole = "Receptionist";
        private const string PatientsTableName = "Patients";
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        private bool suppressNoResultsMessage = false;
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

        public ReceptionistPatient()
        {
            InitializeComponent();
            if (label10 != null)
                label10.Text = "Welcome, ";
            InitializeForm();
        }

        public ReceptionistPatient(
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

            InitializeForm();
        }

        private void InitializeForm()
        {
            // Populate Gender comboBox1
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new[] { "Male", "Female", "Other" });
            comboBox1.SelectedIndex = -1;

            // Populate Age comboBox2 (1–120)
            comboBox2.Items.Clear();
            for (int i = 1; i <= 120; i++)
                comboBox2.Items.Add(i.ToString());
            comboBox2.SelectedIndex = -1;

            this.Load += ReceptionistPatient_Load;
            button6.Click += button6_Click;
            button5.Click += button5_Click;
            button7.Click += button7_Click;
            button2.Click += button2_Click;

            textBox1.KeyDown += TextBox_KeyDown;
            textBox2.KeyDown += TextBox_KeyDown;
            textBox3.KeyDown += TextBox_KeyDown;
            textBox4.KeyDown += TextBox_KeyDown;
            textBox5.KeyDown += TextBox_KeyDown;
            textBox6.KeyDown += TextBox_KeyDown;
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button7_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        private void ReceptionistPatient_Load(object? sender, EventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            RefreshGrid();

            LoadOptometrists();

            dgvSchedules.ReadOnly = true;
            dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedules.MultiSelect = false;
            dgvSchedules.AllowUserToAddRows = false;

            dtpDate.MinDate = DateTime.Today.AddDays(1);
            dtpDate.Value = DateTime.Today.AddDays(1);
        }

        private void RefreshGrid()
        {
            try
            {
                using var conn = new OleDbConnection(connectionString);
                // Explicit column order matching your table schema
                string sql = $@"SELECT UserID, FullName, DateOfBirth, ContactNumber, Address, Email, Age, Gender FROM [{PatientsTableName}]";
                using var adapter = new OleDbDataAdapter(sql, conn);
                var table = new DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;

                foreach (DataGridViewColumn c in dataGridView1.Columns)
                    c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load patient records: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOptometrists()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        "SELECT DISTINCT [OptometristName] FROM [OptometristSchedules] ORDER BY [OptometristName]";

                    using (var cmd = new OleDbCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        cmbOptometrist.Items.Clear();

                        while (reader.Read())
                        {
                            cmbOptometrist.Items.Add(
                                reader["OptometristName"].ToString());
                        }
                    }
                }

                if (cmbOptometrist.Items.Count > 0)
                    cmbOptometrist.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading optometrists: " + ex.Message);
            }
        }

        private void button6_Click(object? sender, EventArgs e)
        {
            SearchAndHighlightExactFullName();
        }

        private void SearchAndHighlightExactFullName()
        {
            string search = textBox1?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(search))
            {
                MessageBox.Show("Enter the patient's full name to search.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (TrySelectRowByExactFullNameInGrid(search))
                return;

            try
            {
                using var conn = new OleDbConnection(connectionString);
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $@"SELECT UserID, FullName, DateOfBirth, ContactNumber, Address, Email, Age, Gender FROM [{PatientsTableName}] WHERE FullName = ?";
                cmd.Parameters.AddWithValue("p1", search);

                using var adapter = new OleDbDataAdapter(cmd);
                var table = new DataTable();
                adapter.Fill(table);

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("Patient does not exist or has been typed incorrectly.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dataGridView1.DataSource = table;

                if (dataGridView1.Rows.Count > 0)
                {
                    dataGridView1.ClearSelection();
                    var r = dataGridView1.Rows[0];
                    r.Selected = true;
                    dataGridView1.CurrentCell = r.Cells[0];
                    dataGridView1.FirstDisplayedScrollingRowIndex = r.Index;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search failed: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TrySelectRowByExactFullNameInGrid(string fullName)
        {
            if (dataGridView1.DataSource is null)
                return false;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                var row = dataGridView1.Rows[i];
                if (row.IsNewRow) continue;

                if (dataGridView1.Columns.Contains("FullName"))
                {
                    var cellVal = row.Cells["FullName"].Value?.ToString()?.Trim() ?? string.Empty;
                    if (string.Equals(cellVal, fullName, StringComparison.OrdinalIgnoreCase))
                    {
                        dataGridView1.ClearSelection();
                        row.Selected = true;
                        dataGridView1.CurrentCell = row.Cells[0];
                        dataGridView1.FirstDisplayedScrollingRowIndex = row.Index;
                        return true;
                    }
                }
            }
            return false;
        }

        private void button5_Click(object? sender, EventArgs e)
        {
            RemoveSelectedPatient();
        }

        private void RemoveSelectedPatient()
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a patient row to remove.", "Remove Patient", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dataGridView1.CurrentRow;
            string[] candidateKeys = { "UserID", "PatientID", "PatientId", "ID" };
            string keyColumn = null;
            object keyValue = null;

            foreach (var k in candidateKeys)
            {
                if (dataGridView1.Columns.Contains(k))
                {
                    keyColumn = k;
                    keyValue = row.Cells[k].Value;
                    break;
                }
            }

            string fullName = ColumnValue(row, "FullName");
            string contact = ColumnValue(row, "ContactNumber");
            string email = ColumnValue(row, "Email");

            var confirm = MessageBox.Show("Are you sure you want to delete the selected patient?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var conn = new OleDbConnection(connectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();

                if (!string.IsNullOrEmpty(keyColumn) && keyValue != null)
                {
                    cmd.CommandText = $@"DELETE FROM [{PatientsTableName}] WHERE [{keyColumn}] = ?";
                    cmd.Parameters.AddWithValue("p1", keyValue);
                }
                else
                {
                    if (string.IsNullOrEmpty(fullName) || (string.IsNullOrEmpty(contact) && string.IsNullOrEmpty(email)))
                    {
                        MessageBox.Show("Cannot determine a safe unique identifier for delete.", "Remove Patient", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    cmd.CommandText = $@"DELETE FROM [{PatientsTableName}] WHERE FullName = ? AND (ContactNumber = ? OR Email = ?)";
                    cmd.Parameters.AddWithValue("p1", fullName);
                    cmd.Parameters.AddWithValue("p2", contact);
                    cmd.Parameters.AddWithValue("p3", email);
                }

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Patient removed successfully.", "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show("No patient was removed. The record may have already been deleted.", "Remove Patient", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to remove patient: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ColumnValue(DataGridViewRow row, string columnName)
        {
            if (!row.DataGridView.Columns.Contains(columnName))
                return string.Empty;
            return row.Cells[columnName].Value?.ToString() ?? string.Empty;
        }

        private void button7_Click(object? sender, EventArgs e)
        {
            AddPatient();
        }

        private void AddPatient()
        {
            string fullName = textBox3?.Text?.Trim() ?? string.Empty;
            string dobText = textBox2?.Text?.Trim() ?? string.Empty;
            string contact = textBox4?.Text?.Trim() ?? string.Empty;
            string address = textBox5?.Text?.Trim() ?? string.Empty;
            string email = textBox6?.Text?.Trim() ?? string.Empty;
            string gender = comboBox1.SelectedItem?.ToString() ?? string.Empty;
            string ageText = comboBox2.SelectedItem?.ToString() ?? string.Empty;

            // --- Validation ---
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Please enter the patient's full name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(gender))
            {
                MessageBox.Show("Please select the patient's gender.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(ageText))
            {
                MessageBox.Show("Please select the patient's age.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int age = int.Parse(ageText); // Safe — values come from the combobox we populated

            DateTime? dob = null;
            if (!string.IsNullOrEmpty(dobText))
            {
                if (DateTime.TryParse(dobText, out var parsed))
                    dob = parsed.Date;
                else
                {
                    MessageBox.Show("Date of birth is not a valid date. Use a valid date format.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                using var conn = new OleDbConnection(connectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();

                if (dob.HasValue)
                {
                    cmd.CommandText = $@"
                        INSERT INTO [{PatientsTableName}] (FullName, DateOfBirth, ContactNumber, Address, Email, Age, Gender)
                        VALUES (?, ?, ?, ?, ?, ?, ?)";
                    cmd.Parameters.AddWithValue("p1", fullName);
                    cmd.Parameters.AddWithValue("p2", dob.Value);
                    cmd.Parameters.AddWithValue("p3", contact);
                    cmd.Parameters.AddWithValue("p4", address);
                    cmd.Parameters.AddWithValue("p5", email);
                    cmd.Parameters.AddWithValue("p6", age);
                    cmd.Parameters.AddWithValue("p7", gender);
                }
                else
                {
                    cmd.CommandText = $@"
                        INSERT INTO [{PatientsTableName}] (FullName, ContactNumber, Address, Email, Age, Gender)
                        VALUES (?, ?, ?, ?, ?, ?)";
                    cmd.Parameters.AddWithValue("p1", fullName);
                    cmd.Parameters.AddWithValue("p2", contact);
                    cmd.Parameters.AddWithValue("p3", address);
                    cmd.Parameters.AddWithValue("p4", email);
                    cmd.Parameters.AddWithValue("p5", age);
                    cmd.Parameters.AddWithValue("p6", gender);
                }

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Patient added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearPatientInputs();
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show("No rows were inserted.", "Insert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add patient: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            ClearPatientInputs();
        }

        private void ClearPatientInputs()
        {
            textBox3.Text = string.Empty; // Full Name
            textBox2.Text = string.Empty; // DOB
            textBox4.Text = string.Empty; // Contact
            textBox5.Text = string.Empty; // Address
            textBox6.Text = string.Empty; // Email
            comboBox1.SelectedIndex = -1; // Gender
            comboBox2.SelectedIndex = -1; // Age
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
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }

        private void ReceptionistPatient_Load_1(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));
            SetActiveButton(button4);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }

        private void button9_Click(object sender, EventArgs e)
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

        private void button10_Click(object sender, EventArgs e)
        {
            ChatModule chat = new ChatModule(
                currentUserID,
                currentRole,
                currentFirstName + " " + currentLastName
            );

            chat.Show();
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            ChatModule chat = new ChatModule(
                currentUserID,
                currentRole,
                currentFirstName + " " + currentLastName
            );

            chat.Show();
        }

        private void lblBookingTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblOptometrist_Click(object sender, EventArgs e)
        {

        }

        private void cmbOptometrist_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnCheckSchedule_Click(object sender, EventArgs e)
        {
            if (cmbOptometrist.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select an optometrist.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string selectedOptometrist =
                cmbOptometrist.SelectedItem.ToString();

            DateTime selectedDate =
                dtpDate.Value.Date;

            try
            {
                using (var conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
SELECT ScheduleID,
       OptometristName,
       ScheduleDate,
       StartTime,
       EndTime,
       IsAvailable
FROM OptometristSchedules
WHERE OptometristName = ?
AND ScheduleDate = ?
AND IsAvailable = True";

                    using (var cmd =
                        new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.Add(
                            "?",
                            OleDbType.VarChar).Value =
                            selectedOptometrist;

                        cmd.Parameters.Add(
                            "?",
                            OleDbType.Date).Value =
                            selectedDate;

                        var adapter =
                            new OleDbDataAdapter(cmd);

                        var dt = new DataTable();

                        adapter.Fill(dt);

                        if (dt.Columns.Contains("IsAvailable"))
                        {
                            dt.Columns.Add(
                                "Available",
                                typeof(string));

                            foreach (DataRow row in dt.Rows)
                            {
                                row["Available"] =
                                    Convert.ToBoolean(
                                        row["IsAvailable"])
                                    ? "Yes"
                                    : "No";
                            }

                            dt.Columns.Remove("IsAvailable");
                        }

                        dgvSchedules.DataSource = dt;

                        if (dgvSchedules.Columns.Contains("ScheduleID"))
                            dgvSchedules.Columns["ScheduleID"].Visible = false;

                        if (dgvSchedules.Columns.Contains("OptometristName"))
                            dgvSchedules.Columns["OptometristName"].HeaderText =
                                "Optometrist";

                        if (dgvSchedules.Columns.Contains("ScheduleDate"))
                            dgvSchedules.Columns["ScheduleDate"]
                                .DefaultCellStyle.Format =
                                "MMMM dd, yyyy";

                        if (dt.Rows.Count == 0)
                        {
                            dgvSchedules.DataSource = null;

                            if (!suppressNoResultsMessage)
                            {
                                MessageBox.Show(
                                    "No available schedules found.",
                                    "No Results",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }

                            suppressNoResultsMessage = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error retrieving schedules: " +
                    ex.Message);
            }
        }

        private void lblScheduleList_Click(object sender, EventArgs e)
        {

        }

        private void dgvSchedules_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBookAppointment_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a patient first.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dgvSchedules.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a schedule.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string patientName =
                dataGridView1.SelectedRows[0]
                .Cells["FullName"]
                .Value
                .ToString();

            DataGridViewRow selectedRow =
                dgvSchedules.SelectedRows[0];

            int scheduleID =
                Convert.ToInt32(
                    selectedRow.Cells["ScheduleID"].Value);

            string optometristName =
                selectedRow.Cells["OptometristName"]
                .Value
                .ToString();

            DateTime appointmentDate =
                Convert.ToDateTime(
                    selectedRow.Cells["ScheduleDate"].Value);

            string startTime =
                selectedRow.Cells["StartTime"]
                .Value
                .ToString();

            string endTime =
                selectedRow.Cells["EndTime"]
                .Value
                .ToString();

            string timeSlot =
                startTime + " - " + endTime;

            string reason;

            using (var reasonDialog =
                new ReasonInputDialog())
            {
                if (reasonDialog.ShowDialog(this)
                    != DialogResult.OK)
                    return;

                reason = reasonDialog.ReasonText;
            }

            DialogResult confirm =
                MessageBox.Show(
                    "Confirm booking?\n\n" +
                    "Patient: " + patientName +
                    "\nOptometrist: " + optometristName +
                    "\nDate: " +
                    appointmentDate.ToString("MMMM dd, yyyy") +
                    "\nTime: " + timeSlot +
                    "\nReason: " + reason,

                    "Confirm Appointment",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (var conn =
                    new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string insertQuery = @"
INSERT INTO Appointments
(
    Patient,
    OptometristName,
    AppointmentDate,
    TimeSlot,
    Reason,
    Status,
    DateBooked,
    BookedByUserID,
    BookedByRole
)
VALUES
(
      ?, ?, ?, ?, ?, ?, ?, ?, ?
)";

                    using (var cmd =
    new OleDbCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "?",
                            patientName);

                        cmd.Parameters.AddWithValue(
                            "?",
                            optometristName);

                        cmd.Parameters.AddWithValue(
                            "?",
                            appointmentDate.Date);

                        cmd.Parameters.AddWithValue(
                            "?",
                            timeSlot);

                        cmd.Parameters.AddWithValue(
                            "?",
                            reason);

                        cmd.Parameters.AddWithValue(
                            "?",
                            "Pending");

                        cmd.Parameters.AddWithValue(
                            "?",
                            DateTime.Today);
                        cmd.Parameters.AddWithValue(
    "?",
    currentUserID);

                        cmd.Parameters.AddWithValue(
                            "?",
                            "Receptionist");

                        cmd.ExecuteNonQuery();

                        OleDbCommand identityCmd =
                            new OleDbCommand(
                                "SELECT @@IDENTITY",
                                conn);

                        int appointmentID =
                            Convert.ToInt32(
                                identityCmd.ExecuteScalar());

                        int optometristUserID = 0;

                        string getUserQuery = @"
SELECT UserID
FROM Users
WHERE FirstName = ?
AND Role = 'Optometrist'";

                        using (OleDbCommand getCmd =
                            new OleDbCommand(getUserQuery, conn))
                        {
                            getCmd.Parameters.AddWithValue(
                                "?",
                                optometristName);

                            object result =
                                getCmd.ExecuteScalar();

                            if (result != null)
                            {
                                optometristUserID =
                                    Convert.ToInt32(result);
                            }
                        }

                        if (optometristUserID > 0)
                        {
                            NotificationHelper.SendNotification(
                                optometristUserID,
                                "New Appointment Request",
                                patientName +
                                " booked an appointment with you.",
                                appointmentID,
                                "AppointmentRequest",
                                patientName);
                        }
                    }

                    string updateQuery = @"
UPDATE OptometristSchedules
SET IsAvailable = False
WHERE ScheduleID = ?";

                    using (var cmd =
                        new OleDbCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "?",
                            scheduleID);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Appointment booked successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                suppressNoResultsMessage = true;

                btnCheckSchedule_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error booking appointment: " +
                    ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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