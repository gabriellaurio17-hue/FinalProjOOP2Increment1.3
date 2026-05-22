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
    public partial class UserRegistration : Form
    {
        public UserRegistration()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                RegisterUser();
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
                MessageBox.Show("Please enter a username!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please select a role!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate admin password if Admin role is selected
            if (cmbRole.SelectedItem?.ToString() == "Admin")
            {
                if (string.IsNullOrWhiteSpace(txtAdminPassword.Text))
                {
                    MessageBox.Show("Please enter the admin registration code!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (!ValidateAdminCode(txtAdminPassword.Text))
                {
                    MessageBox.Show("Invalid admin registration code!", "Security Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            return true;
        }

        private bool ValidateAdminCode(string adminCode)
        {
            // Set your secure admin registration code here
            const string ADMIN_REGISTRATION_CODE = "Admin2026!@#";
            
            return adminCode == ADMIN_REGISTRATION_CODE;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Show/hide admin password field based on role selection
            if (cmbRole.SelectedItem?.ToString() == "Admin")
            {
                lblAdminPassword.Visible = true;
                txtAdminPassword.Visible = true;
                // Adjust button positions
                btnRegister.Location = new Point(50, 320);
                btnCancel.Location = new Point(220, 320);
            }
            else
            {
                lblAdminPassword.Visible = false;
                txtAdminPassword.Visible = false;
                txtAdminPassword.Clear();
                // Adjust button positions back
                btnRegister.Location = new Point(50, 280);
                btnCancel.Location = new Point(220, 280);
            }
        }

        private void RegisterUser()
        {
            try
            {
                // DATABASE VERSION - Check if username already exists in database
                string checkQuery = "SELECT * FROM Users WHERE Username = ?";
                var dt = DatabaseHelper.ExecuteQuery(checkQuery,
                    new OleDbParameter("@Username", txtUsername.Text) { OleDbType = OleDbType.VarChar });

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Username already exists!", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Get role from ComboBox
                var selectedRoleText = cmbRole.SelectedItem?.ToString() ?? "User";
                string role = selectedRoleText switch
                {
                    "Admin" => "Admin",
                    "Agent" => "Agent",
                    "User" => "User",
                    _ => "User"
                };

                // Generate emergency password
                string emergencyPassword = GenerateEmergencyPassword(role);

                // Hash the password before storing
                string hashedPassword = PasswordHelper.HashPassword(txtPassword.Text);

                // Insert into database with emergency password
                string insertQuery = "INSERT INTO Users (Username, [Password], Role, EmergencyPassword) VALUES (?, ?, ?, ?)";
                DatabaseHelper.ExecuteNonQuery(insertQuery,
                    new OleDbParameter("@Username", txtUsername.Text) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Password", hashedPassword) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Role", role) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@EmergencyPassword", emergencyPassword) { OleDbType = OleDbType.VarChar });

                MessageBox.Show($"Registration successful!\n\nIMPORTANT: Save your emergency password:\n{emergencyPassword}\n\nUse this password if you forget your login password.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateEmergencyPassword(string role)
        {
            // Generate a random emergency password based on role
            Random random = new Random();
            string prefix = role switch
            {
                "Admin" => "ADM",
                "Agent" => "AGT",
                "User" => "USR",
                _ => "USR"
            };

            // Generate 4 random digits
            string digits = random.Next(1000, 9999).ToString();

            // Generate 2 random letters
            string letters = new string(Enumerable.Repeat("ABCDEFGHIJKLMNOPQRSTUVWXYZ", 2)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            return $"{prefix}{digits}{letters}";
        }

        private void UserRegistration_Load(object sender, EventArgs e)
        {
            // Populate role ComboBox - User, Agent, and Admin (with password)
            cmbRole.Items.Add("User");
            cmbRole.Items.Add("Agent");
            cmbRole.Items.Add("Admin");
            cmbRole.SelectedIndex = 0;
        }
    }
}
