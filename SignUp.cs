using System;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Eye_Clinic_Management_System
{
    public partial class SignUp : Form
    {
        private const string ConnStr =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        public SignUp()
        {
            InitializeComponent();
            button1.Click += button1_Click;
            textBox1.KeyDown += TextBox_KeyDown;
            textBox2.KeyDown += TextBox_KeyDown;
            textBox3.KeyDown += TextBox_KeyDown;
            textBox4.KeyDown += TextBox_KeyDown;
            textBox5.KeyDown += TextBox_KeyDown;
            textBox6.KeyDown += TextBox_KeyDown;
        }


        private void RoundButton(Button btn, int radius)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Region = new Region(GetRoundedRect(btn.ClientRectangle, radius));
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1_Click(sender, e);
                e.SuppressKeyPress = true;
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
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void SignUp_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None; // IMPORTANT
            this.Region = new Region(GetRoundedRect(this.ClientRectangle, 25));

            RoundButton(button1, 20); // Register button
            RoundButton(button2, 20); // Back button
        }

        // Back to Login button
        private void button2_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Hide();
        }

        // Register button
        private void button1_Click(object? sender, EventArgs e)
        {
            var username = textBox1.Text.Trim();
            var password = textBox2.Text;
            var email = textBox3.Text.Trim();
            var role = comboBox1.SelectedItem?.ToString();
            var firstName = textBox4.Text.Trim();
            var lastName = textBox5.Text.Trim();
            var contact = textBox6.Text.Trim();

            // ── Validation ──────────────────────────────────────────────
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter a username.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter a password.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter an email address.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please select a role.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(firstName))
            {
                MessageBox.Show("Please enter your first name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(lastName))
            {
                MessageBox.Show("Please enter your last name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── Check if username already exists ─────────────────────────
            if (UsernameExists(username))
            {
                MessageBox.Show("A user with that username already exists. Choose another username.",
                    "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ── Insert into database ─────────────────────────────────────
            int newUserID = InsertUser(username, password, email, role, firstName, lastName, contact);

            if (newUserID <= 0)
            {
                MessageBox.Show("Registration failed due to a database error. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Registration successful!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // ── Route by role ────────────────────────────────────────────
            switch (role)
            {
                case "Admin":
                    new AdminDashboard(
                        newUserID,
                        firstName,
                        lastName
                    ).Show();

                    break;

                case "Receptionist":
                    new ReceptionistPatient(
                        newUserID,
                        firstName,
                        lastName
                    ).Show();
                    break;

                case "Optometrist":
                    new OptometristDashboard(
                        newUserID,
                        firstName,
                        lastName
                    ).Show();
                    break;

                case "Customer":
                    new CustomerProducts(
                        newUserID,
                        firstName,
                        lastName
                    ).Show();
                    break;

                default:
                    new Login().Show();
                    break;
            }

            this.Hide();
        }

        // ── Returns true if the username is already taken ────────────────
        private bool UsernameExists(string username)
        {
            const string sql = "SELECT COUNT(*) FROM Users WHERE Username = ?";

            try
            {
                using (var conn = new OleDbConnection(ConnStr))
                using (var cmd = new OleDbCommand(sql, conn))
                {
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = username;
                    conn.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ── Inserts the new user row and returns true on success ─────────
        private int InsertUser(
    string username,
    string password,
    string email,
    string role,
    string firstName,
    string lastName,
    string contact
)
        {
            const string sql = @"
        INSERT INTO Users
        (
            Username,
            [Password],
            Role,
            FirstName,
            LastName,
            [Contact Number],
            EmailAdd
        )
        VALUES
        (?, ?, ?, ?, ?, ?, ?)";

            try
            {
                using (var conn = new OleDbConnection(ConnStr))
                using (var cmd = new OleDbCommand(sql, conn))
                {
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = username;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = password;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = role;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = firstName;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = lastName;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = contact;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = email;

                    conn.Open();

                    int rows = cmd.ExecuteNonQuery();

                    if (rows <= 0)
                        return -1;

                    // Get latest inserted ID
                    cmd.CommandText = "SELECT @@IDENTITY";

                    int newUserID =
                        Convert.ToInt32(cmd.ExecuteScalar());

                    return newUserID;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Database error: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return -1;
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}