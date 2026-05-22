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
    public partial class Form22 : Form
    {
        public Form22()
        {
            InitializeComponent();
            Load += Form22_Load;
        }

        private void Form22_Load(object? sender, EventArgs e)
        {
            LoadProperties();
            LoadInquiryHistory();
            SetupNavigation();

            // Set default date to today
            dtpInquiryDate.Value = DateTime.Today;
        }

        private void SetupNavigation()
        {
            // Setup navigation click events
            lblHome.Click += (s, e) => FormManager.NavigateTo<Form7>(this);
            lblDashboard.Click += (s, e) => FormManager.NavigateTo<Form19>(this);
            lblProperties.Click += (s, e) => FormManager.NavigateTo<Form20>(this);
            lblInquiries.Click += (s, e) => { /* Already on Inquiries page */ };
            lblTransactions.Click += (s, e) => FormManager.NavigateTo<Form23>(this);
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

                string query = "SELECT PropertyID, Title, Location FROM Properties WHERE AgentID = ?";
                var dt = DatabaseHelper.ExecuteQuery(query, new OleDbParameter("@AgentID", GlobalData.CurrentAgent.PersonId) { OleDbType = OleDbType.Integer });

                foreach (DataRow row in dt.Rows)
                {
                    cmbProperty.Items.Add($"{row["PropertyID"]}: {row["Title"]} - {row["Location"]}");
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

        private void LoadInquiryHistory()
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
                    SELECT i.InquiryID, p.Title, i.InquiryDate, i.Notes, i.Status
                    FROM Inquiries i
                    INNER JOIN Properties p ON i.PropertyID = p.PropertyID
                    WHERE p.AgentID = ?";
                var dt = DatabaseHelper.ExecuteQuery(query, new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer });

                dataGridViewInquiries.DataSource = dt;
                dataGridViewInquiries.Columns["InquiryID"].HeaderText = "ID";
                dataGridViewInquiries.Columns["Title"].HeaderText = "Property";
                dataGridViewInquiries.Columns["InquiryDate"].HeaderText = "Date";
                dataGridViewInquiries.Columns["Notes"].HeaderText = "Notes";
                dataGridViewInquiries.Columns["Status"].HeaderText = "Status";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading inquiry history: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRecordInquiry_Click(object sender, EventArgs e)
        {
            try
            {
                string clientName = txtClientName.Text.Trim();
                string contact = txtClientContact.Text.Trim();
                string notes = txtNotes.Text.Trim();

                if (string.IsNullOrWhiteSpace(clientName) || string.IsNullOrWhiteSpace(contact))
                {
                    MessageBox.Show("Please enter client name and contact.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbProperty.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a property.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Extract PropertyID from dropdown
                string selectedItem = cmbProperty.SelectedItem?.ToString() ?? "";
                int propertyId = ExtractPropertyId(selectedItem);

                // Simplified: Use ClientID = 1 (you may need to create client records separately)
                string query = "INSERT INTO Inquiries (PropertyID, ClientID, AgentID, InquiryDate, Notes, Status) VALUES (?, ?, ?, ?, ?, ?)";
                DatabaseHelper.ExecuteNonQuery(query,
                    new OleDbParameter("@PropertyID", propertyId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@ClientID", 1) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@AgentID", GlobalData.CurrentAgent.PersonId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@InquiryDate", dtpInquiryDate.Value) { OleDbType = OleDbType.Date },
                    new OleDbParameter("@Notes", $"Client: {clientName}, Contact: {contact}. {notes}") { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Status", "Pending") { OleDbType = OleDbType.VarChar });

                MessageBox.Show("Inquiry recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadInquiryHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error recording inquiry: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnEditInquiry_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewInquiries.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select an inquiry to edit.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string notes = dataGridViewInquiries.SelectedRows[0].Cells["Notes"].Value?.ToString() ?? "";
                txtNotes.Text = notes;
                dtpInquiryDate.Value = Convert.ToDateTime(dataGridViewInquiries.SelectedRows[0].Cells["InquiryDate"].Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading inquiry: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteInquiry_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewInquiries.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select an inquiry to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int inquiryId = Convert.ToInt32(dataGridViewInquiries.SelectedRows[0].Cells["InquiryID"].Value);

                if (MessageBox.Show("Are you sure you want to delete this inquiry?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string query = "DELETE FROM Inquiries WHERE InquiryID = ?";
                    DatabaseHelper.ExecuteNonQuery(query, new OleDbParameter("@InquiryID", inquiryId) { OleDbType = OleDbType.Integer });

                    MessageBox.Show("Inquiry deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadInquiryHistory();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting inquiry: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtClientName.Clear();
            txtClientContact.Clear();
            cmbProperty.SelectedIndex = -1;
            cmbInquiryType.SelectedIndex = -1;
            txtNotes.Clear();
            dtpInquiryDate.Value = DateTime.Today;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProperties();
            LoadInquiryHistory();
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

        private void lblTransactions_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form22>(this);
        }
    }
}
