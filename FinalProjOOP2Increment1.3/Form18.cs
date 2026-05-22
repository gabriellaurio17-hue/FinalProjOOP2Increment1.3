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
    public partial class Form18 : Form
    {
        public Form18()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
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

                // DATABASE VERSION - Join Users, Persons, and Agents tables (Access syntax)
                string query = @"
                    SELECT a.AgentID, p.FullName, p.ContactNo, p.Email, u.[Password], u.UserID
                    FROM ((Agents a
                    INNER JOIN Persons p ON a.PersonID = p.PersonID)
                    INNER JOIN Users u ON p.UserID = u.UserID)
                    WHERE u.Username = ?";

                var dt = DatabaseHelper.ExecuteQuery(query,
                    new OleDbParameter("@Username", username) { OleDbType = OleDbType.VarChar });

                if (dt.Rows.Count > 0)
                {
                    string storedHash = dt.Rows[0]["Password"]?.ToString() ?? "";
                    if (PasswordHelper.VerifyPassword(password, storedHash))
                    {
                        int userId = Convert.ToInt32(dt.Rows[0]["UserID"]);
                        var agent = new Agent(
                            Convert.ToInt32(dt.Rows[0]["AgentID"]),
                            dt.Rows[0]["FullName"]?.ToString() ?? "Unknown",
                            dt.Rows[0]["ContactNo"]?.ToString() ?? "",
                            dt.Rows[0]["Email"]?.ToString() ?? "");

                        GlobalData.CurrentAgent = agent;
                        GlobalData.CurrentUser = new RealEstateSystem.User(userId, username, storedHash, RealEstateSystem.User.RoleEnum.Agent);
                        SessionHelper.LogLogin(userId, SessionHelper.GetLocalIPAddress());
                        MessageBox.Show($"Welcome back, {agent.FullName}!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormManager.NavigateTo<Form19>(this);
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

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
