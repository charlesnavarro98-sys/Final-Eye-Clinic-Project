namespace Eye_Clinic_Management_System
{
    partial class CustomerAppointment
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panel2 = new Panel();
            button5 = new Button();
            label3 = new Label();
            label10 = new Label();
            button8 = new Button();
            button1 = new Button();
            button4 = new Button();
            label12 = new Label();
            reportspanel = new Panel();
            pnlBooking = new Panel();
            lblBookingTitle = new Label();
            lblSeparator = new Label();
            lblOptometrist = new Label();
            cmbOptometrist = new ComboBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            btnCheckSchedule = new Button();
            lblScheduleList = new Label();
            dgvSchedules = new DataGridView();
            btnBookAppointment = new Button();
            button2 = new Button();
            panel2.SuspendLayout();
            reportspanel.SuspendLayout();
            pnlBooking.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedules).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(30, 58, 95);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(button8);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(label12);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(400, 1086);
            panel2.TabIndex = 4;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(30, 58, 95);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI Semibold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ForeColor = SystemColors.ActiveCaption;
            button5.ImageAlign = ContentAlignment.MiddleLeft;
            button5.Location = new Point(0, 352);
            button5.Name = "button5";
            button5.Size = new Size(397, 46);
            button5.TabIndex = 55;
            button5.Text = "       💬 Chat ";
            button5.TextAlign = ContentAlignment.MiddleLeft;
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // label3
            // 
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(3, 144);
            label3.Name = "label3";
            label3.Size = new Size(397, 44);
            label3.TabIndex = 51;
            label3.Text = "─────────────────────────────────────────────────────────────────────────────";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.Control;
            label10.Location = new Point(42, 46);
            label10.Name = "label10";
            label10.Size = new Size(167, 45);
            label10.TabIndex = 37;
            label10.Text = "Welcome,";
            // 
            // button8
            // 
            button8.BackColor = Color.FromArgb(30, 58, 95);
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI Semibold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ForeColor = Color.IndianRed;
            button8.ImageAlign = ContentAlignment.MiddleLeft;
            button8.Location = new Point(25, 1028);
            button8.Name = "button8";
            button8.Size = new Size(257, 46);
            button8.TabIndex = 36;
            button8.Text = "\u23fb Logout";
            button8.TextAlign = ContentAlignment.MiddleLeft;
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(20, 40, 70);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(0, 278);
            button1.Name = "button1";
            button1.Size = new Size(394, 46);
            button1.TabIndex = 32;
            button1.Text = "       🗓 Set-Up Appointment";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(30, 58, 95);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI Semibold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = SystemColors.ActiveCaption;
            button4.ImageAlign = ContentAlignment.MiddleLeft;
            button4.Location = new Point(0, 191);
            button4.Name = "button4";
            button4.Size = new Size(397, 46);
            button4.TabIndex = 31;
            button4.Text = "       \U0001f6d2 Browse Products";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.ForeColor = SystemColors.ActiveCaption;
            label12.Location = new Point(42, 99);
            label12.Name = "label12";
            label12.Size = new Size(117, 32);
            label12.TabIndex = 22;
            label12.Text = "Customer";
            // 
            // reportspanel
            // 
            reportspanel.AutoScroll = true;
            reportspanel.BackColor = Color.FromArgb(240, 244, 248);
            reportspanel.Controls.Add(pnlBooking);
            reportspanel.Dock = DockStyle.Fill;
            reportspanel.Location = new Point(400, 0);
            reportspanel.Name = "reportspanel";
            reportspanel.Size = new Size(1195, 1086);
            reportspanel.TabIndex = 5;
            // 
            // pnlBooking
            // 
            pnlBooking.BackColor = Color.White;
            pnlBooking.Controls.Add(lblBookingTitle);
            pnlBooking.Controls.Add(lblSeparator);
            pnlBooking.Controls.Add(lblOptometrist);
            pnlBooking.Controls.Add(cmbOptometrist);
            pnlBooking.Controls.Add(lblDate);
            pnlBooking.Controls.Add(dtpDate);
            pnlBooking.Controls.Add(btnCheckSchedule);
            pnlBooking.Controls.Add(lblScheduleList);
            pnlBooking.Controls.Add(dgvSchedules);
            pnlBooking.Controls.Add(btnBookAppointment);
            pnlBooking.Location = new Point(40, 40);
            pnlBooking.Name = "pnlBooking";
            pnlBooking.Padding = new Padding(30);
            pnlBooking.Size = new Size(1100, 980);
            pnlBooking.TabIndex = 0;
            // 
            // lblBookingTitle
            // 
            lblBookingTitle.AutoSize = true;
            lblBookingTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookingTitle.ForeColor = Color.FromArgb(30, 58, 95);
            lblBookingTitle.Location = new Point(30, 30);
            lblBookingTitle.Name = "lblBookingTitle";
            lblBookingTitle.Size = new Size(556, 59);
            lblBookingTitle.TabIndex = 0;
            lblBookingTitle.Text = "🗓  Book an Appointment";
            // 
            // lblSeparator
            // 
            lblSeparator.BackColor = Color.FromArgb(30, 58, 95);
            lblSeparator.Location = new Point(30, 80);
            lblSeparator.Name = "lblSeparator";
            lblSeparator.Size = new Size(1040, 2);
            lblSeparator.TabIndex = 1;
            // 
            // lblOptometrist
            // 
            lblOptometrist.AutoSize = true;
            lblOptometrist.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOptometrist.ForeColor = Color.FromArgb(60, 80, 110);
            lblOptometrist.Location = new Point(30, 110);
            lblOptometrist.Name = "lblOptometrist";
            lblOptometrist.Size = new Size(365, 37);
            lblOptometrist.TabIndex = 2;
            lblOptometrist.Text = "STEP 1 — Select Optometrist";
            // 
            // cmbOptometrist
            // 
            cmbOptometrist.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOptometrist.FlatStyle = FlatStyle.Flat;
            cmbOptometrist.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbOptometrist.Location = new Point(30, 145);
            cmbOptometrist.Name = "cmbOptometrist";
            cmbOptometrist.Size = new Size(380, 45);
            cmbOptometrist.TabIndex = 0;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.ForeColor = Color.FromArgb(60, 80, 110);
            lblDate.Location = new Point(30, 210);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(447, 37);
            lblDate.TabIndex = 3;
            lblDate.Text = "STEP 2 — Select Appointment Date";
            // 
            // dtpDate
            // 
            dtpDate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDate.Location = new Point(30, 250);
            dtpDate.MinDate = new DateTime(2026, 5, 11, 0, 0, 0, 0);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(475, 43);
            dtpDate.TabIndex = 1;
            // 
            // btnCheckSchedule
            // 
            btnCheckSchedule.BackColor = Color.FromArgb(30, 58, 95);
            btnCheckSchedule.Cursor = Cursors.Hand;
            btnCheckSchedule.FlatAppearance.BorderSize = 0;
            btnCheckSchedule.FlatStyle = FlatStyle.Flat;
            btnCheckSchedule.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckSchedule.ForeColor = Color.White;
            btnCheckSchedule.Location = new Point(30, 310);
            btnCheckSchedule.Name = "btnCheckSchedule";
            btnCheckSchedule.Size = new Size(220, 48);
            btnCheckSchedule.TabIndex = 2;
            btnCheckSchedule.Text = "🔍  Check Schedule";
            btnCheckSchedule.UseVisualStyleBackColor = false;
            btnCheckSchedule.Click += btnCheckSchedule_Click;
            // 
            // lblScheduleList
            // 
            lblScheduleList.AutoSize = true;
            lblScheduleList.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScheduleList.ForeColor = Color.FromArgb(60, 80, 110);
            lblScheduleList.Location = new Point(30, 385);
            lblScheduleList.Name = "lblScheduleList";
            lblScheduleList.Size = new Size(380, 37);
            lblScheduleList.TabIndex = 4;
            lblScheduleList.Text = "STEP 3 — Available Schedules";
            // 
            // dgvSchedules
            // 
            dgvSchedules.AllowUserToAddRows = false;
            dgvSchedules.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(245, 248, 252);
            dgvSchedules.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedules.BackgroundColor = Color.White;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(30, 58, 95);
            dataGridViewCellStyle4.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvSchedules.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvSchedules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSchedules.EnableHeadersVisualStyles = false;
            dgvSchedules.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvSchedules.GridColor = Color.FromArgb(220, 228, 238);
            dgvSchedules.Location = new Point(30, 425);
            dgvSchedules.MultiSelect = false;
            dgvSchedules.Name = "dgvSchedules";
            dgvSchedules.ReadOnly = true;
            dgvSchedules.RowHeadersVisible = false;
            dgvSchedules.RowHeadersWidth = 82;
            dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedules.Size = new Size(1040, 415);
            dgvSchedules.TabIndex = 3;
            // 
            // btnBookAppointment
            // 
            btnBookAppointment.BackColor = Color.FromArgb(34, 139, 87);
            btnBookAppointment.Cursor = Cursors.Hand;
            btnBookAppointment.FlatAppearance.BorderSize = 0;
            btnBookAppointment.FlatStyle = FlatStyle.Flat;
            btnBookAppointment.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBookAppointment.ForeColor = Color.White;
            btnBookAppointment.Location = new Point(30, 870);
            btnBookAppointment.Name = "btnBookAppointment";
            btnBookAppointment.Size = new Size(260, 52);
            btnBookAppointment.TabIndex = 4;
            btnBookAppointment.Text = "✅  Book Appointment";
            btnBookAppointment.UseVisualStyleBackColor = false;
            btnBookAppointment.Click += btnBookAppointment_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(30, 58, 95);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ActiveCaption;
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(-3, 420);
            button2.Name = "button2";
            button2.Size = new Size(397, 46);
            button2.TabIndex = 56;
            button2.Text = "       🔔 Notifications ";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // CustomerAppointment
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1595, 1086);
            Controls.Add(reportspanel);
            Controls.Add(panel2);
            Name = "CustomerAppointment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer Appointment";
            Load += CustomerAppointment_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            reportspanel.ResumeLayout(false);
            pnlBooking.ResumeLayout(false);
            pnlBooking.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedules).EndInit();
            ResumeLayout(false);
        }

        #endregion

        // ── Controls ────────────────────────────────────────────────────────
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel reportspanel;

        // Booking controls
        private System.Windows.Forms.Panel pnlBooking;
        private System.Windows.Forms.Label lblBookingTitle;
        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Label lblOptometrist;
        private System.Windows.Forms.ComboBox cmbOptometrist;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnCheckSchedule;
        private System.Windows.Forms.Label lblScheduleList;
        private System.Windows.Forms.DataGridView dgvSchedules;
        private System.Windows.Forms.Button btnBookAppointment;
        private Button button5;
        private Button button2;
    }
}