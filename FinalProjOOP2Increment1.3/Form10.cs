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
    public partial class Form10 : Form
    {
        public Form10()
        {
            InitializeComponent();
        }

        private void Form10_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form7>(this);
        }

        private void btnAdmin_Click(object sender, EventArgs e)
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
                string query = "SELECT * FROM Users WHERE Username = ? AND [Role] = 'User'";
                var dt = DatabaseHelper.ExecuteQuery(query,
                    new OleDbParameter("@Username", username) { OleDbType = OleDbType.VarChar });

                if (dt.Rows.Count > 0)
                {
                    string storedHash = dt.Rows[0]["Password"].ToString();
                    if (PasswordHelper.VerifyPassword(password, storedHash))
                    {
                        var user = new RealEstateSystem.User(
                            Convert.ToInt32(dt.Rows[0]["UserID"]),
                            dt.Rows[0]["Username"].ToString(),
                            storedHash,
                            RealEstateSystem.User.RoleEnum.User);

                        GlobalData.CurrentUser = user;
                        SessionHelper.LogLogin(user.UserId, SessionHelper.GetLocalIPAddress());
                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormManager.NavigateTo<Form11>(this);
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

        private void btnRegister_Click(object sender, EventArgs e)
        {
            UserRegistration registrationForm = new UserRegistration();
            registrationForm.ShowDialog();
        }

        private void btnForgotPassword_Click(object sender, EventArgs e)
        {
            Form38 passwordRecovery = new Form38();
            passwordRecovery.ShowDialog();
        }
    }
}
