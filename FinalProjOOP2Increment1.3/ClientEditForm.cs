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
    public partial class ClientEditForm : Form
    {
        private int editingPersonId;

        public ClientEditForm()
        {
            InitializeComponent();
            SetupForm();
        }

        public ClientEditForm(int personId) : this()
        {
            editingPersonId = personId;
            LoadClientData();
        }

        private void SetupForm()
        {
            // Client type items are already added in Designer, no need to add them here
        }

        private void LoadClientData()
        {
            try
            {
                // DATABASE VERSION - Load client from Clients and Users tables
                string query = @"
                    SELECT c.ClientID, c.PersonID, c.ClientType, c.BudgetRange, u.Username
                    FROM Clients c INNER JOIN Users u ON c.PersonID = u.UserID
                    WHERE c.PersonID = ?";
                var dt = DatabaseHelper.ExecuteQuery(query,
                    new OleDbParameter("@PersonID", editingPersonId) { OleDbType = OleDbType.Integer });

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    txtClientId.Text = row["ClientID"].ToString();
                    txtFullName.Text = row["Username"]?.ToString() ?? "";
                    cmbClientType.SelectedItem = row["ClientType"]?.ToString() ?? "Buyer";
                    txtBudgetRange.Text = row["BudgetRange"]?.ToString() ?? "";
                }
                else
                {
                    MessageBox.Show("Client data not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading client data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                UpdateClient();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form32>(this);
        }

        private bool ValidateInput()
        {
            // Validate full name
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please enter the client's full name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            // Validate budget range
            if (string.IsNullOrWhiteSpace(txtBudgetRange.Text))
            {
                MessageBox.Show("Please enter a budget range.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBudgetRange.Focus();
                return false;
            }

            // Validate client type
            if (cmbClientType.SelectedItem == null)
            {
                MessageBox.Show("Please select a client type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbClientType.Focus();
                return false;
            }

            return true;
        }

        private void UpdateClient()
        {
            try
            {
                // DATABASE VERSION - Update client in Clients and Users tables
                // editingPersonId is actually the PersonID from Form32
                int personId = editingPersonId;

                // Get the ClientID from the PersonID
                string getClientIdQuery = "SELECT ClientID FROM Clients WHERE PersonID = ?";
                var clientIdResult = DatabaseHelper.ExecuteScalar(getClientIdQuery,
                    new OleDbParameter("@PersonID", personId) { OleDbType = OleDbType.Integer });
                int clientId = clientIdResult != null && clientIdResult != DBNull.Value ? Convert.ToInt32(clientIdResult) : 0;

                if (personId > 0 && clientId > 0)
                {
                    // Update Users table with Username
                    string updateUserQuery = "UPDATE Users SET Username = ? WHERE UserID = ?";
                    DatabaseHelper.ExecuteNonQuery(updateUserQuery,
                        new OleDbParameter("@Username", txtFullName.Text.Trim()) { OleDbType = OleDbType.VarChar },
                        new OleDbParameter("@UserID", personId) { OleDbType = OleDbType.Integer });

                    // Update Clients table with ClientType and BudgetRange
                    string updateClientQuery = "UPDATE Clients SET ClientType = ?, BudgetRange = ? WHERE ClientID = ?";
                    DatabaseHelper.ExecuteNonQuery(updateClientQuery,
                        new OleDbParameter("@ClientType", cmbClientType.SelectedItem?.ToString() ?? "Buyer") { OleDbType = OleDbType.VarChar },
                        new OleDbParameter("@BudgetRange", txtBudgetRange.Text.Trim()) { OleDbType = OleDbType.VarChar },
                        new OleDbParameter("@ClientID", clientId) { OleDbType = OleDbType.Integer });
                }

                MessageBox.Show("Client updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Navigate back to client management
                FormManager.NavigateTo<Form32>(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating client: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void lblClientManagement_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form32>(this);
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

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {
            // Optional: Add custom painting logic if needed
        }

        private void lblClientType_Click(object sender, EventArgs e)
        {

        }
    }
}
