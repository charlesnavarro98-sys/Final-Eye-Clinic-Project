using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Eye_Clinic_Management_System
{
    public partial class AdminConsultation : Form
    {
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        private int currentUserID;
        private string currentFirstName;
        private string currentLastName;
        private DataTable consultationsTable;
        private bool editMode = false;

        public AdminConsultation(
    int userID,
    string firstName,
    string lastName)
        {
            InitializeComponent();

            currentUserID = userID;
            currentFirstName = firstName;
            currentLastName = lastName;

            button5.Click += button5_Click;
            button9.Click += button9_Click;
            button6.Click += button6_Click;
            button10.Click += button10_Click;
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



        private void AdminConsultation_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None; // IMPORTANT
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));

            SetActiveButton(button3);
        }




        private void label2_Click(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }

        // Search
        private void button5_Click(object sender, EventArgs e)
        {
            string patientName = textBox1?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(patientName))
            {
                MessageBox.Show("Please enter a patient name to search.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT UserID, Patient, DateConsultation, Notes, Optometrist
                                        FROM   Consultations
                                        WHERE  UCase([Patient]) = UCase(?)";
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = patientName;

                    var adapter = new OleDbDataAdapter(cmd);
                    var table = new DataTable();
                    adapter.Fill(table);

                    if (table.Rows.Count == 0)
                    {
                        MessageBox.Show("No consultations found for that patient.", "Search",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dataGridView1.DataSource = null;
                        consultationsTable = null;
                        return;
                    }

                    consultationsTable = table;
                    dataGridView1.DataSource = consultationsTable;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridView1.ReadOnly = true;
                    dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

                    if (dataGridView1.Columns.Contains("DateConsultation"))
                        dataGridView1.Columns["DateConsultation"].DefaultCellStyle.Format = "g";

                    if (editMode)
                    {
                        button9.Text = "Edit Details";
                        editMode = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search failed: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Edit / Save toggle
        private void button9_Click(object sender, EventArgs e)
        {
            if (consultationsTable == null || consultationsTable.Rows.Count == 0)
            {
                MessageBox.Show("Please search for a patient first.", "Edit",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!editMode)
            {
                dataGridView1.ReadOnly = false;
                dataGridView1.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
                button9.Text = "Save Details";
                editMode = true;
            }
            else
            {
                try
                {
                    dataGridView1.EndEdit();

                    using (var conn = new OleDbConnection(connectionString))
                    {
                        conn.Open();

                        foreach (DataRow row in consultationsTable.Rows)
                        {
                            if (row.RowState != DataRowState.Modified) continue;

                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.CommandText = @"UPDATE Consultations
                                                    SET Patient          = ?,
                                                        DateConsultation = ?,
                                                        Notes            = ?,
                                                        Optometrist      = ?
                                                    WHERE UserID = ?";

                                cmd.Parameters.Add("?", OleDbType.VarChar).Value =
                                    row["Patient"] == DBNull.Value ? "" : row["Patient"].ToString();

                                cmd.Parameters.Add("?", OleDbType.Date).Value =
                                    row["DateConsultation"] == DBNull.Value
                                        ? (object)DBNull.Value
                                        : Convert.ToDateTime(row["DateConsultation"]);

                                cmd.Parameters.Add("?", OleDbType.VarChar).Value =
                                    row["Notes"] == DBNull.Value ? "" : row["Notes"].ToString();

                                cmd.Parameters.Add("?", OleDbType.VarChar).Value =
                                    row["Optometrist"] == DBNull.Value ? "" : row["Optometrist"].ToString();

                                cmd.Parameters.Add("?", OleDbType.Integer).Value =
                                    Convert.ToInt32(row["UserID"]);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        consultationsTable.AcceptChanges();
                    }

                    dataGridView1.ReadOnly = true;
                    dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;
                    button9.Text = "Edit Details";
                    editMode = false;

                    MessageBox.Show("Changes saved successfully.", "Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to save changes: {ex.Message}", "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Delete highlighted row
        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || consultationsTable == null)
            {
                MessageBox.Show("Please select a row to delete.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Are you sure you want to delete this consultation? This cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                int selectedIndex = dataGridView1.CurrentRow.Index;
                DataRow row = consultationsTable.Rows[selectedIndex];
                int userID = Convert.ToInt32(row["UserID"]);

                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Consultations WHERE UserID = ?";
                    cmd.Parameters.Add("?", OleDbType.Integer).Value = userID;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                consultationsTable.Rows.RemoveAt(selectedIndex);
                consultationsTable.AcceptChanges();

                MessageBox.Show("Consultation deleted successfully.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete consultation: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // View All
        private void button10_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT UserID, Patient, DateConsultation, Notes, Optometrist FROM Consultations ORDER BY DateConsultation DESC";

                    var adapter = new OleDbDataAdapter(cmd);
                    var table = new DataTable();
                    adapter.Fill(table);

                    if (table.Rows.Count == 0)
                    {
                        MessageBox.Show("No consultations found.", "View All",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dataGridView1.DataSource = null;
                        consultationsTable = null;
                        return;
                    }

                    consultationsTable = table;
                    dataGridView1.DataSource = consultationsTable;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridView1.ReadOnly = true;
                    dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

                    if (dataGridView1.Columns.Contains("DateConsultation"))
                        dataGridView1.Columns["DateConsultation"].DefaultCellStyle.Format = "g";

                    if (editMode)
                    {
                        button9.Text = "Edit Details";
                        editMode = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load consultations: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Navigation
        private void button8_Click(object sender, EventArgs e)
        {
            new Login().Show();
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

        private void button4_Click(object sender, EventArgs e)
        {
            new AdminDashboard(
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

        private void button3_Click(object sender, EventArgs e)
        {
            new AdminConsultation(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            new AdminInventory(
                currentUserID,
                currentFirstName,
                currentLastName
            ).Show();

            this.Hide();
        }

        private void button12_Click(object sender, EventArgs e)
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