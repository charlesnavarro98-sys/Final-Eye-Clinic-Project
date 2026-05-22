namespace Eye_Clinic_Management_System
{
    partial class NotificationsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            btnMarkRead = new Button();
            lblTitle = new Label();
            panelTop = new Panel();
            lblUnread = new Label();
            lblSubtitle = new Label();
            panelContainer = new Panel();
            btnRefresh = new Button();
            btnApprove = new Button();
            btnReject = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panelTop.SuspendLayout();
            panelContainer.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 244, 252);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(28, 57, 106);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 50;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(225, 235, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.Gainsboro;
            dataGridView1.Location = new Point(32, 32);
            dataGridView1.Margin = new Padding(5, 5, 5, 5);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.RowTemplate.Height = 45;
            dataGridView1.Size = new Size(1920, 688);
            dataGridView1.TabIndex = 0;
            // 
            // btnMarkRead
            // 
            btnMarkRead.BackColor = Color.FromArgb(28, 57, 106);
            btnMarkRead.FlatAppearance.BorderSize = 0;
            btnMarkRead.FlatStyle = FlatStyle.Flat;
            btnMarkRead.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnMarkRead.ForeColor = Color.White;
            btnMarkRead.Location = new Point(1595, 1048);
            btnMarkRead.Margin = new Padding(5, 5, 5, 5);
            btnMarkRead.Name = "btnMarkRead";
            btnMarkRead.Size = new Size(406, 88);
            btnMarkRead.TabIndex = 2;
            btnMarkRead.Text = "✓ Mark as Read";
            btnMarkRead.UseVisualStyleBackColor = false;
            btnMarkRead.Click += btnMarkRead_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(28, 57, 106);
            lblTitle.Location = new Point(65, 40);
            lblTitle.Margin = new Padding(5, 0, 5, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(485, 78);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🔔 Notifications";
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(lblUnread);
            panelTop.Controls.Add(lblSubtitle);
            panelTop.Controls.Add(lblTitle);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(5, 5, 5, 5);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(2066, 224);
            panelTop.TabIndex = 0;
            // 
            // lblUnread
            // 
            lblUnread.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUnread.BackColor = Color.FromArgb(28, 57, 106);
            lblUnread.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUnread.ForeColor = Color.White;
            lblUnread.Location = new Point(1757, 64);
            lblUnread.Margin = new Padding(5, 0, 5, 0);
            lblUnread.Name = "lblUnread";
            lblUnread.Size = new Size(244, 80);
            lblUnread.TabIndex = 2;
            lblUnread.Text = "Unread: 0";
            lblUnread.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 11F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(73, 136);
            lblSubtitle.Margin = new Padding(5, 0, 5, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(532, 41);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Stay updated with your latest activities.";
            // 
            // panelContainer
            // 
            panelContainer.BackColor = Color.White;
            panelContainer.Controls.Add(dataGridView1);
            panelContainer.Location = new Point(49, 256);
            panelContainer.Margin = new Padding(5, 5, 5, 5);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(1972, 752);
            panelContainer.TabIndex = 1;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(28, 57, 106);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(28, 57, 106);
            btnRefresh.Location = new Point(1294, 1048);
            btnRefresh.Margin = new Padding(5, 5, 5, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(260, 88);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "↻ Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.FromArgb(46, 125, 50);
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnApprove.ForeColor = Color.White;
            btnApprove.Location = new Point(693, 1048);
            btnApprove.Margin = new Padding(5, 5, 5, 5);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(260, 88);
            btnApprove.TabIndex = 4;
            btnApprove.Text = "✓ Approve";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnReject
            // 
            btnReject.BackColor = Color.FromArgb(198, 40, 40);
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReject.ForeColor = Color.White;
            btnReject.Location = new Point(986, 1048);
            btnReject.Margin = new Padding(5, 5, 5, 5);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(260, 88);
            btnReject.TabIndex = 5;
            btnReject.Text = "✕ Reject";
            btnReject.UseVisualStyleBackColor = false;
            btnReject.Click += btnReject_Click;
            // 
            // NotificationsForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(2066, 1184);
            Controls.Add(btnApprove);
            Controls.Add(btnReject);
            Controls.Add(btnRefresh);
            Controls.Add(btnMarkRead);
            Controls.Add(panelContainer);
            Controls.Add(panelTop);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5, 5, 5, 5);
            MaximizeBox = false;
            Name = "NotificationsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Notifications";
            Load += NotificationsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelContainer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnApprove;
        private Button btnReject;
        private DataGridView dataGridView1;
        private Button btnMarkRead;
        private Label lblTitle;
        private Panel panelTop;
        private Label lblSubtitle;
        private Panel panelContainer;
        private Label lblUnread;
        private Button btnRefresh;
    }
}