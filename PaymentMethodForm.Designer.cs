namespace Eye_Clinic_Management_System
{
    partial class PaymentMethodForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            titleBar = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            btnClose = new System.Windows.Forms.Button();
            lblQuestion = new System.Windows.Forms.Label();
            lblSub = new System.Windows.Forms.Label();
            btnOnline = new System.Windows.Forms.Button();
            btnCounter = new System.Windows.Forms.Button();
            titleBar.SuspendLayout();
            SuspendLayout();

            // titleBar
            titleBar.BackColor = System.Drawing.Color.FromArgb(30, 58, 95);
            titleBar.Controls.Add(lblTitle);
            titleBar.Controls.Add(btnClose);
            titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            titleBar.Size = new System.Drawing.Size(420, 42);
            titleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(titleBar_MouseDown);

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(16, 11);
            lblTitle.Text = "Choose Payment Method";

            // btnClose
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.ForeColor = System.Drawing.Color.FromArgb(170, 196, 224);
            btnClose.BackColor = System.Drawing.Color.Transparent;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnClose.Location = new System.Drawing.Point(378, 3);
            btnClose.Size = new System.Drawing.Size(36, 36);
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += new System.EventHandler(btnClose_Click);

            // lblQuestion
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblQuestion.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            lblQuestion.Location = new System.Drawing.Point(20, 62);
            lblQuestion.Text = "How would you like to pay?";

            // lblSub
            lblSub.AutoSize = true;
            lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSub.ForeColor = System.Drawing.Color.Gray;
            lblSub.Location = new System.Drawing.Point(20, 92);
            lblSub.Text = "Select your preferred payment method below.";

            // btnOnline
            btnOnline.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnOnline.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(30, 58, 95);
            btnOnline.FlatAppearance.BorderSize = 2;
            btnOnline.BackColor = System.Drawing.Color.White;
            btnOnline.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            btnOnline.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnOnline.Location = new System.Drawing.Point(20, 125);
            btnOnline.Size = new System.Drawing.Size(180, 100);
            btnOnline.Text = "🌐\r\n\r\nOnline Payment";
            btnOnline.UseVisualStyleBackColor = false;
            btnOnline.Click += new System.EventHandler(btnOnline_Click);

            // btnCounter
            btnCounter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCounter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(30, 58, 95);
            btnCounter.FlatAppearance.BorderSize = 2;
            btnCounter.BackColor = System.Drawing.Color.White;
            btnCounter.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            btnCounter.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnCounter.Location = new System.Drawing.Point(220, 125);
            btnCounter.Size = new System.Drawing.Size(180, 100);
            btnCounter.Text = "🏪\r\n\r\nAt the Counter";
            btnCounter.UseVisualStyleBackColor = false;
            btnCounter.Click += new System.EventHandler(btnCounter_Click);

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(420, 250);
            Controls.Add(titleBar);
            Controls.Add(lblQuestion);
            Controls.Add(lblSub);
            Controls.Add(btnOnline);
            Controls.Add(btnCounter);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Name = "PaymentMethodForm";
            titleBar.ResumeLayout(false);
            titleBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel titleBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Button btnOnline;
        private System.Windows.Forms.Button btnCounter;
    }
}