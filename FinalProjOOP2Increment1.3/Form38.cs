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
    public partial class Form38 : Form
    {
        public Form38()
        {
            InitializeComponent();
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                ResetPassword();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter your username!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmergencyPassword.Text))
            {
                MessageBox.Show("Please enter your emergency password!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                MessageBox.Show("Please enter a new password!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtNewPassword.Text.Length < 6)
            {
                MessageBox.Show("New password must be at least 6 characters!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ResetPassword()
        {
            try
            {
                // Check if username exists and verify emergency password
                string query = "SELECT * FROM Users WHERE Username = ? AND EmergencyPassword = ?";
                var dt = DatabaseHelper.ExecuteQuery(query,
                    new OleDbParameter("@Username", txtUsername.Text) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@EmergencyPassword", txtEmergencyPassword.Text) { OleDbType = OleDbType.VarChar });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Invalid username or emergency password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Update the password
                string hashedPassword = PasswordHelper.HashPassword(txtNewPassword.Text);
                string updateQuery = "UPDATE Users SET [Password] = ? WHERE Username = ?";
                DatabaseHelper.ExecuteNonQuery(updateQuery,
                    new OleDbParameter("@Password", hashedPassword) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Username", txtUsername.Text) { OleDbType = OleDbType.VarChar });

                MessageBox.Show("Password reset successful! You can now login with your new password.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Password reset failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form38_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }
    }
}
