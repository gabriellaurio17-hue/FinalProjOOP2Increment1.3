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
    public partial class Form34 : Form
    {
        public Form34()
        {
            InitializeComponent();
            Load += Form34_Load;
        }

        private void Form34_Load(object? sender, EventArgs e)
        {
            LoadUserProfile();
        }

        private void LoadUserProfile()
        {
            try
            {
                // Check if user is logged in
                if (GlobalData.CurrentUser == null)
                {
                    MessageBox.Show("Please log in to view your profile.", "Authentication Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                    return;
                }

                // Load user data
                var user = GlobalData.CurrentUser;

                // For demonstration, we'll use mock data since User class doesn't have all fields
                txtFullName.Text = user.Username; // In real implementation, this would be user.FullName
                txtEmail.Text = $"{user.Username}@proptrack.com"; // Mock email
                txtPhone.Text = "0912-345-6789"; // Mock phone number

                // Load user preferences (mock data for demonstration)
                chkEmailNotifications.Checked = true;
                chkSmsNotifications.Checked = false;
                chkNewsletter.Checked = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading profile: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblHome_Click(object? sender, EventArgs e)
        {
            FormManager.NavigateTo<Form11>(this);
        }

        private void lblDashboard_Click(object? sender, EventArgs e)
        {
            FormManager.NavigateTo<Form16>(this);
        }

        private void lblStatistics_Click(object? sender, EventArgs e)
        {
            FormManager.NavigateTo<Form33>(this);
        }

        private void lblMessages_Click(object? sender, EventArgs e)
        {
            FormManager.NavigateTo<Form35>(this);
        }

        private void lblExit_Click(object sender, EventArgs e)
        {
            GlobalData.Logout();
            FormManager.NavigateTo<Form7>(this);
        }

        private void btnSaveChanges_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Please enter your full name.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Please enter your email address.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate email format
                if (!IsValidEmail(txtEmail.Text))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if password fields are filled
                if (!string.IsNullOrWhiteSpace(txtCurrentPassword.Text) ||
                    !string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
                    !string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
                {
                    // Validate password change
                    if (txtCurrentPassword.Text != GlobalData.CurrentUser?.Password)
                    {
                        MessageBox.Show("Current password is incorrect.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
                    {
                        MessageBox.Show("Please enter a new password.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (txtNewPassword.Text != txtConfirmPassword.Text)
                    {
                        MessageBox.Show("New password and confirmation do not match.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (txtNewPassword.Text.Length < 6)
                    {
                        MessageBox.Show("Password must be at least 6 characters long.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Update password in database
                    string hashedPassword = PasswordHelper.HashPassword(txtNewPassword.Text);
                    string updatePasswordQuery = "UPDATE Users SET [Password] = ? WHERE UserID = ?";
                    DatabaseHelper.ExecuteNonQuery(updatePasswordQuery,
                        new OleDbParameter("@Password", hashedPassword) { OleDbType = OleDbType.VarChar },
                        new OleDbParameter("@UserID", GlobalData.CurrentUser?.UserId) { OleDbType = OleDbType.Integer });

                    // Update in-memory user object
                    GlobalData.CurrentUser.Password = hashedPassword;
                }

                // Update user preferences (in real implementation, this would save to database)
                var preferences = new
                {
                    EmailNotifications = chkEmailNotifications.Checked,
                    SmsNotifications = chkSmsNotifications.Checked,
                    Newsletter = chkNewsletter.Checked
                };

                MessageBox.Show("Profile updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear password fields after successful update
                txtCurrentPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating profile: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            // Reload original data
            LoadUserProfile();

            // Clear password fields
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();
        }

        private void btnDeactivateAccount_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to deactivate your account?\n\n" +
                "This action cannot be undone and you will lose access to all your data.",
                "Deactivate Account",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // In a real implementation, this would deactivate the account in the database
                    MessageBox.Show("Account deactivated successfully. You will be logged out now.",
                        "Account Deactivated", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Log out user and navigate to login
                    GlobalData.CurrentUser = null;
                    GlobalData.CurrentAgent = null;

                    FormManager.NavigateTo<Form7>(this);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deactivating account: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void lblProperties_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form17>(this);
        }
    }
}
