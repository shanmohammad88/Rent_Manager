using System;
using System.Windows.Forms;

namespace RentalManager.UI
{
    public partial class DashboardForm : Form
    {
        private string _username;
        private string _role;

        public DashboardForm(string username, string role)
        {
            InitializeComponent();
            _username = username;
            _role = role;

            // Attach Load event
            this.Load += DashboardForm_Load;
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            // Make sure lblWelcome exists
            if (lblWelcome != null)
                lblWelcome.Text = $"Welcome, {_username} ({_role})";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OpenForm(Form f)
        {
            f.ShowDialog();
        }

        private void btnContracts_Click(object sender, EventArgs e) => OpenForm(new ContractForm());
        private void btnBuildings_Click(object sender, EventArgs e) => OpenForm(new BuildingsForm());
        private void btnUnits_Click(object sender, EventArgs e) => OpenForm(new UnitsForm());
        private void btnTenants_Click(object sender, EventArgs e) => OpenForm(new TenantForm());
        private void btnPayments_Click(object sender, EventArgs e) => OpenForm(new PaymentForm());
        private void btnReports_Click(object sender, EventArgs e) => OpenForm(new ReportsForm());
    }
}
