using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Eye_Clinic_Management_System
{
    public partial class QuantityPickerForm : Form
    {
        public int SelectedQuantity { get; private set; } = 1;
        private int _quantity = 1;
        private readonly int _maxStock;

        public QuantityPickerForm(string productName, int maxStock = 100)
        {
            InitializeComponent();
            _maxStock = maxStock;
            lblTitle.Text = $"Buy {productName}";
            trackBar.Maximum = maxStock;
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

        private void UpdateDisplay()
        {
            lblCount.Text = _quantity.ToString();
            trackBar.Value = Math.Min(_quantity, trackBar.Maximum);
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (_quantity > 1) { _quantity--; UpdateDisplay(); }
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (_quantity < _maxStock) { _quantity++; UpdateDisplay(); }
        }

        private void trackBar_Scroll(object sender, EventArgs e)
        {
            _quantity = trackBar.Value;
            UpdateDisplay();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            SelectedQuantity = _quantity;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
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