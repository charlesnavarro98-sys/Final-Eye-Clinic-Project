namespace Eye_Clinic_Management_System
{
    partial class SignUp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SignUp));
            button2 = new Button();
            pictureBox1 = new PictureBox();
            comboBox1 = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            textBox2 = new TextBox();
            label5 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label9 = new Label();
            textBox3 = new TextBox();
            label14 = new Label();
            label11 = new Label();
            label12 = new Label();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.Font = new Font("Candara", 9F, FontStyle.Bold);
            button2.ForeColor = Color.SteelBlue;
            button2.Location = new Point(173, 971);
            button2.Name = "button2";
            button2.Size = new Size(249, 59);
            button2.TabIndex = 31;
            button2.Text = "⮜ Back to Login";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(373, 77);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(134, 113);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 28;
            pictureBox1.TabStop = false;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Receptionist", "Optometrist", "Admin", "Customer" });
            comboBox1.Location = new Point(176, 629);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(514, 40);
            comboBox1.TabIndex = 27;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(13, 30, 51);
            label7.Location = new Point(176, 596);
            label7.Name = "label7";
            label7.Size = new Size(99, 30);
            label7.TabIndex = 25;
            label7.Text = "🏷 ROLE";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(13, 30, 51);
            label6.Location = new Point(176, 443);
            label6.Name = "label6";
            label6.Size = new Size(160, 30);
            label6.TabIndex = 24;
            label6.Text = "🔒 PASSWORD";
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Location = new Point(176, 476);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(514, 39);
            textBox2.TabIndex = 23;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(13, 30, 51);
            label5.Location = new Point(176, 371);
            label5.Name = "label5";
            label5.Size = new Size(159, 30);
            label5.TabIndex = 22;
            label5.Text = "👤 USERNAME";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(176, 404);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(514, 39);
            textBox1.TabIndex = 21;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Book Antiqua", 7.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(288, 244);
            label3.Name = "label3";
            label3.Size = new Size(326, 26);
            label3.TabIndex = 20;
            label3.Text = "Fill in the details below to register";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Book Antiqua", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(227, 193);
            label4.Name = "label4";
            label4.Size = new Size(427, 51);
            label4.TabIndex = 19;
            label4.Text = "Create New Account";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(13, 30, 51);
            label9.Location = new Point(176, 518);
            label9.Name = "label9";
            label9.Size = new Size(205, 30);
            label9.TabIndex = 33;
            label9.Text = "📧 EMAIL ADDRESS";
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Location = new Point(176, 554);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(514, 39);
            textBox3.TabIndex = 32;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.Transparent;
            label14.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.FromArgb(13, 30, 51);
            label14.Location = new Point(176, 722);
            label14.Name = "label14";
            label14.Size = new Size(132, 30);
            label14.TabIndex = 40;
            label14.Text = "FIRST NAME";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(13, 30, 51);
            label11.Location = new Point(169, 817);
            label11.Name = "label11";
            label11.Size = new Size(236, 30);
            label11.TabIndex = 41;
            label11.Text = "📞 CONTACT NUMBER";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Segoe UI Semibold", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(13, 30, 51);
            label12.Location = new Point(443, 722);
            label12.Name = "label12";
            label12.Size = new Size(127, 30);
            label12.TabIndex = 42;
            label12.Text = "LAST NAME";
            // 
            // textBox4
            // 
            textBox4.BorderStyle = BorderStyle.FixedSingle;
            textBox4.Location = new Point(176, 755);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(229, 39);
            textBox4.TabIndex = 43;
            // 
            // textBox5
            // 
            textBox5.BorderStyle = BorderStyle.FixedSingle;
            textBox5.Location = new Point(443, 755);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(247, 39);
            textBox5.TabIndex = 44;
            // 
            // textBox6
            // 
            textBox6.BorderStyle = BorderStyle.FixedSingle;
            textBox6.Location = new Point(176, 850);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(514, 39);
            textBox6.TabIndex = 45;
            // 
            // button1
            // 
            button1.BackColor = Color.SteelBlue;
            button1.Font = new Font("Candara", 9F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(431, 971);
            button1.Name = "button1";
            button1.Size = new Size(259, 59);
            button1.TabIndex = 46;
            button1.Text = "✍ Confirm Sign-Up";
            button1.UseVisualStyleBackColor = false;
            // 
            // SignUp
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(878, 1125);
            Controls.Add(button1);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label14);
            Controls.Add(label9);
            Controls.Add(textBox3);
            Controls.Add(button2);
            Controls.Add(pictureBox1);
            Controls.Add(comboBox1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(textBox2);
            Controls.Add(label5);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label4);
            Name = "SignUp";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SignUp";
            Load += SignUp_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private PictureBox pictureBox1;
        private ComboBox comboBox1;
        private Label label7;
        private Label label6;
        private TextBox textBox2;
        private Label label5;
        private TextBox textBox1;
        private Label label3;
        private Label label4;
        private Label label9;
        private TextBox textBox3;
        private Label label14;
        private Label label11;
        private Label label12;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private Button button1;
    }
}