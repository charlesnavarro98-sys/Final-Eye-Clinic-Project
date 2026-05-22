using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace Eye_Clinic_Management_System
{
    public partial class NotificationsForm : Form
    {
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        private int currentUserID;
        private string currentFirstName = string.Empty;
        private string currentLastName = string.Empty;
        private string currentRole = string.Empty;

        public NotificationsForm(
    int userID,
    string firstName,
    string lastName,
    string role)
        {
            InitializeComponent();

            currentUserID = userID;

            currentFirstName = firstName;

            currentLastName = lastName;

            currentRole = role;
        }

        private void NotificationsForm_Load(object sender, EventArgs e)
        {

            

            LoadNotifications();

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;

            dataGridView1.ReadOnly = true;

            dataGridView1.AllowUserToAddRows = false;

            bool canManageAppointments =
    currentRole == "Optometrist" ||
    currentRole == "Admin";

            btnApprove.Visible =
                canManageAppointments;

            btnReject.Visible =
                canManageAppointments;
        }

        private void LoadNotifications()
        {
            try
            {
                using (OleDbConnection conn =
                    new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
SELECT
    NotificationID,
    AppointmentID,
    NotificationType,
    SenderName,
    Title,
    Message,
    DateCreated,
    IsRead
FROM Notifications
WHERE UserID = ?
ORDER BY DateCreated DESC";

                    using (OleDbDataAdapter adapter =
                        new OleDbDataAdapter(query, conn))
                    {
                        adapter.SelectCommand.Parameters
                            .AddWithValue("?", currentUserID);

                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        dataGridView1.DataSource = dt;
                        dataGridView1.Columns["NotificationID"].Width = 90;

                        dataGridView1.Columns["AppointmentID"].Width = 110;

                        dataGridView1.Columns["NotificationType"].Width = 180;

                        dataGridView1.Columns["SenderName"].Width = 160;

                        dataGridView1.Columns["Title"].Width = 250;

                        dataGridView1.Columns["Message"].Width = 450;

                        dataGridView1.Columns["DateCreated"].Width = 180;

                        dataGridView1.Columns["IsRead"].Width = 80;
                    }
                }

                CustomizeRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading notifications: " + ex.Message);
            }
        }

        private void CustomizeRows()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isRead =
                    Convert.ToBoolean(row.Cells["IsRead"].Value);

                if (!isRead)
                {
                    row.DefaultCellStyle.Font =
                        new Font(
                            dataGridView1.Font,
                            FontStyle.Bold);

                    row.DefaultCellStyle.BackColor =
                        Color.LightYellow;
                }
                else
                {
                    row.DefaultCellStyle.ForeColor =
                        Color.Gray;
                }
            }
        }

        private void btnMarkRead_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a notification.");

                return;
            }

            int notificationID = Convert.ToInt32(
                dataGridView1.CurrentRow
                .Cells["NotificationID"].Value);

            try
            {
                using (OleDbConnection conn =
                    new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
UPDATE Notifications
SET IsRead = True
WHERE NotificationID = ?";

                    using (OleDbCommand cmd =
                        new OleDbCommand(query, conn))
                    {
                        cmd.Parameters
                            .AddWithValue("?", notificationID);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Notification marked as read.");

                LoadNotifications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating notification: " + ex.Message);
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a notification.");

                return;
            }

            int appointmentID = Convert.ToInt32(
                dataGridView1.CurrentRow
                .Cells["AppointmentID"].Value);

            try
            {
                using (OleDbConnection conn =
                    new OleDbConnection(connectionString))
                {
                    conn.Open();

                    // UPDATE STATUS
                    string updateQuery = @"
UPDATE Appointments
SET Status = 'Approved'
WHERE AppointmentID = ?";

                    using (OleDbCommand cmd =
                        new OleDbCommand(updateQuery, conn))
                    {
                        cmd.Parameters.Add(
                            "?",
                            OleDbType.Integer).Value =
                            appointmentID;

                        cmd.ExecuteNonQuery();
                    }

                    // GET CUSTOMER NAME
                    string patientName = "";

                    string patientQuery = @"
SELECT Patient
FROM Appointments
WHERE AppointmentID = ?";

                    using (OleDbCommand cmd =
                        new OleDbCommand(patientQuery, conn))
                    {
                        cmd.Parameters.Add(
                            "?",
                            OleDbType.Integer).Value =
                            appointmentID;

                        object result =
                            cmd.ExecuteScalar();

                        if (result != null)
                        {
                            patientName =
                                result.ToString();
                        }
                    }

                    // GET CUSTOMER USER ID
                    int customerUserID = 0;

                    string userQuery = @"
SELECT UserID
FROM Users
WHERE FirstName + ' ' + LastName = ?";

                    using (OleDbCommand cmd =
                        new OleDbCommand(userQuery, conn))
                    {
                        cmd.Parameters.Add(
                            "?",
                            OleDbType.VarChar).Value =
                            patientName;

                        object result =
                            cmd.ExecuteScalar();

                        if (result != null)
                        {
                            customerUserID =
                                Convert.ToInt32(result);
                        }
                    }

                    // SEND CUSTOMER NOTIFICATION
                    if (customerUserID > 0)
                    {
                        NotificationHelper.SendNotification(
                            customerUserID,
                            "Appointment Approved",
                            "Your appointment with the optometrist has been approved.",
                            appointmentID,
                            "AppointmentApproved",
                            currentFirstName);
                    }

                    // GET USER WHO BOOKED THE APPOINTMENT
                    int bookedByUserID = 0;

                    string bookedByQuery = @"
SELECT BookedByUserID
FROM Appointments
WHERE AppointmentID = ?";

                    using (OleDbCommand bookedCmd =
                        new OleDbCommand(bookedByQuery, conn))
                    {
                        bookedCmd.Parameters.Add(
                            "?",
                            OleDbType.Integer).Value =
                            appointmentID;

                        object result =
                            bookedCmd.ExecuteScalar();

                        if (result != null)
                        {
                            bookedByUserID =
                                Convert.ToInt32(result);
                        }
                    }

                    // SEND NOTIFICATION TO ORIGINAL BOOKER
                    if (bookedByUserID > 0)
                    {
                        NotificationHelper.SendNotification(
                            bookedByUserID,
                            "Appointment Approved",
                            patientName +
                            "'s appointment has been approved.",
                            appointmentID,
                            "AppointmentApproved",
                            currentFirstName);
                    }

                    // MARK ORIGINAL NOTIFICATION READ
                    string readQuery = @"
UPDATE Notifications
SET IsRead = True
WHERE NotificationID = ?";

                    using (OleDbCommand cmd =
                        new OleDbCommand(readQuery, conn))
                    {
                        int notificationID = Convert.ToInt32(
                            dataGridView1.CurrentRow
                            .Cells["NotificationID"].Value);

                        cmd.Parameters.Add(
                            "?",
                            OleDbType.Integer).Value =
                            notificationID;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Appointment approved.");

                LoadNotifications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a notification.");

                return;
            }

            int appointmentID = Convert.ToInt32(
                dataGridView1.CurrentRow
                .Cells["AppointmentID"].Value);

            try
            {
                using (OleDbConnection conn =
                    new OleDbConnection(connectionString))
                {
                    conn.Open();

                    // UPDATE STATUS
                    string updateQuery = @"
UPDATE Appointments
SET Status = 'Rejected'
WHERE AppointmentID = ?";

                    using (OleDbCommand cmd =
                        new OleDbCommand(updateQuery, conn))
                    {
                        cmd.Parameters.Add(
                            "?",
                            OleDbType.Integer).Value =
                            appointmentID;

                        cmd.ExecuteNonQuery();
                    }

                    // GET CUSTOMER NAME
                    string patientName = "";

                    string patientQuery = @"
SELECT Patient
FROM Appointments
WHERE AppointmentID = ?";

                    using (OleDbCommand cmd =
                        new OleDbCommand(patientQuery, conn))
                    {
                        cmd.Parameters.Add(
                            "?",
                            OleDbType.Integer).Value =
                            appointmentID;

                        object result =
                            cmd.ExecuteScalar();

                        if (result != null)
                        {
                            patientName =
                                result.ToString();
                        }
                    }

                    // GET CUSTOMER USER ID
                    int customerUserID = 0;

                    string userQuery = @"
SELECT UserID
FROM Users
WHERE FirstName + ' ' + LastName = ?";

                    using (OleDbCommand cmd =
                        new OleDbCommand(userQuery, conn))
                    {
                        cmd.Parameters.Add(
                            "?",
                            OleDbType.VarChar).Value =
                            patientName;

                        object result =
                            cmd.ExecuteScalar();

                        if (result != null)
                        {
                            customerUserID =
                                Convert.ToInt32(result);
                        }
                    }

                    // SEND CUSTOMER NOTIFICATION
                    if (customerUserID > 0)
                    {
                        NotificationHelper.SendNotification(
                            customerUserID,
                            "Appointment Rejected",
                            "Your appointment was rejected.",
                            appointmentID,
                            "AppointmentRejected",
                            currentFirstName);
                    }

                    // GET USER WHO BOOKED THE APPOINTMENT
                    int bookedByUserID = 0;

                    string bookedByQuery = @"
SELECT BookedByUserID
FROM Appointments
WHERE AppointmentID = ?";

                    using (OleDbCommand bookedCmd =
                        new OleDbCommand(bookedByQuery, conn))
                    {
                        bookedCmd.Parameters.Add(
                            "?",
                            OleDbType.Integer).Value =
                            appointmentID;

                        object result =
                            bookedCmd.ExecuteScalar();

                        if (result != null)
                        {
                            bookedByUserID =
                                Convert.ToInt32(result);
                        }
                    }

                    // SEND NOTIFICATION TO ORIGINAL BOOKER
                    if (bookedByUserID > 0)
                    {
                        NotificationHelper.SendNotification(
                            bookedByUserID,
                            "Appointment Rejected",
                            patientName +
                            "'s appointment has been rejected.",
                            appointmentID,
                            "AppointmentRejected",
                            currentFirstName);
                    }

                    // MARK ORIGINAL NOTIFICATION READ
                    string readQuery = @"
UPDATE Notifications
SET IsRead = True
WHERE NotificationID = ?";

                    using (OleDbCommand cmd =
                        new OleDbCommand(readQuery, conn))
                    {
                        int notificationID = Convert.ToInt32(
                            dataGridView1.CurrentRow
                            .Cells["NotificationID"].Value);

                        cmd.Parameters.Add(
                            "?",
                            OleDbType.Integer).Value =
                            notificationID;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Appointment rejected.");

                LoadNotifications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void dataGridView1_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string title =
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["Title"].Value.ToString();

                string message =
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["Message"].Value.ToString();

                MessageBox.Show(
                    message,
                    title,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}