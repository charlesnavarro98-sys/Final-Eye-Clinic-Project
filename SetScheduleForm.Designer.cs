namespace Eye_Clinic_Management_System
{
    partial class SetScheduleForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();

            this.panelBody = new System.Windows.Forms.Panel();

            this.lblDaysHeader = new System.Windows.Forms.Label();
            this.panelDays = new System.Windows.Forms.Panel();

            this.chkMonday = new System.Windows.Forms.CheckBox();
            this.chkTuesday = new System.Windows.Forms.CheckBox();
            this.chkWednesday = new System.Windows.Forms.CheckBox();
            this.chkThursday = new System.Windows.Forms.CheckBox();
            this.chkFriday = new System.Windows.Forms.CheckBox();
            this.chkSaturday = new System.Windows.Forms.CheckBox();
            this.chkSunday = new System.Windows.Forms.CheckBox();

            this.panelTime = new System.Windows.Forms.Panel();
            this.lblStartTime = new System.Windows.Forms.Label();
            this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
            this.lblEndTime = new System.Windows.Forms.Label();
            this.dtpEndTime = new System.Windows.Forms.DateTimePicker();

            this.lblNote = new System.Windows.Forms.Label();

            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelTime.SuspendLayout();
            this.panelFooter.SuspendLayout();

            this.SuspendLayout();

            // ───────────────── FORM ─────────────────

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(560, 520);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SetScheduleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Set Weekly Schedule";
            this.Load += new System.EventHandler(this.SetScheduleForm_Load);

            // ───────────────── HEADER ─────────────────

            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(30, 80, 160);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(560, 110);

            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblSubtitle);

            // Title

            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(28, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 38);
            this.lblTitle.Text = "Set Weekly Schedule";

            // Subtitle

            this.lblSubtitle.AutoSize = false;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(210, 225, 255);
            this.lblSubtitle.Location = new System.Drawing.Point(30, 62);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(500, 24);
            this.lblSubtitle.Text = "Choose your available days and working hours";

            // ───────────────── BODY ─────────────────

            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Location = new System.Drawing.Point(0, 110);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(560, 410);

            this.panelBody.Controls.Add(this.lblDaysHeader);
            this.panelBody.Controls.Add(this.panelDays);
            this.panelBody.Controls.Add(this.panelTime);
            this.panelBody.Controls.Add(this.lblNote);
            this.panelBody.Controls.Add(this.panelFooter);

            // ───────────────── DAYS HEADER ─────────────────

            this.lblDaysHeader.AutoSize = true;
            this.lblDaysHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDaysHeader.ForeColor = System.Drawing.Color.FromArgb(30, 80, 160);
            this.lblDaysHeader.Location = new System.Drawing.Point(24, 18);
            this.lblDaysHeader.Name = "lblDaysHeader";
            this.lblDaysHeader.Text = "Available Days";

            // ───────────────── DAYS PANEL ─────────────────

            this.panelDays.BackColor = System.Drawing.Color.FromArgb(245, 248, 255);
            this.panelDays.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDays.Location = new System.Drawing.Point(20, 48);
            this.panelDays.Name = "panelDays";
            this.panelDays.Size = new System.Drawing.Size(520, 62);

            SetupDayCheckboxes();

            // ───────────────── TIME PANEL ─────────────────

            this.panelTime.BackColor = System.Drawing.Color.FromArgb(245, 248, 255);
            this.panelTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTime.Location = new System.Drawing.Point(20, 130);
            this.panelTime.Name = "panelTime";
            this.panelTime.Size = new System.Drawing.Size(520, 110);

            this.panelTime.Controls.Add(this.lblStartTime);
            this.panelTime.Controls.Add(this.dtpStartTime);
            this.panelTime.Controls.Add(this.lblEndTime);
            this.panelTime.Controls.Add(this.dtpEndTime);

            // Start Time Label

            this.lblStartTime.AutoSize = true;
            this.lblStartTime.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStartTime.ForeColor = System.Drawing.Color.FromArgb(30, 80, 160);
            this.lblStartTime.Location = new System.Drawing.Point(20, 14);
            this.lblStartTime.Name = "lblStartTime";
            this.lblStartTime.Text = "Start Time";

            // Start Time Picker

            this.dtpStartTime.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpStartTime.ShowUpDown = true;
            this.dtpStartTime.Location = new System.Drawing.Point(20, 45);
            this.dtpStartTime.Name = "dtpStartTime";
            this.dtpStartTime.Size = new System.Drawing.Size(200, 27);
            this.dtpStartTime.Value = new System.DateTime(2000, 1, 1, 9, 0, 0);

            // End Time Label

            this.lblEndTime.AutoSize = true;
            this.lblEndTime.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEndTime.ForeColor = System.Drawing.Color.FromArgb(30, 80, 160);
            this.lblEndTime.Location = new System.Drawing.Point(280, 14);
            this.lblEndTime.Name = "lblEndTime";
            this.lblEndTime.Text = "End Time";

            // End Time Picker

            this.dtpEndTime.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpEndTime.ShowUpDown = true;
            this.dtpEndTime.Location = new System.Drawing.Point(280, 45);
            this.dtpEndTime.Name = "dtpEndTime";
            this.dtpEndTime.Size = new System.Drawing.Size(200, 27);
            this.dtpEndTime.Value = new System.DateTime(2000, 1, 1, 17, 0, 0);

            // ───────────────── NOTE ─────────────────

            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblNote.ForeColor = System.Drawing.Color.Gray;
            this.lblNote.Location = new System.Drawing.Point(24, 252);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(510, 28);
            this.lblNote.Text = "✦ Schedule will be applied for the next 4 weeks on selected days.";

            // ───────────────── FOOTER ─────────────────

            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(245, 248, 255);
            this.panelFooter.Location = new System.Drawing.Point(0, 300);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(560, 80);

            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.btnCancel);

            // Save Button

            this.btnSave.BackColor = System.Drawing.Color.FromArgb(30, 120, 210);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(20, 18);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(180, 42);
            this.btnSave.Text = "Save Schedule";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);

            // Cancel Button

            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(210, 215, 225);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.btnCancel.Location = new System.Drawing.Point(214, 18);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 42);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);

            // ───────────────── ADD CONTROLS ─────────────────

            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelBody);

            this.panelHeader.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelTime.ResumeLayout(false);
            this.panelTime.PerformLayout();
            this.panelFooter.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        private void SetupDayCheckboxes()
        {
            string[] dayNames = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

            System.Windows.Forms.CheckBox[] dayChecks =
            {
                this.chkMonday,
                this.chkTuesday,
                this.chkWednesday,
                this.chkThursday,
                this.chkFriday,
                this.chkSaturday,
                this.chkSunday
            };

            for (int i = 0; i < dayNames.Length; i++)
            {
                dayChecks[i].Text = dayNames[i];
                dayChecks[i].Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                dayChecks[i].ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
                dayChecks[i].Location = new System.Drawing.Point(8 + (i * 72), 16);
                dayChecks[i].Size = new System.Drawing.Size(68, 26);
                dayChecks[i].AutoSize = false;
                dayChecks[i].TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

                this.panelDays.Controls.Add(dayChecks[i]);
            }
        }

        // Controls

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Panel panelBody;

        private System.Windows.Forms.Label lblDaysHeader;
        private System.Windows.Forms.Panel panelDays;

        private System.Windows.Forms.CheckBox chkMonday;
        private System.Windows.Forms.CheckBox chkTuesday;
        private System.Windows.Forms.CheckBox chkWednesday;
        private System.Windows.Forms.CheckBox chkThursday;
        private System.Windows.Forms.CheckBox chkFriday;
        private System.Windows.Forms.CheckBox chkSaturday;
        private System.Windows.Forms.CheckBox chkSunday;

        private System.Windows.Forms.Panel panelTime;
        private System.Windows.Forms.Label lblStartTime;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.Label lblEndTime;
        private System.Windows.Forms.DateTimePicker dtpEndTime;

        private System.Windows.Forms.Label lblNote;

        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}