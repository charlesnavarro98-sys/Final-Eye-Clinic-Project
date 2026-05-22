using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Eye_Clinic_Management_System
{
    public partial class SetScheduleForm : Form
    {
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        private readonly string optometristName;

        public SetScheduleForm(string optometristName)
        {
            this.optometristName = optometristName;
            InitializeComponent();
            lblTitle.Text = $"Set Schedule — {optometristName}";
        }

        private void SetScheduleForm_Load(object sender, EventArgs e) { }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var selectedDays = GetSelectedDays();
            if (selectedDays.Count == 0)
            {
                MessageBox.Show("Please select at least one day.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpEndTime.Value.TimeOfDay <= dtpStartTime.Value.TimeOfDay)
            {
                MessageBox.Show("End time must be after start time.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string startTime = dtpStartTime.Value.ToString("hh:mm tt");
            string endTime = dtpEndTime.Value.ToString("hh:mm tt");

            try
            {
                using (var conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    int savedCount = 0;
                    int skippedCount = 0;

                    List<DateTime> datesToInsert = GetNextFourWeeksDates(selectedDays);

                    foreach (DateTime date in datesToInsert)
                    {
                        using (var checkCmd = conn.CreateCommand())
                        {
                            checkCmd.CommandText = @"SELECT COUNT(*) FROM OptometristSchedules
                                                     WHERE OptometristName = ?
                                                     AND ScheduleDate = ?";
                            checkCmd.Parameters.Add("?", OleDbType.VarChar).Value = optometristName;
                            checkCmd.Parameters.Add("?", OleDbType.Date).Value = date.Date;

                            int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (exists > 0)
                            {
                                skippedCount++;
                                continue;
                            }
                        }

                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = @"INSERT INTO OptometristSchedules
                                               (OptometristName, ScheduleDate, StartTime, EndTime, IsAvailable)
                                                VALUES (?, ?, ?, ?, True)";
                            cmd.Parameters.Add("?", OleDbType.VarChar).Value = optometristName;
                            cmd.Parameters.Add("?", OleDbType.Date).Value = date.Date;
                            cmd.Parameters.Add("?", OleDbType.VarChar).Value = startTime;
                            cmd.Parameters.Add("?", OleDbType.VarChar).Value = endTime;
                            cmd.ExecuteNonQuery();
                            savedCount++;
                        }
                    }

                    string message = $"Schedule saved successfully!\n{savedCount} date(s) added.";
                    if (skippedCount > 0)
                        message += $"\n{skippedCount} date(s) skipped (already existed).";

                    MessageBox.Show(message, "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving schedule: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private List<DayOfWeek> GetSelectedDays()
        {
            var days = new List<DayOfWeek>();
            if (chkMonday.Checked) days.Add(DayOfWeek.Monday);
            if (chkTuesday.Checked) days.Add(DayOfWeek.Tuesday);
            if (chkWednesday.Checked) days.Add(DayOfWeek.Wednesday);
            if (chkThursday.Checked) days.Add(DayOfWeek.Thursday);
            if (chkFriday.Checked) days.Add(DayOfWeek.Friday);
            if (chkSaturday.Checked) days.Add(DayOfWeek.Saturday);
            if (chkSunday.Checked) days.Add(DayOfWeek.Sunday);
            return days;
        }

        private List<DateTime> GetNextFourWeeksDates(List<DayOfWeek> selectedDays)
        {
            var dates = new List<DateTime>();
            DateTime start = DateTime.Today;
            DateTime end = DateTime.Today.AddDays(28);

            for (DateTime d = start; d <= end; d = d.AddDays(1))
            {
                if (selectedDays.Contains(d.DayOfWeek))
                    dates.Add(d);
            }

            return dates;
        }
    }
}