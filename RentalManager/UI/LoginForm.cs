using System;
using System.Windows.Forms;
using RentalManager.Services;
using RentalManager.Data;

namespace RentalManager.UI
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _auth;

        public LoginForm()
        {
            InitializeComponent();
            _auth = new AuthService(DbHelper.GetConnectionString());
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please fill all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isValid = _auth.ValidateLogin(username, password, role);

            if (isValid)
            {
                MessageBox.Show($"Welcome {role}!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // ✅ FIX: Prevent Application from exiting when LoginForm is hidden
                var dashboard = new DashboardForm(username, role);
                dashboard.FormClosed += (s, args) => this.Close(); // ✅ App closes only when Dashboard closes

                this.Hide();
                dashboard.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
