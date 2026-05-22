using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Eye_Clinic_Management_System
{
    public partial class AdminPatient : Form
    {
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";
        private int currentUserID;
        private string currentFirstName;
        private string currentLastName;
        private DataTable patientsTable;
        private bool editMode = false;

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

            var old = panel1.Controls["activeIndicator"];
            if (old != null) panel1.Controls.Remove(old);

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

        public AdminPatient(
    int userID,
    string firstName,
    string lastName)
        {
            InitializeComponent();

            currentUserID = userID;
            currentFirstName = firstName;
            currentLastName = lastName;

            button5.Click += button5_Click_1;
            button6.Click += button6_Click;
            button9.Click += button9_Click;
            button10.Click += button10_Click;
            textBox1.KeyDown += textBox1_KeyDown;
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

        private void label3_Click(object sender, EventArgs e) { }

        private void AdminPatient_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));
            SetActiveButton(button1);
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button6_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        // Search
        private void button6_Click(object sender, EventArgs e)
        {
            string fullName = textBox1?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Enter the patient's full name to search.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT UserID, Fullname, DateOfBirth, ContactNumber, Address, Email, Age, Gender
                                        FROM Patients
                                        WHERE UCase([Fullname]) = UCase(?)";
                    cmd.Parameters.AddWithValue("p1", fullName);

                    var adapter = new OleDbDataAdapter(cmd);
                    var table = new DataTable();
                    adapter.Fill(table);

                    if (table.Rows.Count == 0)
                    {
                        MessageBox.Show("Patient does not exist or has been typed incorrectly.", "Search",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dataGridView1.DataSource = null;
                        return;
                    }

                    patientsTable = table;
                    dataGridView1.DataSource = patientsTable;
                    ApplyColumnOrder();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search failed: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // View All
        private void button5_Click_1(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT UserID, Fullname, DateOfBirth, ContactNumber, Address, Email, Age, Gender
                                        FROM Patients";

                    var adapter = new OleDbDataAdapter(cmd);
                    var table = new DataTable();
                    adapter.Fill(table);

                    if (table.Rows.Count == 0)
                    {
                        MessageBox.Show("No patients found in the database.", "View All",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dataGridView1.DataSource = null;
                        return;
                    }

                    patientsTable = table;
                    dataGridView1.DataSource = patientsTable;
                    ApplyColumnOrder();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load patients: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        // Edit / Save toggle
        private void button9_Click(object sender, EventArgs e)
        {
            if (patientsTable == null || patientsTable.Rows.Count == 0)
            {
                MessageBox.Show("Please search or load patients first.", "Edit",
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

                        foreach (DataRow row in patientsTable.Rows)
                        {
                            if (row.RowState != DataRowState.Modified) continue;

                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.CommandText = @"UPDATE Patients
                                                    SET Fullname      = ?,
                                                        DateOfBirth   = ?,
                                                        ContactNumber = ?,
                                                        Address       = ?,
                                                        Email         = ?,
                                                        Age           = ?,
                                                        Gender        = ?
                                                    WHERE UserID = ?";

                                cmd.Parameters.Add("?", OleDbType.VarChar).Value =
                                    row["Fullname"] == DBNull.Value ? "" : row["Fullname"].ToString();

                                cmd.Parameters.Add("?", OleDbType.Date).Value =
                                    row["DateOfBirth"] == DBNull.Value ? (object)DBNull.Value : Convert.ToDateTime(row["DateOfBirth"]);

                                cmd.Parameters.Add("?", OleDbType.VarChar).Value =
                                    row["ContactNumber"] == DBNull.Value ? "" : row["ContactNumber"].ToString();

                                cmd.Parameters.Add("?", OleDbType.VarChar).Value =
                                    row["Address"] == DBNull.Value ? "" : row["Address"].ToString();

                                cmd.Parameters.Add("?", OleDbType.VarChar).Value =
                                    row["Email"] == DBNull.Value ? "" : row["Email"].ToString();

                                // Age — stored as a number in the DB
                                cmd.Parameters.Add("?", OleDbType.Integer).Value =
                                    row["Age"] == DBNull.Value ? (object)DBNull.Value : Convert.ToInt32(row["Age"]);

                                // Gender — stored as text
                                cmd.Parameters.Add("?", OleDbType.VarChar).Value =
                                    row["Gender"] == DBNull.Value ? "" : row["Gender"].ToString();

                                cmd.Parameters.Add("?", OleDbType.Integer).Value =
                                    Convert.ToInt32(row["UserID"]);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        patientsTable.AcceptChanges();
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
                    MessageBox.Show($"Failed to save: {ex.Message}", "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Delete highlighted row
        private void button10_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || patientsTable == null)
            {
                MessageBox.Show("Please select a row to delete.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Are you sure you want to delete this patient? This cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                int selectedIndex = dataGridView1.CurrentRow.Index;
                DataRow row = patientsTable.Rows[selectedIndex];
                int userID = Convert.ToInt32(row["UserID"]);

                using (var conn = new OleDbConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Patients WHERE UserID = ?";
                    cmd.Parameters.Add("?", OleDbType.Integer).Value = userID;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                patientsTable.Rows.RemoveAt(selectedIndex);
                patientsTable.AcceptChanges();

                MessageBox.Show("Patient deleted successfully.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete patient: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyColumnOrder()
        {
            // Updated to include Age and Gender in the desired display order
            var desiredOrder = new[] { "UserID", "Fullname", "DateOfBirth", "ContactNumber", "Address", "Email", "Age", "Gender" };
            for (int i = 0; i < desiredOrder.Length; i++)
            {
                if (dataGridView1.Columns.Contains(desiredOrder[i]))
                    dataGridView1.Columns[desiredOrder[i]].DisplayIndex = i;
            }
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.ScrollBars = ScrollBars.Both;
            dataGridView1.ReadOnly = true;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        // Navigation
        private void button8_Click(object sender, EventArgs e)
        {
            new Login().Show();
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

        private void button1_Click(object sender, EventArgs e)
        {
            new AdminPatient(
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


