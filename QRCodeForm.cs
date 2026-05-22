using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QRCoder;

namespace Eye_Clinic_Management_System
{
    public partial class QRCodeForm : Form
    {
        public QRCodeForm(string productName, int quantity, decimal totalAmount, string referenceNo)
        {
            InitializeComponent();

            this.Region = new Region(RoundedRect(
                new Rectangle(0, 0, this.Width, this.Height), 12));

            lblAmount.Text = $"Amount: ₱{totalAmount:N2}";
            lblRef.Text = $"Reference #: {referenceNo}";

            string qrData =
                $"EYE CLINIC PAYMENT\n" +
                $"Product: {productName}\n" +
                $"Qty: {quantity}\n" +
                $"Total: PHP {totalAmount:N2}\n" +
                $"Ref#: {referenceNo}";

            GenerateQR(qrData);
        }

        private void GenerateQR(string data)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrBitmap = qrCode.GetGraphic(6);
            picQR.Image = qrBitmap;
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

        private void btnDone_Click(object sender, EventArgs e)
        {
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

        private void titleBar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}