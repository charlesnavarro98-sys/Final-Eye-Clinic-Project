namespace Eye_Clinic_Management_System
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            label4 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            label5 = new Label();
            label6 = new Label();
            textBox2 = new TextBox();
            label7 = new Label();
            comboBox1 = new ComboBox();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            label8 = new Label();
            button2 = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Book Antiqua", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(13, 30, 51);
            label4.Location = new Point(182, 229);
            label4.Name = "label4";
            label4.Size = new Size(560, 44);
            label4.TabIndex = 3;
            label4.Text = "Eye Clinic Management System";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Book Antiqua", 7.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(13, 30, 51);
            label3.Location = new Point(356, 273);
            label3.Name = "label3";
            label3.Size = new Size(184, 26);
            label3.TabIndex = 4;
            label3.Text = "Sign in to continue";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(200, 466);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(514, 39);
            textBox1.TabIndex = 5;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Candara", 7.875F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(13, 30, 51);
            label5.Location = new Point(200, 433);
            label5.Name = "label5";
            label5.Size = new Size(149, 26);
            label5.TabIndex = 6;
            label5.Text = "👤 USERNAME";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Candara", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(13, 30, 51);
            label6.Location = new Point(199, 514);
            label6.Name = "label6";
            label6.Size = new Size(152, 26);
            label6.TabIndex = 8;
            label6.Text = "🔒 PASSWORD";
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Location = new Point(200, 547);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(514, 39);
            textBox2.TabIndex = 7;
            textBox2.UseSystemPasswordChar = true;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Candara", 7.875F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(13, 30, 51);
            label7.Location = new Point(202, 598);
            label7.Name = "label7";
            label7.Size = new Size(93, 26);
            label7.TabIndex = 10;
            label7.Text = "🏷 ROLE";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Receptionist", "Optometrist", "Admin", "Customer" });
            comboBox1.Location = new Point(203, 631);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(514, 40);
            comboBox1.TabIndex = 12;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(377, 79);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(166, 132);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = Color.SteelBlue;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Candara", 10.125F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(200, 734);
            button1.Name = "button1";
            button1.Size = new Size(517, 59);
            button1.TabIndex = 14;
            button1.Text = "➜ Login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Microsoft Sans Serif", 9F);
            label8.ForeColor = Color.FromArgb(13, 30, 51);
            label8.Location = new Point(438, 796);
            label8.Name = "label8";
            label8.Size = new Size(35, 29);
            label8.TabIndex = 15;
            label8.Text = "or";
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.FlatAppearance.BorderColor = Color.DodgerBlue;
            button2.FlatAppearance.BorderSize = 2;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Candara", 10.125F, FontStyle.Bold);
            button2.ForeColor = Color.SteelBlue;
            button2.Location = new Point(203, 837);
            button2.Name = "button2";
            button2.Size = new Size(511, 59);
            button2.TabIndex = 16;
            button2.Text = "✍ Sign Up";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe Fluent Icons", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(203, 1124);
            label1.Name = "label1";
            label1.Size = new Size(480, 37);
            label1.TabIndex = 18;
            label1.Text = "2026 Eye Clinic Management System. All rights reserved.";
            label1.Click += label1_Click_1;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 30, 51);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(893, 1170);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(label8);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(comboBox1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(textBox2);
            Controls.Add(label5);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label4);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login Page";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label4;
        private Label label3;
        private TextBox textBox1;
        private Label label5;
        private Label label6;
        private TextBox textBox2;
        private Label label7;
        private ComboBox comboBox1;
        private PictureBox pictureBox1;
        private Button button1;
        private Label label8;
        private Button button2;
        private Label label1;
    }
}
