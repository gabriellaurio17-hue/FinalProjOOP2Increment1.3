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
    public partial class Form26 : Form
    {
        public Form26()
        {
            InitializeComponent();
        }

        private void Form26_Load(object sender, EventArgs e)
        {
            LoadAgents();
        }

        private void LoadAgents()
        {
            try
            {
                string query = @"
                    SELECT a.AgentID, p.FullName, p.ContactNo, p.Email
                    FROM ((Agents a
                    INNER JOIN Persons p ON a.PersonID = p.PersonID)
                    INNER JOIN Users u ON p.UserID = u.UserID)
                    WHERE u.[Role] = 'Agent'";

                var dt = DatabaseHelper.ExecuteQuery(query);

                dataGridViewAgents.DataSource = dt;
                dataGridViewAgents.Columns["AgentID"].HeaderText = "Agent ID";
                dataGridViewAgents.Columns["FullName"].HeaderText = "Full Name";
                dataGridViewAgents.Columns["Email"].HeaderText = "Email";
                dataGridViewAgents.Columns["ContactNo"].HeaderText = "Phone Number";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading agents: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddAgent_Click(object sender, EventArgs e)
        {
            try
            {
                string fullName = txtAgentName.Text.Trim();
                string email = txtAgentEmail.Text.Trim();
                string phone = txtAgentPhone.Text.Trim();

                if (string.IsNullOrWhiteSpace(fullName) ||
                    string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(phone))
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!email.Contains("@") || !email.Contains("."))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if username (email) already exists
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = ?";
                var count = DatabaseHelper.ExecuteScalar(checkQuery, new OleDbParameter("@Username", email) { OleDbType = OleDbType.VarChar });

                if (Convert.ToInt32(count) > 0)
                {
                    MessageBox.Show("This email is already registered.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Step 1: Insert into Users table
                string emergencyPassword = GenerateEmergencyPassword();
                string hashedPassword = PasswordHelper.HashPassword("agent123");
                string insertUserQuery = "INSERT INTO Users (Username, [Password], [Role], EmergencyPassword, CreatedDate) VALUES (?, ?, ?, ?, ?)";
                DatabaseHelper.ExecuteNonQuery(insertUserQuery,
                    new OleDbParameter("@Username", email) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Password", PasswordHelper.HashPassword("agent123")) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Role", "Agent") { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@EmergencyPassword", emergencyPassword) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@CreatedDate", DateTime.Now) { OleDbType = OleDbType.Date });

                // Step 2: Get the UserID using MAX (Access doesn't support @@IDENTITY across connections)
                string getUserIdQuery = "SELECT MAX(UserID) FROM Users";
                var userIdResult = DatabaseHelper.ExecuteScalar(getUserIdQuery);
                int userId = userIdResult != null && userIdResult != DBNull.Value ? Convert.ToInt32(userIdResult) : 1;

                // Step 3: Insert into Persons table
                string insertPersonQuery = "INSERT INTO Persons (UserID, FullName, ContactNo, Email, PersonType, CreatedDate) VALUES (?, ?, ?, ?, ?, ?)";
                DatabaseHelper.ExecuteNonQuery(insertPersonQuery,
                    new OleDbParameter("@UserID", userId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@FullName", fullName) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@ContactNo", phone) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Email", email) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@PersonType", "Agent") { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@CreatedDate", DateTime.Now) { OleDbType = OleDbType.Date });

                // Step 4: Get the PersonID using MAX
                string getPersonIdQuery = "SELECT MAX(PersonID) FROM Persons";
                var personIdResult = DatabaseHelper.ExecuteScalar(getPersonIdQuery);
                int personId = personIdResult != null && personIdResult != DBNull.Value ? Convert.ToInt32(personIdResult) : 1;

                // Step 5: Insert into Agents table
                string insertAgentQuery = "INSERT INTO Agents (PersonID, LicenseNumber, HireDate, CommissionRate) VALUES (?, ?, ?, ?)";
                DatabaseHelper.ExecuteNonQuery(insertAgentQuery,
                    new OleDbParameter("@PersonID", personId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@LicenseNumber", "LIC-" + DateTime.Now.ToString("yyyyMMdd")) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@HireDate", DateTime.Now) { OleDbType = OleDbType.Date },
                    new OleDbParameter("@CommissionRate", 5.0) { OleDbType = OleDbType.Double });

                MessageBox.Show($"Agent added successfully!\n\nIMPORTANT: Share this emergency password with the agent:\n{emergencyPassword}\n\nUse this password if they forget their login password.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadAgents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding agent: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnEditAgent_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewAgents.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select an agent to edit.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int agentId = Convert.ToInt32(dataGridViewAgents.SelectedRows[0].Cells["AgentID"].Value);
                string fullName = dataGridViewAgents.SelectedRows[0].Cells["FullName"].Value?.ToString() ?? "";
                string email = dataGridViewAgents.SelectedRows[0].Cells["Email"].Value?.ToString() ?? "";
                string phone = dataGridViewAgents.SelectedRows[0].Cells["ContactNo"].Value?.ToString() ?? "";

                txtAgentName.Text = fullName;
                txtAgentEmail.Text = email;
                txtAgentPhone.Text = phone;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading agent: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateAgent_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewAgents.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select an agent to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string fullName = txtAgentName.Text.Trim();
                string email = txtAgentEmail.Text.Trim();
                string phone = txtAgentPhone.Text.Trim();

                if (string.IsNullOrWhiteSpace(fullName) ||
                    string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(phone))
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!email.Contains("@") || !email.Contains("."))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int agentId = Convert.ToInt32(dataGridViewAgents.SelectedRows[0].Cells["AgentID"].Value);

                // Get PersonID from Agents table
                string getPersonIdQuery = "SELECT PersonID FROM Agents WHERE AgentID = ?";
                var personIdResult = DatabaseHelper.ExecuteScalar(getPersonIdQuery, new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer });
                int personId = Convert.ToInt32(personIdResult);

                // Update Persons table
                string updatePersonQuery = "UPDATE Persons SET FullName = ?, ContactNo = ?, Email = ? WHERE PersonID = ?";
                DatabaseHelper.ExecuteNonQuery(updatePersonQuery,
                    new OleDbParameter("@FullName", fullName) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@ContactNo", phone) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Email", email) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@PersonID", personId) { OleDbType = OleDbType.Integer });

                // Update Users table (username is the email)
                string updateUserQuery = "UPDATE Users SET Username = ? WHERE UserID = (SELECT UserID FROM Persons WHERE PersonID = ?)";
                DatabaseHelper.ExecuteNonQuery(updateUserQuery,
                    new OleDbParameter("@Username", email) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@PersonID", personId) { OleDbType = OleDbType.Integer });

                MessageBox.Show("Agent updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadAgents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating agent: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteAgent_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewAgents.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select an agent to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int agentId = Convert.ToInt32(dataGridViewAgents.SelectedRows[0].Cells["AgentID"].Value);

                if (MessageBox.Show("Are you sure you want to delete this agent?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Get PersonID from Agents table
                    string getPersonIdQuery = "SELECT PersonID FROM Agents WHERE AgentID = ?";
                    var personIdResult = DatabaseHelper.ExecuteScalar(getPersonIdQuery, new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer });
                    int personId = Convert.ToInt32(personIdResult);

                    // Get UserID from Persons table
                    string getUserIdQuery = "SELECT UserID FROM Persons WHERE PersonID = ?";
                    var userIdResult = DatabaseHelper.ExecuteScalar(getUserIdQuery, new OleDbParameter("@PersonID", personId) { OleDbType = OleDbType.Integer });
                    int userId = Convert.ToInt32(userIdResult);

                    // Delete from Agents table
                    string deleteAgentQuery = "DELETE FROM Agents WHERE AgentID = ?";
                    DatabaseHelper.ExecuteNonQuery(deleteAgentQuery, new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer });

                    // Delete from Persons table
                    string deletePersonQuery = "DELETE FROM Persons WHERE PersonID = ?";
                    DatabaseHelper.ExecuteNonQuery(deletePersonQuery, new OleDbParameter("@PersonID", personId) { OleDbType = OleDbType.Integer });

                    // Delete from Users table
                    string deleteUserQuery = "DELETE FROM Users WHERE UserID = ?";
                    DatabaseHelper.ExecuteNonQuery(deleteUserQuery, new OleDbParameter("@UserID", userId) { OleDbType = OleDbType.Integer });

                    MessageBox.Show("Agent deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadAgents();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting agent: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtAgentName.Clear();
            txtAgentEmail.Clear();
            txtAgentPhone.Clear();
            txtAgentName.Focus();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAgents();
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
            // Already on this page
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

        private void panelNavigation_Paint(object sender, PaintEventArgs e)
        {
        }

        private string GenerateEmergencyPassword()
        {
            // Generate a random emergency password for agents
            Random random = new Random();
            string prefix = "AGT";

            // Generate 4 random digits
            string digits = random.Next(1000, 9999).ToString();

            // Generate 2 random letters
            string letters = new string(Enumerable.Repeat("ABCDEFGHIJKLMNOPQRSTUVWXYZ", 2)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            return $"{prefix}{digits}{letters}";
        }
    }
}
