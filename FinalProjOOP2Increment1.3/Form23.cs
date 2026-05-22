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
    public partial class Form23 : Form
    {
        private Dictionary<int, decimal> propertyPrices = new Dictionary<int, decimal>();

        public Form23()
        {
            InitializeComponent();
            Load += Form23_Load;
        }

        private void Form23_Load(object? sender, EventArgs e)
        {
            LoadProperties();
            LoadTransactionHistory();
            SetupNavigation();

            // Set default date to today
            dtpTransactionDate.Value = DateTime.Today;
        }

        private void SetupNavigation()
        {
            // Setup navigation click events
            lblHome.Click += (s, e) => FormManager.NavigateTo<Form7>(this);
            lblDashboard.Click += (s, e) => FormManager.NavigateTo<Form19>(this);
            lblProperties.Click += (s, e) => FormManager.NavigateTo<Form20>(this);
            lblInquiries.Click += (s, e) => FormManager.NavigateTo<Form22>(this);
            lblTransactions.Click += (s, e) => { /* Already on Transactions page */ };
            lblExit.Click += (s, e) => { GlobalData.Logout(); FormManager.NavigateTo<Form7>(this); };
        }

        private void LoadProperties()
        {
            try
            {
                if (GlobalData.CurrentAgent == null)
                {
                    MessageBox.Show("No agent logged in. Please login first.", "Authentication Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    FormManager.NavigateTo<Form18>(this);
                    return;
                }

                cmbProperty.Items.Clear();
                propertyPrices.Clear();

                string query = "SELECT PropertyID, Title, Location, Price FROM Properties WHERE AgentID = ?";
                var dt = DatabaseHelper.ExecuteQuery(query, new OleDbParameter("@AgentID", GlobalData.CurrentAgent.PersonId) { OleDbType = OleDbType.Integer });

                foreach (DataRow row in dt.Rows)
                {
                    int propertyId = Convert.ToInt32(row["PropertyID"]);
                    string displayText = $"{propertyId}: {row["Title"]} - {row["Location"]}";
                    cmbProperty.Items.Add(displayText);
                    propertyPrices[propertyId] = Convert.ToDecimal(row["Price"]);
                }

                if (cmbProperty.Items.Count > 0)
                {
                    cmbProperty.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading properties: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTransactionHistory()
        {
            try
            {
                if (GlobalData.CurrentAgent == null)
                {
                    MessageBox.Show("No agent logged in. Please login first.", "Authentication Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get the AgentID from PersonID
                string agentIdQuery = "SELECT AgentID FROM Agents WHERE PersonID = ?";
                var agentIdResult = DatabaseHelper.ExecuteScalar(agentIdQuery,
                    new OleDbParameter("@PersonID", GlobalData.CurrentAgent.PersonId) { OleDbType = OleDbType.Integer });

                if (agentIdResult == null || agentIdResult == DBNull.Value)
                {
                    MessageBox.Show("Agent not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int agentId = Convert.ToInt32(agentIdResult);

                string query = @"
                    SELECT t.TransactionID, p.Title, t.DealType, t.Amount, t.TransactionDate, t.Status
                    FROM Transactions t
                    INNER JOIN Properties p ON t.PropertyID = p.PropertyID
                    WHERE p.AgentID = ?";
                var dt = DatabaseHelper.ExecuteQuery(query, new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer });

                dataGridViewTransactions.DataSource = dt;
                dataGridViewTransactions.Columns["TransactionID"].HeaderText = "ID";
                dataGridViewTransactions.Columns["Title"].HeaderText = "Property";
                dataGridViewTransactions.Columns["DealType"].HeaderText = "Type";
                dataGridViewTransactions.Columns["Amount"].HeaderText = "Amount";
                dataGridViewTransactions.Columns["TransactionDate"].HeaderText = "Date";
                dataGridViewTransactions.Columns["Status"].HeaderText = "Status";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading transaction history: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbProperty_SelectedIndexChanged(object? sender, EventArgs e)
        {
            try
            {
                if (cmbProperty.SelectedIndex >= 0 && cmbProperty.SelectedItem != null)
                {
                    // Extract property ID from the selected item
                    string selectedItem = cmbProperty.SelectedItem.ToString() ?? "";
                    if (selectedItem.Contains(":"))
                    {
                        string[] parts = selectedItem.Split(':');
                        if (parts.Length > 0 && int.TryParse(parts[0].Trim(), out int propertyId))
                        {
                            // Auto-fill price if property price is known
                            if (propertyPrices.ContainsKey(propertyId))
                            {
                                txtPrice.Text = propertyPrices[propertyId].ToString("N0");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error selecting property: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnProcessTransaction_Click(object sender, EventArgs e)
        {
            try
            {
                string clientName = txtClientName.Text.Trim();
                string terms = txtTerms.Text.Trim();
                string dealType = cmbTransactionType.SelectedItem?.ToString() ?? "Sale";

                if (string.IsNullOrWhiteSpace(clientName))
                {
                    MessageBox.Show("Please enter client name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbProperty.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a property.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text.Replace(",", "").Replace("$", ""), out decimal price) || price <= 0)
                {
                    MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Extract PropertyID from dropdown
                string selectedItem = cmbProperty.SelectedItem?.ToString() ?? "";
                int propertyId = ExtractPropertyId(selectedItem);

                // Insert transaction
                string query = @"
                    INSERT INTO Transactions (PropertyID, ClientID, AgentID, DealType, Amount, TransactionDate, ContractDetails, Status)
                    VALUES (?, ?, ?, ?, ?, ?, ?, ?)";
                DatabaseHelper.ExecuteNonQuery(query,
                    new OleDbParameter("@PropertyID", propertyId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@ClientID", 1) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@AgentID", GlobalData.CurrentAgent?.PersonId ?? 1) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@DealType", dealType) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Amount", price) { OleDbType = OleDbType.Decimal },
                    new OleDbParameter("@TransactionDate", dtpTransactionDate.Value) { OleDbType = OleDbType.Date },
                    new OleDbParameter("@ContractDetails", $"Client: {clientName}. {terms}") { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Status", "Pending") { OleDbType = OleDbType.VarChar });

                MessageBox.Show("Transaction processed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadTransactionHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing transaction: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ExtractPropertyId(string selectedItem)
        {
            if (string.IsNullOrWhiteSpace(selectedItem)) return 0;
            string[] parts = selectedItem.Split(':');
            if (parts.Length > 0 && int.TryParse(parts[0].Trim(), out int id))
            {
                return id;
            }
            return 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnEditTransaction_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewTransactions.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a transaction to edit.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                txtPrice.Text = dataGridViewTransactions.SelectedRows[0].Cells["Amount"].Value?.ToString() ?? "0";
                dtpTransactionDate.Value = Convert.ToDateTime(dataGridViewTransactions.SelectedRows[0].Cells["TransactionDate"].Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading transaction: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteTransaction_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewTransactions.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a transaction to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int transactionId = Convert.ToInt32(dataGridViewTransactions.SelectedRows[0].Cells["TransactionID"].Value);

                if (MessageBox.Show("Are you sure you want to delete this transaction?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string query = "DELETE FROM Transactions WHERE TransactionID = ?";
                    DatabaseHelper.ExecuteNonQuery(query, new OleDbParameter("@TransactionID", transactionId) { OleDbType = OleDbType.Integer });

                    MessageBox.Show("Transaction deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadTransactionHistory();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting transaction: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtClientName.Clear();
            txtClientContact.Clear();
            cmbProperty.SelectedIndex = cmbProperty.Items.Count > 0 ? 0 : -1;
            cmbTransactionType.SelectedIndex = -1;
            txtPrice.Clear();
            txtTerms.Clear();
            dtpTransactionDate.Value = DateTime.Today;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProperties();
            LoadTransactionHistory();
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lblExit_Click(object sender, EventArgs e)
        {
            GlobalData.Logout();
            FormManager.NavigateTo<Form7>(this);
        }

        private void label1_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form36>(this);
        }
    }
}
