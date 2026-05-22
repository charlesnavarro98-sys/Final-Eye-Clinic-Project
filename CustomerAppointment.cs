using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Eye_Clinic_Management_System
{
    public partial class CustomerAppointment : Form
    {
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        private string loggedInPatient = string.Empty;

        private bool suppressNoResultsMessage = false;

        private int currentUserID;
        private string currentFirstName = string.Empty;
        private string currentLastName = string.Empty;
        private string currentRole = "Customer";

        public CustomerAppointment()
        {
            InitializeComponent();
        }

        public CustomerAppointment(
     int userID,
     string firstName,
     string lastName
 )
        {
            InitializeComponent();

            currentUserID = userID;

            currentFirstName = firstName ?? string.Empty;

            currentLastName = lastName ?? string.Empty;

            loggedInPatient =
                currentFirstName;
        }

        private void SetWelcomeLabel()
        {
            if (!string.IsNullOrWhiteSpace(loggedInPatient))
            {
                label10.Text = $"Welcome, {loggedInPatient}!";
            }
            else
            {
                label10.Text = "Welcome, Guest!";
            }
        }

        private void CustomerAppointment_Load(object sender, EventArgs e)
        {
            LoadOptometrists();

            SetWelcomeLabel();

            dgvSchedules.ReadOnly = true;
            dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedules.MultiSelect = false;
            dgvSchedules.AllowUserToAddRows = false;

            dtpDate.MinDate = DateTime.Today.AddDays(1);
            dtpDate.Value = DateTime.Today.AddDays(1);
        }

        // ── Sidebar Navigation ───────────────────────────────────────────────

        private void button1_Click(object sender, EventArgs e)
        {
            new CustomerAppointment(currentUserID,currentFirstName,currentLastName).Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            new CustomerProducts(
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

        // ── Load Optometrists into ComboBox ──────────────────────────────────

        private void LoadOptometrists()
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT DISTINCT [OptometristName] FROM [OptometristSchedules] ORDER BY [OptometristName]";
                    using (var cmd = new OleDbCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        cmbOptometrist.Items.Clear();
                        while (reader.Read())
                            cmbOptometrist.Items.Add(reader["OptometristName"].ToString());
                    }
                }

                if (cmbOptometrist.Items.Count > 0)
                    cmbOptometrist.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading optometrists: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Check Schedule Button ────────────────────────────────────────────

        private void btnCheckSchedule_Click(object sender, EventArgs e)
        {
            if (cmbOptometrist.SelectedItem == null)
            {
                MessageBox.Show("Please select an optometrist.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedOptometrist = cmbOptometrist.SelectedItem.ToString();
            DateTime selectedDate = dtpDate.Value.Date;

            try
            {
                using (var conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT ScheduleID, OptometristName, ScheduleDate, StartTime, EndTime, IsAvailable
                             FROM OptometristSchedules
                             WHERE OptometristName = ?
                               AND ScheduleDate = ?
                               AND IsAvailable = True";

                    using (var cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.VarChar).Value = selectedOptometrist;
                        cmd.Parameters.Add("?", OleDbType.Date).Value = selectedDate;

                        var adapter = new OleDbDataAdapter(cmd);
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        // ── Convert IsAvailable Boolean → "Yes"/"No" string BEFORE binding ──
                        if (dt.Columns.Contains("IsAvailable"))
                        {
                            dt.Columns.Add("Available", typeof(string));
                            foreach (DataRow row in dt.Rows)
                                row["Available"] = Convert.ToBoolean(row["IsAvailable"]) ? "Yes" : "No";
                            dt.Columns.Remove("IsAvailable");
                        }

                        dgvSchedules.DataSource = dt;

                        // ── Column formatting ──
                        if (dgvSchedules.Columns.Contains("ScheduleID"))
                            dgvSchedules.Columns["ScheduleID"].Visible = false;

                        if (dgvSchedules.Columns.Contains("OptometristName"))
                            dgvSchedules.Columns["OptometristName"].HeaderText = "Optometrist";

                        if (dgvSchedules.Columns.Contains("ScheduleDate"))
                            dgvSchedules.Columns["ScheduleDate"].DefaultCellStyle.Format = "MMMM dd, yyyy";

                        if (dgvSchedules.Columns.Contains("Available"))
                            dgvSchedules.Columns["Available"].HeaderText = "Available";

                        if (dt.Rows.Count == 0)
                        {
                            dgvSchedules.DataSource = null;

                            if (!suppressNoResultsMessage)
                            {
                                MessageBox.Show(
                                    "No available schedules found for the selected optometrist and date.",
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
                MessageBox.Show($"Error retrieving schedules: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Book Appointment Button ──────────────────────────────────────────

        private void btnBookAppointment_Click(object sender, EventArgs e)
        {
            if (dgvSchedules.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a schedule from the list.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvSchedules.SelectedRows[0];

            int scheduleID = Convert.ToInt32(selectedRow.Cells["ScheduleID"].Value);
            string optometristName = selectedRow.Cells["OptometristName"].Value.ToString();
            DateTime appointmentDate = Convert.ToDateTime(selectedRow.Cells["ScheduleDate"].Value);

            if (appointmentDate.Date <= DateTime.Today)
            {
                MessageBox.Show(
                    "Appointments must be booked at least 1 day in advance.",
                    "Invalid Appointment Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string startTime = selectedRow.Cells["StartTime"].Value.ToString();
            string endTime = selectedRow.Cells["EndTime"].Value.ToString();
            string timeSlot = $"{startTime} - {endTime}";

            // Ask for reason via custom dialog
            string reason;
            using (var reasonDialog = new ReasonInputDialog())
            {
                if (reasonDialog.ShowDialog(this) != DialogResult.OK)
                    return;

                reason = reasonDialog.ReasonText;
            }

            // Confirm booking
            var confirm = MessageBox.Show(
                $"Confirm booking?\n\nOptometrist: {optometristName}\nDate: {appointmentDate:MMMM dd, yyyy}\nTime: {timeSlot}\nReason: {reason}",
                "Confirm Appointment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    // A. Insert into Appointments table
                    string insertQuery = @"INSERT INTO Appointments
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

                    using (var cmd = new OleDbCommand(insertQuery, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.VarChar).Value = loggedInPatient;
                        cmd.Parameters.Add("?", OleDbType.VarChar).Value = optometristName;
                        cmd.Parameters.Add("?", OleDbType.Date).Value = appointmentDate.Date;
                        cmd.Parameters.Add("?", OleDbType.VarChar).Value = timeSlot;
                        cmd.Parameters.Add("?", OleDbType.VarChar).Value = reason;

                        cmd.Parameters.Add("?", OleDbType.VarChar).Value = "Pending";

                        cmd.Parameters.Add("?", OleDbType.Date).Value = DateTime.Today;

                        cmd.Parameters.Add("?", OleDbType.Integer).Value =
                            currentUserID;

                        cmd.Parameters.Add("?", OleDbType.VarChar).Value =
                            "Customer";

                        cmd.ExecuteNonQuery();

                        OleDbCommand identityCmd =
                            new OleDbCommand(
                                "SELECT @@IDENTITY",
                                conn);

                        int appointmentID =
                            Convert.ToInt32(identityCmd.ExecuteScalar());

                        int optometristUserID = 0;

                        string getUserQuery = @"
SELECT UserID
FROM Users
WHERE FirstName = ?";

                        using (OleDbCommand getCmd =
                            new OleDbCommand(getUserQuery, conn))
                        {
                            getCmd.Parameters.AddWithValue("?", optometristName);

                            object result = getCmd.ExecuteScalar();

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
                                loggedInPatient +
                                " booked an appointment with you.",
                                appointmentID,
                                "AppointmentRequest",
                                loggedInPatient);
                        }
                    }

                    // B. Mark schedule as unavailable
                    string updateQuery = @"UPDATE OptometristSchedules
                                           SET IsAvailable = False
                                           WHERE ScheduleID = ?";

                    using (var cmd = new OleDbCommand(updateQuery, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = scheduleID;
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Appointment booked successfully! Status: Pending.\nPlease wait for confirmation.",
                    "Booking Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh the grid
                suppressNoResultsMessage = true;
                btnCheckSchedule_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error booking appointment: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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



    }
}