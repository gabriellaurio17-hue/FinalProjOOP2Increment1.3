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
    public partial class Form32 : Form
    {
        private Client? selectedClient;

        public Form32()
        {
            InitializeComponent();
            SetupDataGridView();
            LoadClients();
        }

        private void SetupDataGridView()
        {
            // Configure DataGridView columns
            dataGridViewClients.Columns.Clear();
            dataGridViewClients.Columns.Add("ClientId", "Client ID");
            dataGridViewClients.Columns.Add("PersonID", "PersonID");
            dataGridViewClients.Columns.Add("FullName", "Full Name");
            dataGridViewClients.Columns.Add("ClientType", "Type");
            dataGridViewClients.Columns.Add("BudgetRange", "Budget");
            dataGridViewClients.Columns.Add("PreferredLocation", "Location");

            // Hide PersonID column
            dataGridViewClients.Columns["PersonID"].Visible = false;

            // Auto-size columns
            dataGridViewClients.Columns["ClientId"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewClients.Columns["FullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewClients.Columns["ClientType"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewClients.Columns["BudgetRange"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewClients.Columns["PreferredLocation"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Set default filter
            cmbFilterType.SelectedIndex = 0;
        }

        private void LoadClients()
        {
            try
            {
                // DATABASE VERSION - Load clients from Clients table and join with Users
                string query = @"
                    SELECT DISTINCT c.ClientID, c.PersonID, u.Username, u.UserID, c.ClientType, c.BudgetRange, c.PreferredLocation
                    FROM Clients c INNER JOIN Users u ON c.PersonID = u.UserID";
                
                string filterType = cmbFilterType.SelectedItem?.ToString() ?? "All Clients";
                string searchText = txtSearch.Text.Trim();

                // Apply filter
                if (filterType != "All Clients")
                {
                    query += $" WHERE c.ClientType = '{filterType}'";
                }

                // Apply search
                if (!string.IsNullOrEmpty(searchText))
                {
                    if (filterType != "All Clients")
                    {
                        query += $" AND u.Username LIKE '%{searchText}%'";
                    }
                    else
                    {
                        query += $" WHERE u.Username LIKE '%{searchText}%'";
                    }
                }

                var dt = DatabaseHelper.ExecuteQuery(query);

                dataGridViewClients.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    string fullName = row["Username"]?.ToString() ?? "N/A";

                    dataGridViewClients.Rows.Add(
                        row["ClientID"],
                        row["PersonID"],
                        fullName,
                        row["ClientType"],
                        row["BudgetRange"],
                        row["PreferredLocation"]
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading clients: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewClients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    var row = dataGridViewClients.Rows[e.RowIndex];
                    if (row.Cells["ClientId"].Value != null)
                    {
                        int clientId = Convert.ToInt32(row.Cells["ClientId"].Value);
                        int personId = row.Cells["PersonID"] != null && row.Cells["PersonID"].Value != null ? Convert.ToInt32(row.Cells["PersonID"].Value) : 0;
                        string clientType = row.Cells["ClientType"]?.Value?.ToString() ?? "Buyer";

                        var clientTypeEnum = clientType == "Renter" ? Client.ClientTypeEnum.Renter : Client.ClientTypeEnum.Buyer;
                        selectedClient = new Client(clientId, "N/A", "N/A", "N/A", clientTypeEnum);
                        selectedClient.PersonId = personId;
                        btnEditClient.Enabled = true;
                        btnDeleteClient.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error selecting client: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditClient_Click(object sender, EventArgs e)
        {
            if (selectedClient != null)
            {
                FormManager.NavigateTo<ClientEditForm>(this, selectedClient.PersonId);
            }
            else
            {
                MessageBox.Show("Please select a client to edit.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDeleteClient_Click(object sender, EventArgs e)
        {
            if (selectedClient != null)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete this client?\n\nThis action cannot be undone.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // DATABASE VERSION - Delete from Clients table only
                        string deleteQuery = "DELETE FROM Clients WHERE PersonID = ?";
                        DatabaseHelper.ExecuteNonQuery(deleteQuery,
                            new OleDbParameter("@PersonID", selectedClient.PersonId) { OleDbType = OleDbType.Integer });

                        MessageBox.Show("Client deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Refresh the list
                        LoadClients();

                        // Disable buttons
                        btnEditClient.Enabled = false;
                        btnDeleteClient.Enabled = false;
                        selectedClient = null;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting client: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a client to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadClients();
            btnEditClient.Enabled = false;
            btnDeleteClient.Enabled = false;
            selectedClient = null;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadClients();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadClients();
        }

        private void cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadClients();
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

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {
            // Optional: Add custom painting logic if needed
        }

        private void label1_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form7>(this);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form15>(this);
        }
    }
}
