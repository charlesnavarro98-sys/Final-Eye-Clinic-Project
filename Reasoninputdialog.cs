using System.Windows.Forms;

namespace Eye_Clinic_Management_System
{
    public partial class ReasonInputDialog : Form
    {
        /// <summary>
        /// The reason text entered by the user. Read this after ShowDialog() returns OK.
        /// </summary>
        public string ReasonText => txtReason.Text.Trim();

        public ReasonInputDialog()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, System.EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                MessageBox.Show("Please enter a reason before confirming.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}