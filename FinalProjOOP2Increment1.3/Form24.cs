using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RealEstateSystem;

namespace FinalProjOOP2Increment1._3
{
    public partial class Form24 : Form
    {
        public Form24()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        private void lblHome_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form7>(this);
        }

        private void lblDashboard_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form29>(this);
        }

        private void lblPropertyManagement_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form25>(this);
        }

        private void lblAgentManagement_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form26>(this);
        }

        private void lblReports_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form27>(this);
        }

        private void lblUserManagement_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form28>(this);
        }

        private void lblExit_Click(object sender, EventArgs e)
        {
            GlobalData.Logout();
            FormManager.NavigateTo<Form7>(this);
        }

        private void label1_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form32>(this);
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // DATABASE VERSION
                string query = "SELECT * FROM Users WHERE Username = ? AND [Role] = 'Admin'";
                var dt = DatabaseHelper.ExecuteQuery(query,
                    new OleDbParameter("@Username", username) { OleDbType = OleDbType.VarChar });

                if (dt.Rows.Count > 0)
                {
                    string storedHash = dt.Rows[0]["Password"]?.ToString() ?? "";
                    if (PasswordHelper.VerifyPassword(password, storedHash))
                    {
                        var user = new RealEstateSystem.User(
                            Convert.ToInt32(dt.Rows[0]["UserID"]),
                            dt.Rows[0]["Username"]?.ToString() ?? "admin",
                            storedHash,
                            RealEstateSystem.User.RoleEnum.Admin);

                        GlobalData.CurrentUser = user;
                        SessionHelper.LogLogin(user.UserId, SessionHelper.GetLocalIPAddress());
                        MessageBox.Show($"Welcome back, Administrator!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormManager.NavigateTo<Form29>(this);
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during login: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void lblBack_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form7>(this);
        }

        private void btnForgotPassword_Click(object sender, EventArgs e)
        {
            Form38 passwordRecovery = new Form38();
            passwordRecovery.ShowDialog();
        }
    }
}
