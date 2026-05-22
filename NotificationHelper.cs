using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Eye_Clinic_Management_System
{
    public static class NotificationHelper
    {
        private static readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        public static void SendNotification(
    int userID,
    string title,
    string message,
    int appointmentID,
    string notificationType,
    string senderName)
        {
            try
            {
                using (OleDbConnection conn =
                    new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
INSERT INTO Notifications
(
    UserID,
    Title,
    Message,
    DateCreated,
    IsRead,
    AppointmentID,
    NotificationType,
    SenderName
)
VALUES
(
    ?, ?, ?, ?, ?, ?, ?, ?
)";

                    using (OleDbCommand cmd =
                        new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.Add(
                            "?",
                            OleDbType.Integer).Value = userID;

                        cmd.Parameters.Add(
                            "?",
                            OleDbType.VarChar).Value = title;

                        cmd.Parameters.Add(
                            "?",
                            OleDbType.LongVarChar).Value = message;

                        cmd.Parameters.Add(
                            "?",
                            OleDbType.Date).Value = DateTime.Now;

                        cmd.Parameters.Add(
                            "?",
                            OleDbType.Boolean).Value = false;

                        cmd.Parameters.Add(
                            "?",
                            OleDbType.Integer).Value = appointmentID;

                        cmd.Parameters.Add(
                            "?",
                            OleDbType.VarChar).Value = notificationType;

                        cmd.Parameters.Add(
                            "?",
                            OleDbType.VarChar).Value = senderName;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Notification inserted successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Notification Error");
            }
        }
    }
}