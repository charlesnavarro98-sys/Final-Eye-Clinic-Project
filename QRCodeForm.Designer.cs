namespace Eye_Clinic_Management_System
{
    partial class QRCodeForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            titleBar = new Panel();
            lblTitle = new Label();
            btnClose = new Button();
            picQR = new PictureBox();
            lblInstruction = new Label();
            lblAmount = new Label();
            lblRef = new Label();
            btnDone = new Button();
            pictureBox1 = new PictureBox();
            titleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // titleBar
            // 
            titleBar.BackColor = Color.FromArgb(30, 58, 95);
            titleBar.Controls.Add(lblTitle);
            titleBar.Controls.Add(btnClose);
            titleBar.Dock = DockStyle.Top;
            titleBar.Location = new Point(0, 0);
            titleBar.Margin = new Padding(6);
            titleBar.Name = "titleBar";
            titleBar.Size = new Size(706, 90);
            titleBar.TabIndex = 0;
            titleBar.Paint += titleBar_Paint;
            titleBar.MouseDown += titleBar_MouseDown;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 23);
            lblTitle.Margin = new Padding(6, 0, 6, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(220, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Online Payment";
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Transparent;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F);
            btnClose.ForeColor = Color.FromArgb(170, 196, 224);
            btnClose.Location = new Point(628, 6);
            btnClose.Margin = new Padding(6);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(67, 77);
            btnClose.TabIndex = 1;
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // picQR
            // 
            picQR.Location = new Point(167, 117);
            picQR.Margin = new Padding(6);
            picQR.Name = "picQR";
            picQR.Size = new Size(371, 427);
            picQR.SizeMode = PictureBoxSizeMode.StretchImage;
            picQR.TabIndex = 1;
            picQR.TabStop = false;
            picQR.Visible = false;
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.Font = new Font("Segoe UI", 9F);
            lblInstruction.ForeColor = Color.Gray;
            lblInstruction.Location = new Point(93, 565);
            lblInstruction.Margin = new Padding(6, 0, 6, 0);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(512, 32);
            lblInstruction.TabIndex = 2;
            lblInstruction.Text = "Scan this QR code using GCash or any e-wallet";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblAmount.ForeColor = Color.FromArgb(30, 58, 95);
            lblAmount.Location = new Point(167, 619);
            lblAmount.Margin = new Padding(6, 0, 6, 0);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(287, 51);
            lblAmount.TabIndex = 3;
            lblAmount.Text = "Amount: P0.00";
            // 
            // lblRef
            // 
            lblRef.AutoSize = true;
            lblRef.Font = new Font("Segoe UI", 9F);
            lblRef.ForeColor = Color.Gray;
            lblRef.Location = new Point(167, 693);
            lblRef.Margin = new Padding(6, 0, 6, 0);
            lblRef.Name = "lblRef";
            lblRef.Size = new Size(231, 32);
            lblRef.TabIndex = 4;
            lblRef.Text = "Reference #: 000000";
            // 
            // btnDone
            // 
            btnDone.BackColor = Color.FromArgb(30, 58, 95);
            btnDone.FlatAppearance.BorderSize = 0;
            btnDone.FlatStyle = FlatStyle.Flat;
            btnDone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDone.ForeColor = Color.White;
            btnDone.Location = new Point(167, 757);
            btnDone.Margin = new Padding(6);
            btnDone.Name = "btnDone";
            btnDone.Size = new Size(371, 85);
            btnDone.TabIndex = 5;
            btnDone.Text = "Done";
            btnDone.UseVisualStyleBackColor = false;
            btnDone.Click += btnDone_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources._545bc48e_995c_4233_ae3a_f6540c27c55d1;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.ErrorImage = null;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(167, 135);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(371, 427);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // QRCodeForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(706, 885);
            Controls.Add(pictureBox1);
            Controls.Add(titleBar);
            Controls.Add(picQR);
            Controls.Add(lblInstruction);
            Controls.Add(lblAmount);
            Controls.Add(lblRef);
            Controls.Add(btnDone);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(6);
            Name = "QRCodeForm";
            StartPosition = FormStartPosition.CenterParent;
            titleBar.ResumeLayout(false);
            titleBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picQR).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel titleBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.PictureBox picQR;
        private System.Windows.Forms.Label lblInstruction;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblRef;
        private System.Windows.Forms.Button btnDone;
        private PictureBox pictureBox1;
    }
}