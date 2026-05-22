namespace Eye_Clinic_Management_System
{
    partial class QuantityPickerForm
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
            lblPrompt = new System.Windows.Forms.Label();
            lblCount = new System.Windows.Forms.Label();
            btnMinus = new System.Windows.Forms.Button();
            btnPlus = new System.Windows.Forms.Button();
            trackBar = new System.Windows.Forms.TrackBar();
            lblMin = new System.Windows.Forms.Label();
            lblMax = new System.Windows.Forms.Label();
            btnCancel = new System.Windows.Forms.Button();
            btnConfirm = new System.Windows.Forms.Button();
            titleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar).BeginInit();
            SuspendLayout();

            // titleBar
            titleBar.BackColor = System.Drawing.Color.FromArgb(30, 58, 95);
            titleBar.Controls.Add(lblTitle);
            titleBar.Controls.Add(btnClose);
            titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            titleBar.Location = new System.Drawing.Point(0, 0);
            titleBar.Name = "titleBar";
            titleBar.Size = new System.Drawing.Size(360, 42);
            titleBar.TabIndex = 0;
            titleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(titleBar_MouseDown);

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(16, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Buy Product";

            // btnClose
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.ForeColor = System.Drawing.Color.FromArgb(170, 196, 224);
            btnClose.BackColor = System.Drawing.Color.Transparent;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnClose.Location = new System.Drawing.Point(318, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(36, 36);
            btnClose.TabIndex = 1;
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += new System.EventHandler(btnClose_Click);

            // lblPrompt
            lblPrompt.AutoSize = true;
            lblPrompt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblPrompt.ForeColor = System.Drawing.Color.Gray;
            lblPrompt.Location = new System.Drawing.Point(20, 58);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.TabIndex = 2;
            lblPrompt.Text = "Enter quantity to buy (1–100):";

            // btnMinus
            btnMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMinus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 200, 200);
            btnMinus.Font = new System.Drawing.Font("Segoe UI", 14F);
            btnMinus.Location = new System.Drawing.Point(60, 88);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new System.Drawing.Size(40, 40);
            btnMinus.TabIndex = 3;
            btnMinus.Text = "−";
            btnMinus.UseVisualStyleBackColor = true;
            btnMinus.Click += new System.EventHandler(btnMinus_Click);

            // lblCount
            lblCount.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblCount.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            lblCount.Location = new System.Drawing.Point(108, 88);
            lblCount.Name = "lblCount";
            lblCount.Size = new System.Drawing.Size(140, 40);
            lblCount.TabIndex = 4;
            lblCount.Text = "1";
            lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnPlus
            btnPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPlus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 200, 200);
            btnPlus.Font = new System.Drawing.Font("Segoe UI", 14F);
            btnPlus.Location = new System.Drawing.Point(256, 88);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new System.Drawing.Size(40, 40);
            btnPlus.TabIndex = 5;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = true;
            btnPlus.Click += new System.EventHandler(btnPlus_Click);

            // trackBar
            trackBar.Location = new System.Drawing.Point(20, 142);
            trackBar.Minimum = 1;
            trackBar.Maximum = 100;
            trackBar.Value = 1;
            trackBar.TickFrequency = 10;
            trackBar.Name = "trackBar";
            trackBar.Size = new System.Drawing.Size(320, 45);
            trackBar.TabIndex = 6;
            trackBar.Scroll += new System.EventHandler(trackBar_Scroll);

            // lblMin
            lblMin.AutoSize = true;
            lblMin.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblMin.ForeColor = System.Drawing.Color.Gray;
            lblMin.Location = new System.Drawing.Point(20, 185);
            lblMin.Name = "lblMin";
            lblMin.TabIndex = 7;
            lblMin.Text = "1";

            // lblMax
            lblMax.AutoSize = true;
            lblMax.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblMax.ForeColor = System.Drawing.Color.Gray;
            lblMax.Location = new System.Drawing.Point(322, 185);
            lblMax.Name = "lblMax";
            lblMax.TabIndex = 8;
            lblMax.Text = "100";

            // btnCancel
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 200, 200);
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnCancel.ForeColor = System.Drawing.Color.Gray;
            btnCancel.Location = new System.Drawing.Point(20, 210);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(150, 40);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += new System.EventHandler(btnCancel_Click);

            // btnConfirm
            btnConfirm.BackColor = System.Drawing.Color.FromArgb(30, 58, 95);
            btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnConfirm.ForeColor = System.Drawing.Color.White;
            btnConfirm.Location = new System.Drawing.Point(188, 210);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new System.Drawing.Size(152, 40);
            btnConfirm.TabIndex = 10;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += new System.EventHandler(btnConfirm_Click);

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(360, 265);
            Controls.Add(titleBar);
            Controls.Add(lblPrompt);
            Controls.Add(btnMinus);
            Controls.Add(lblCount);
            Controls.Add(btnPlus);
            Controls.Add(trackBar);
            Controls.Add(lblMin);
            Controls.Add(lblMax);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "QuantityPickerForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "QuantityPickerForm";
            titleBar.ResumeLayout(false);
            titleBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel titleBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblPrompt;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnMinus;
        private System.Windows.Forms.Button btnPlus;
        private System.Windows.Forms.TrackBar trackBar;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.Label lblMax;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnConfirm;
    }
}