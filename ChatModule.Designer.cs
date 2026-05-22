namespace Eye_Clinic_Management_System
{
    partial class ChatModule
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlLeft = new Panel();
            lblUsersHeader = new Label();
            cboRoleFilter = new ComboBox();
            flpUsers = new FlowLayoutPanel();
            pnlRight = new Panel();
            panelMessages = new FlowLayoutPanel();
            pnlInputArea = new Panel();
            txtMessage = new TextBox();
            btnSend = new Button();
            pnlChatHeader = new Panel();
            lblCurrentChat = new Label();
            timerRefresh = new System.Windows.Forms.Timer(components);
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlInputArea.SuspendLayout();
            pnlChatHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(245, 247, 250);
            pnlLeft.Controls.Add(lblUsersHeader);
            pnlLeft.Controls.Add(cboRoleFilter);
            pnlLeft.Controls.Add(flpUsers);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(6);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(500, 1600);
            pnlLeft.TabIndex = 1;
            // 
            // lblUsersHeader
            // 
            lblUsersHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUsersHeader.ForeColor = Color.FromArgb(30, 58, 95);
            lblUsersHeader.Location = new Point(28, 32);
            lblUsersHeader.Margin = new Padding(6, 0, 6, 0);
            lblUsersHeader.Name = "lblUsersHeader";
            lblUsersHeader.Size = new Size(371, 75);
            lblUsersHeader.TabIndex = 0;
            lblUsersHeader.Text = "Contacts";
            // 
            // cboRoleFilter
            // 
            cboRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoleFilter.Font = new Font("Segoe UI", 10F);
            cboRoleFilter.Location = new Point(28, 128);
            cboRoleFilter.Margin = new Padding(6);
            cboRoleFilter.Name = "cboRoleFilter";
            cboRoleFilter.Size = new Size(460, 45);
            cboRoleFilter.TabIndex = 1;
            cboRoleFilter.SelectedIndexChanged += cboRoleFilter_SelectedIndexChanged;
            // 
            // flpUsers
            // 
            flpUsers.AutoScroll = true;
            flpUsers.BackColor = Color.FromArgb(245, 247, 250);
            flpUsers.FlowDirection = FlowDirection.TopDown;
            flpUsers.Location = new Point(28, 202);
            flpUsers.Name = "flpUsers";
            flpUsers.Size = new Size(470, 1249);
            flpUsers.TabIndex = 2;
            flpUsers.WrapContents = false;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White; 
            pnlRight.Controls.Add(panelMessages);
            pnlRight.Controls.Add(pnlInputArea);
            pnlRight.Controls.Add(pnlChatHeader);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(500, 0);
            pnlRight.Margin = new Padding(6);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(1411, 1600);
            pnlRight.TabIndex = 0;
            // 
            // rtbMessages
            // 
            // 
            // panelMessages
            // 
            panelMessages.AutoScroll = true;
            panelMessages.BackColor = Color.FromArgb(252, 253, 255);
            panelMessages.Dock = DockStyle.Fill;
            panelMessages.FlowDirection = FlowDirection.TopDown;
            panelMessages.Location = new Point(0, 128);
            panelMessages.Name = "panelMessages";
            panelMessages.Padding = new Padding(10);
            panelMessages.Size = new Size(1411, 1323);
            panelMessages.TabIndex = 0;
            panelMessages.WrapContents = false;
            // 
            // pnlInputArea
            // 
            pnlInputArea.BackColor = Color.FromArgb(245, 247, 250);
            pnlInputArea.Controls.Add(txtMessage);
            pnlInputArea.Controls.Add(btnSend);
            pnlInputArea.Dock = DockStyle.Bottom;
            pnlInputArea.Location = new Point(0, 1451);
            pnlInputArea.Margin = new Padding(6);
            pnlInputArea.Name = "pnlInputArea";
            pnlInputArea.Size = new Size(1411, 149);
            pnlInputArea.TabIndex = 1;
            // 
            // txtMessage
            // 
            txtMessage.BorderStyle = BorderStyle.FixedSingle;
            txtMessage.Font = new Font("Segoe UI", 10F);
            txtMessage.Location = new Point(28, 32);
            txtMessage.Margin = new Padding(6);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(1075, 43);
            txtMessage.TabIndex = 0;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(0, 120, 212);
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(1133, 26);
            btnSend.Margin = new Padding(6);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(186, 85);
            btnSend.TabIndex = 1;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // pnlChatHeader
            // 
            pnlChatHeader.BackColor = Color.White;
            pnlChatHeader.Controls.Add(lblCurrentChat);
            pnlChatHeader.Dock = DockStyle.Top;
            pnlChatHeader.Location = new Point(0, 0);
            pnlChatHeader.Margin = new Padding(6);
            pnlChatHeader.Name = "pnlChatHeader";
            pnlChatHeader.Size = new Size(1411, 128);
            pnlChatHeader.TabIndex = 2;
            // 
            // lblCurrentChat
            // 
            lblCurrentChat.Dock = DockStyle.Fill;
            lblCurrentChat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCurrentChat.ForeColor = Color.FromArgb(30, 58, 95);
            lblCurrentChat.Location = new Point(0, 0);
            lblCurrentChat.Margin = new Padding(6, 0, 6, 0);
            lblCurrentChat.Name = "lblCurrentChat";
            lblCurrentChat.Padding = new Padding(28, 0, 0, 0);
            lblCurrentChat.Size = new Size(1411, 128);
            lblCurrentChat.TabIndex = 0;
            lblCurrentChat.Text = "Select a contact to start chatting!";
            lblCurrentChat.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ChatModule
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1911, 1600);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            Margin = new Padding(6);
            Name = "ChatModule";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clinic Chat";
            Load += ChatModule_Load_1;
            pnlLeft.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlInputArea.ResumeLayout(false);
            pnlInputArea.PerformLayout();
            pnlChatHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private Panel pnlRight;
        private Panel pnlChatHeader;
        private Panel pnlInputArea;
        private Label lblUsersHeader;
        
        private ComboBox cboRoleFilter;
        private TextBox txtMessage;
        private Button btnSend;
        private System.Windows.Forms.Timer timerRefresh;
        private Label lblCurrentChat;

        private FlowLayoutPanel panelMessages;
    }
}