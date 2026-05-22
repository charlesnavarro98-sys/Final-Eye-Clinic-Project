using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Eye_Clinic_Management_System
{
    public partial class ChatModule : Form
    {
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nochn\Downloads\Eye Clinic Final Database.accdb;Persist Security Info=False;";

        private int currentUserID;
        private string currentUserRole;
        private string currentUserFullName;

        private int selectedReceiverID;
        private string selectedReceiverRole;

        private void ChatModule_Load(object sender, EventArgs e)
        {
            cboRoleFilter.Items.Add("All");
            cboRoleFilter.Items.Add("Admin");
            cboRoleFilter.Items.Add("Optometrist");
            cboRoleFilter.Items.Add("Receptionist");
            cboRoleFilter.Items.Add("Customer");

            cboRoleFilter.SelectedIndex = 0;

            LoadUsers();

            timerRefresh.Interval = 2000;
            timerRefresh.Start();
        }

        private void LoadUsers()
        {
            flpUsers.Controls.Clear();

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT UserID, Role, FirstName, LastName
            FROM Users
            WHERE UserID <> ?
        ";

                if (cboRoleFilter.SelectedItem.ToString() != "All")
                {
                    query += " AND Role = ?";
                }

                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", currentUserID);

                    if (cboRoleFilter.SelectedItem.ToString() != "All")
                    {
                        cmd.Parameters.AddWithValue("?", cboRoleFilter.SelectedItem.ToString());
                    }

                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int userID =
                                Convert.ToInt32(reader["UserID"]);

                            string role =
                                reader["Role"].ToString();

                            string fullName =
                                reader["FirstName"].ToString() + " " +
                                reader["LastName"].ToString();

                            AddUserCard(userID, fullName, role);
                        }
                    }
                }
            }
        }

        private void AddUserCard(int userID, string fullName, string role)
        {
            // ================= CARD =================

            Panel card = new Panel();

            card.Width = 445;
            card.Height = 78;

            card.BackColor = Color.White;

            card.Margin = new Padding(0, 0, 0, 10);

            card.Cursor = Cursors.Hand;

            // Rounded corners
            GraphicsPath cardPath = new GraphicsPath();

            int radius = 18;

            cardPath.AddArc(0, 0, radius, radius, 180, 90);
            cardPath.AddArc(card.Width - radius, 0, radius, radius, 270, 90);
            cardPath.AddArc(card.Width - radius, card.Height - radius, radius, radius, 0, 90);
            cardPath.AddArc(0, card.Height - radius, radius, radius, 90, 90);

            card.Region = new Region(cardPath);

            // ================= SHADOW BORDER =================

            card.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.FromArgb(225, 230, 235), 1))
                {
                    e.Graphics.DrawPath(pen, cardPath);
                }
            };

            // ================= AVATAR =================

            Panel avatar = new Panel();

            avatar.Width = 48;
            avatar.Height = 48;

            avatar.Location = new Point(16, 15);

            avatar.BackColor = GetRoleColor(role);

            GraphicsPath avatarPath = new GraphicsPath();

            avatarPath.AddEllipse(0, 0, 48, 48);

            avatar.Region = new Region(avatarPath);

            // ================= INITIALS =================

            Label lblInitials = new Label();

            string initials = "";

            string[] names = fullName.Split(' ');

            foreach (string n in names)
            {
                if (!string.IsNullOrWhiteSpace(n))
                {
                    initials += n[0];
                }
            }

            lblInitials.Text =
                initials.Substring(0, Math.Min(2, initials.Length));

            lblInitials.ForeColor = Color.White;

            lblInitials.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            lblInitials.Dock = DockStyle.Fill;

            lblInitials.TextAlign =
                ContentAlignment.MiddleCenter;

            avatar.Controls.Add(lblInitials);

            // ================= NAME =================

            Label lblName = new Label();

            lblName.Text = fullName;

            lblName.Font =
                new Font("Segoe UI", 10.5f, FontStyle.Bold);

            lblName.ForeColor =
                Color.FromArgb(25, 45, 80);

            lblName.Location = new Point(78, 16);

            lblName.AutoSize = true;

            // ================= ROLE =================

            Label lblRole = new Label();

            lblRole.Text = role;

            lblRole.Font =
                new Font("Segoe UI", 8.5f);

            lblRole.ForeColor =
                Color.FromArgb(120, 125, 135);

            lblRole.Location = new Point(80, 42);

            lblRole.AutoSize = true;

            // ================= HOVER EFFECT =================

            void ApplyHover()
            {
                card.BackColor =
                    Color.FromArgb(240, 247, 255);
            }

            void RemoveHover()
            {
                card.BackColor = Color.White;
            }

            card.MouseEnter += (s, e) => ApplyHover();
            card.MouseLeave += (s, e) => RemoveHover();

            lblName.MouseEnter += (s, e) => ApplyHover();
            lblName.MouseLeave += (s, e) => RemoveHover();

            lblRole.MouseEnter += (s, e) => ApplyHover();
            lblRole.MouseLeave += (s, e) => RemoveHover();

            avatar.MouseEnter += (s, e) => ApplyHover();
            avatar.MouseLeave += (s, e) => RemoveHover();

            // ================= CLICK =================

            void OpenChat()
            {
                selectedReceiverID = userID;
                selectedReceiverRole = role;

                lblCurrentChat.Text =
                    fullName + " • " + role;

                LoadMessages();
            }

            card.Click += (s, e) => OpenChat();

            lblName.Click += (s, e) => OpenChat();

            lblRole.Click += (s, e) => OpenChat();

            avatar.Click += (s, e) => OpenChat();

            // ================= ADD CONTROLS =================

            card.Controls.Add(avatar);

            card.Controls.Add(lblName);

            card.Controls.Add(lblRole);

            flpUsers.Controls.Add(card);
        }

        private Color GetRoleColor(string role)
        {
            switch (role)
            {
                case "Admin":
                    return Color.FromArgb(231, 76, 60);

                case "Optometrist":
                    return Color.FromArgb(52, 152, 219);

                case "Receptionist":
                    return Color.FromArgb(46, 204, 113);

                case "Customer":
                    return Color.FromArgb(155, 89, 182);

                default:
                    return Color.Gray;
            }
        }

        private void cboRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        

        private void LoadMessages()
        {
            panelMessages.Controls.Clear();

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT *
            FROM Messages
            WHERE
            (
                SenderID = ? AND ReceiverID = ?
            )
            OR
            (
                SenderID = ? AND ReceiverID = ?
            )
            ORDER BY DateSent ASC
        ";

                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", currentUserID);
                    cmd.Parameters.AddWithValue("?", selectedReceiverID);
                    cmd.Parameters.AddWithValue("?", selectedReceiverID);
                    cmd.Parameters.AddWithValue("?", currentUserID);

                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string senderRole = reader["SenderRole"].ToString();
                            string message = reader["MessageText"].ToString();
                            string date = Convert.ToDateTime(reader["DateSent"])
                                .ToString("MMM dd yyyy hh:mm tt");

                            bool isCurrentUser =
    Convert.ToInt32(reader["SenderID"]) == currentUserID;

                            string senderName = senderRole;

                            AddMessageBubble(
                                senderName,
                                senderRole,
                                message,
                                Convert.ToDateTime(reader["DateSent"]),
                                isCurrentUser
                            );
                        }
                    }
                }
            }

            if (panelMessages.Controls.Count > 0)
            {
                panelMessages.ScrollControlIntoView(
                    panelMessages.Controls[
                        panelMessages.Controls.Count - 1
                    ]);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                MessageBox.Show("Enter a message.");
                return;
            }

            if (selectedReceiverID == 0)
            {
                MessageBox.Show("Please select a user to send a message to.");
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO Messages (SenderID, SenderRole, ReceiverID, ReceiverRole, MessageText, DateSent) VALUES (?, ?, ?, ?, ?, ?)";

                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.Add("?", OleDbType.Integer).Value = currentUserID;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = currentUserRole;
                    cmd.Parameters.Add("?", OleDbType.Integer).Value = selectedReceiverID;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = selectedReceiverRole;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = txtMessage.Text.Trim();
                    cmd.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;

                    cmd.ExecuteNonQuery();
                }
            }

            txtMessage.Clear();
            LoadMessages();
        }

        private void AddMessageBubble(
    string senderName,
    string role,
    string message,
    DateTime sentAt,
    bool isCurrentUser)
        {
            // MAIN CONTAINER
            Panel messageContainer = new Panel();
            messageContainer.Width = panelMessages.Width - 25; 
            messageContainer.Height = 140;
            messageContainer.Padding = new Padding(10);
            messageContainer.Margin = new Padding(0);

            // ALIGNMENT

            // BUBBLE PANEL
            Panel bubble = new Panel();
            bubble.AutoSize = true;
            bubble.Padding = new Padding(15);
            bubble.MaximumSize = new Size(350, 0);

            // MESSAGE LABEL
            Label lblMessage = new Label();
            lblMessage.AutoSize = true;
            lblMessage.MaximumSize = new Size(320, 0);
            lblMessage.Font = new Font("Segoe UI", 12);
            lblMessage.Text = message;

            // TIME LABEL
            Label lblTime = new Label();
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 9);
            lblTime.ForeColor = Color.Gray;
            lblTime.Text = sentAt.ToString("h:mm tt");

            // SENDER LABEL
            Label lblSender = new Label();
            lblSender.AutoSize = true;
            lblSender.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSender.Text = senderName;

            // COLORS + ALIGNMENT
            if (isCurrentUser)
            {
                bubble.BackColor = Color.FromArgb(46, 94, 170);
                lblMessage.ForeColor = Color.White;


                lblSender.TextAlign = ContentAlignment.MiddleRight;
                lblTime.TextAlign = ContentAlignment.MiddleRight;

                bubble.Location = new Point(
                    messageContainer.Width - bubble.Width - 30,
                    5);
            }
            else
            {
                bubble.BackColor = Color.White;
                lblMessage.ForeColor = Color.Black;

            }

            // ROUNDED STYLE FEEL
            bubble.BorderStyle = BorderStyle.None;

            // ADD CONTROLS
            bubble.Controls.Add(lblSender);
            bubble.Controls.Add(lblMessage);
            bubble.Controls.Add(lblTime);

            lblSender.Location = new Point(10, 8);

            lblMessage.Location = new Point(
                10,
                lblSender.Bottom + 5);

            lblTime.Location = new Point(
                10,
                lblMessage.Bottom + 8);

            bubble.Height = lblTime.Bottom + 10;
            messageContainer.Height = bubble.Height + 20;
            bubble.Width = Math.Max(
                lblMessage.Width + 30,
                180);

            // RIGHT ALIGN CURRENT USER
            if (isCurrentUser)
            {
                bubble.Left =
                    messageContainer.Width -
                    bubble.Width -
                    25;

                bubble.BackColor = Color.FromArgb(46, 94, 170);

                lblMessage.ForeColor = Color.White;
            }
            else
            {
                bubble.Left = 10;

                bubble.BackColor = Color.White;

                lblMessage.ForeColor = Color.Black;
            }

            messageContainer.Controls.Add(bubble);

            panelMessages.Controls.Add(messageContainer);

            panelMessages.ScrollControlIntoView(messageContainer);
        }
        private void txtMessage_TextChanged(object sender, EventArgs e)
        {

        }

        private void timerRefresh_Tick(object sender, EventArgs e)
        {
            if (selectedReceiverID > 0)
            {
                LoadMessages();
            }
        }

        public ChatModule(int userID, string role, string fullName)
        {
            InitializeComponent();

            // Make btnSend curved
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.BackColor = Color.FromArgb(46, 94, 170);
            btnSend.ForeColor = Color.White;
            btnSend.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSend.Cursor = Cursors.Hand;

            btnSend.Paint += (s, e) =>
            {
                Button btn = s as Button;
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                int radius = 20;
                Rectangle rect = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);

                GraphicsPath path = new GraphicsPath();
                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
                path.CloseFigure();

                // Fill background
                using (SolidBrush brush = new SolidBrush(btn.BackColor))
                    g.FillPath(brush, path);

                // Draw text
                TextRenderer.DrawText(g, btn.Text, btn.Font, rect, btn.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                btn.Region = new Region(path);
            };

            currentUserID = userID;
            currentUserRole = role;
            currentUserFullName = fullName;
        }

        public class ChatUser
        {
            public int UserID { get; set; }
            public string FullName { get; set; }
            public string Role { get; set; }

            public override string ToString()
            {
                return FullName;
            }
        }

        private FlowLayoutPanel flpUsers;   

        private void ChatModule_Load_1(object sender, EventArgs e)
        {
            cboRoleFilter.Items.Clear();

            cboRoleFilter.Items.Add("All");
            cboRoleFilter.Items.Add("Admin");
            cboRoleFilter.Items.Add("Optometrist");
            cboRoleFilter.Items.Add("Receptionist");
            cboRoleFilter.Items.Add("Customer");

            cboRoleFilter.SelectedIndex = 0;

            LoadUsers();

            

            timerRefresh.Interval = 2000;
            timerRefresh.Start();
        }

        
    }
}