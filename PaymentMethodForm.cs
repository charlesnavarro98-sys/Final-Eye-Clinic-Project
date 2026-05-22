using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Eye_Clinic_Management_System
{
    public enum PaymentMethod { Online, Counter, None }

    public partial class PaymentMethodForm : Form
    {
        public PaymentMethod ChosenMethod { get; private set; } = PaymentMethod.None;

        public PaymentMethodForm()
        {
            InitializeComponent();
            this.Region = new Region(RoundedRect(
                new Rectangle(0, 0, this.Width, this.Height), 12));
        }

        private GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void btnOnline_Click(object sender, EventArgs e)
        {
            ChosenMethod = PaymentMethod.Online;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCounter_Click(object sender, EventArgs e)
        {
            ChosenMethod = PaymentMethod.Counter;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void titleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                titleBar.Capture = false;
                Message m = Message.Create(this.Handle, 0xA1, (IntPtr)2, IntPtr.Zero);
                this.WndProc(ref m);
            }
        }
    }
}