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
    public partial class Form28 : Form
    {
        public Form28()
        {
            InitializeComponent();
        }

        private void Form28_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                string query = "SELECT UserID, Username, [Role] FROM Users";
                var dt = DatabaseHelper.ExecuteQuery(query);

                dataGridViewUsers.DataSource = dt;
                dataGridViewUsers.Columns["UserID"].HeaderText = "User ID";
                dataGridViewUsers.Columns["Username"].HeaderText = "Username";
                dataGridViewUsers.Columns["Role"].HeaderText = "Role";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string role = cmbRole.SelectedItem?.ToString() ?? "User";

                if (string.IsNullOrWhiteSpace(username))
                {
                    MessageBox.Show("Please enter username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if username already exists in database
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = ?";
                var count = DatabaseHelper.ExecuteScalar(checkQuery, new OleDbParameter("@Username", username) { OleDbType = OleDbType.VarChar });

                if (Convert.ToInt32(count) > 0)
                {
                    MessageBox.Show("Username already exists.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Insert into Users table
                string emergencyPassword = GenerateEmergencyPassword(role);
                string hashedPassword = PasswordHelper.HashPassword("Default123");
                string query = "INSERT INTO Users (Username, [Password], [Role], EmergencyPassword, CreatedDate) VALUES (?, ?, ?, ?, ?)";
                DatabaseHelper.ExecuteNonQuery(query,
                    new OleDbParameter("@Username", username) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Password", hashedPassword) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Role", role) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@EmergencyPassword", emergencyPassword) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@CreatedDate", DateTime.Now) { OleDbType = OleDbType.Date });

                MessageBox.Show($"User added successfully!\n\nIMPORTANT: Share this emergency password:\n{emergencyPassword}\n\nUse this password if they forget their login password.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a user to edit.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int userId = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["UserID"].Value);
                string username = dataGridViewUsers.SelectedRows[0].Cells["Username"].Value?.ToString() ?? "";
                string role = dataGridViewUsers.SelectedRows[0].Cells["Role"].Value?.ToString() ?? "User";

                txtUsername.Text = username;
                cmbRole.SelectedItem = role;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a user to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int userId = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["UserID"].Value);
                string username = txtUsername.Text.Trim();
                string role = cmbRole.SelectedItem?.ToString() ?? "User";

                if (string.IsNullOrWhiteSpace(username))
                {
                    MessageBox.Show("Please enter username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Update in Users table
                string query = "UPDATE Users SET Username = ?, [Role] = ? WHERE UserID = ?";
                DatabaseHelper.ExecuteNonQuery(query,
                    new OleDbParameter("@Username", username) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Role", role) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@UserID", userId) { OleDbType = OleDbType.Integer });

                MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a user to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int userId = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["UserID"].Value);

                if (MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // First, get the PersonID if this is an agent
                    string getPersonIdQuery = "SELECT PersonID FROM Persons WHERE UserID = ?";
                    var personIdResult = DatabaseHelper.ExecuteScalar(getPersonIdQuery, new OleDbParameter("@UserID", userId) { OleDbType = OleDbType.Integer });

                    // Delete from Agents table if PersonID exists
                    if (personIdResult != null && Convert.ToInt32(personIdResult) > 0)
                    {
                        int personId = Convert.ToInt32(personIdResult);
                        string deleteAgentQuery = "DELETE FROM Agents WHERE PersonID = ?";
                        DatabaseHelper.ExecuteNonQuery(deleteAgentQuery, new OleDbParameter("@PersonID", personId) { OleDbType = OleDbType.Integer });
                    }

                    // Delete from Persons table
                    string deletePersonQuery = "DELETE FROM Persons WHERE UserID = ?";
                    DatabaseHelper.ExecuteNonQuery(deletePersonQuery, new OleDbParameter("@UserID", userId) { OleDbType = OleDbType.Integer });

                    // Delete from Users table
                    string deleteUserQuery = "DELETE FROM Users WHERE UserID = ?";
                    DatabaseHelper.ExecuteNonQuery(deleteUserQuery, new OleDbParameter("@UserID", userId) { OleDbType = OleDbType.Integer });

                    MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtUsername.Clear();
            cmbRole.SelectedIndex = -1;
            txtUsername.Focus();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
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
            // Already on this page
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

        private void label2_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form15>(this);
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
    }
}
