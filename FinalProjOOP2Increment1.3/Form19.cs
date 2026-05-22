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
    public partial class Form19 : Form
    {
        public Form19()
        {
            InitializeComponent();
            Load += Form19_Load;
        }

        private void Form19_Load(object? sender, EventArgs e)
        {
            LoadAgentInfo();
            SetupNavigation();
        }

        private void LoadAgentInfo()
        {
            try
            {
                if (GlobalData.CurrentAgent != null)
                {
                    lblAgentName.Text = $"Welcome, {GlobalData.CurrentAgent.FullName}";

                    // Load agent statistics
                    LoadAgentStatistics();

                    // Load recent inquiries and transactions
                    LoadRecentInquiries();
                    LoadRecentTransactions();
                }
                else
                {
                    lblAgentName.Text = "No agent logged in";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading agent info: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecentInquiries()
        {
            try
            {
                if (GlobalData.CurrentAgent != null)
                {
                    string query = @"
                        SELECT TOP 3 i.ClientID, i.Notes, i.Status
                        FROM Inquiries i INNER JOIN Properties p ON i.PropertyID = p.PropertyID
                        WHERE p.AgentID = ?
                        ORDER BY i.InquiryID DESC";
                    var dt = DatabaseHelper.ExecuteQuery(query,
                        new OleDbParameter("@AgentID", GlobalData.CurrentAgent.PersonId) { OleDbType = OleDbType.Integer });

                    if (dt.Rows.Count > 0)
                    {
                        // Inquiry 1
                        if (dt.Rows.Count >= 1)
                        {
                            inquiry1ClientID.Text = $"Client: {dt.Rows[0]["ClientID"]?.ToString() ?? "N/A"}";
                            inquiry1Notes.Text = dt.Rows[0]["Notes"]?.ToString() ?? "No Data";
                            inquiry1Status.Text = dt.Rows[0]["Status"]?.ToString() ?? "N/A";
                        }

                        // Inquiry 2
                        if (dt.Rows.Count >= 2)
                        {
                            inquiry2ClientID.Text = $"Client: {dt.Rows[1]["ClientID"]?.ToString() ?? "N/A"}";
                            inquiry2Notes.Text = dt.Rows[1]["Notes"]?.ToString() ?? "No Data";
                            inquiry2Status.Text = dt.Rows[1]["Status"]?.ToString() ?? "N/A";
                        }

                        // Inquiry 3
                        if (dt.Rows.Count >= 3)
                        {
                            inquiry3ClientID.Text = $"Client: {dt.Rows[2]["ClientID"]?.ToString() ?? "N/A"}";
                            inquiry3Notes.Text = dt.Rows[2]["Notes"]?.ToString() ?? "No Data";
                            inquiry3Status.Text = dt.Rows[2]["Status"]?.ToString() ?? "N/A";
                        }
                    }
                    else
                    {
                        inquiry1ClientID.Text = "Client: N/A";
                        inquiry1Notes.Text = "No Data";
                        inquiry1Status.Text = "N/A";
                        inquiry2ClientID.Text = "Client: N/A";
                        inquiry2Notes.Text = "No Data";
                        inquiry2Status.Text = "N/A";
                        inquiry3ClientID.Text = "Client: N/A";
                        inquiry3Notes.Text = "No Data";
                        inquiry3Status.Text = "N/A";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading recent inquiries: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadRecentTransactions()
        {
            try
            {
                if (GlobalData.CurrentAgent != null)
                {
                    string query = @"
                        SELECT TOP 3 p.Title, t.Amount, t.TransactionDate
                        FROM Transactions t INNER JOIN Properties p ON t.PropertyID = p.PropertyID
                        WHERE p.AgentID = ?
                        ORDER BY t.TransactionID DESC";
                    var dt = DatabaseHelper.ExecuteQuery(query,
                        new OleDbParameter("@AgentID", GlobalData.CurrentAgent.PersonId) { OleDbType = OleDbType.Integer });

                    if (dt.Rows.Count > 0)
                    {
                        // Transaction 1
                        if (dt.Rows.Count >= 1)
                        {
                            trans1Property.Text = dt.Rows[0]["Title"]?.ToString() ?? "No Data";
                            trans1Amount.Text = $"P{Convert.ToDecimal(dt.Rows[0]["Amount"] ?? 0):N0}";
                            trans1Date.Text = dt.Rows[0]["TransactionDate"]?.ToString() ?? "N/A";
                        }

                        // Transaction 2
                        if (dt.Rows.Count >= 2)
                        {
                            trans2Property.Text = dt.Rows[1]["Title"]?.ToString() ?? "No Data";
                            trans2Amount.Text = $"P{Convert.ToDecimal(dt.Rows[1]["Amount"] ?? 0):N0}";
                            trans2Date.Text = dt.Rows[1]["TransactionDate"]?.ToString() ?? "N/A";
                        }

                        // Transaction 3
                        if (dt.Rows.Count >= 3)
                        {
                            trans3Property.Text = dt.Rows[2]["Title"]?.ToString() ?? "No Data";
                            trans3Amount.Text = $"P{Convert.ToDecimal(dt.Rows[2]["Amount"] ?? 0):N0}";
                            trans3Date.Text = dt.Rows[2]["TransactionDate"]?.ToString() ?? "N/A";
                        }
                    }
                    else
                    {
                        trans1Property.Text = "No Data";
                        trans1Amount.Text = "N/A";
                        trans1Date.Text = "N/A";
                        trans2Property.Text = "No Data";
                        trans2Amount.Text = "N/A";
                        trans2Date.Text = "N/A";
                        trans3Property.Text = "No Data";
                        trans3Amount.Text = "N/A";
                        trans3Date.Text = "N/A";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading recent transactions: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadAgentStatistics()
        {
            try
            {
                if (GlobalData.CurrentAgent != null)
                {
                    // DATABASE VERSION - Count properties for this agent
                    string propertyQuery = "SELECT COUNT(*) FROM Properties WHERE AgentID = ?";
                    var propertyResult = DatabaseHelper.ExecuteScalar(propertyQuery,
                        new OleDbParameter("@AgentID", GlobalData.CurrentAgent.PersonId) { OleDbType = OleDbType.Integer });
                    int propertyCount = Convert.ToInt32(propertyResult ?? 0);

                    // DATABASE VERSION - Count inquiries for this agent's properties
                    string inquiryQuery = @"
                        SELECT COUNT(*) 
                        FROM (Inquiries i
                        INNER JOIN Properties p ON i.PropertyID = p.PropertyID)
                        WHERE p.AgentID = ?";
                    var inquiryResult = DatabaseHelper.ExecuteScalar(inquiryQuery,
                        new OleDbParameter("@AgentID", GlobalData.CurrentAgent.PersonId) { OleDbType = OleDbType.Integer });
                    int inquiryCount = Convert.ToInt32(inquiryResult ?? 0);

                    // DATABASE VERSION - Count transactions for this agent's properties
                    string transactionQuery = @"
                        SELECT COUNT(*) 
                        FROM (Transactions t
                        INNER JOIN Properties p ON t.PropertyID = p.PropertyID)
                        WHERE p.AgentID = ?";
                    var transactionResult = DatabaseHelper.ExecuteScalar(transactionQuery,
                        new OleDbParameter("@AgentID", GlobalData.CurrentAgent.PersonId) { OleDbType = OleDbType.Integer });
                    int transactionCount = Convert.ToInt32(transactionResult ?? 0);

                    lblAgentStats.Text = $"Properties: {propertyCount} | Inquiries: {inquiryCount} | Transactions: {transactionCount}";
                }
                else
                {
                    lblAgentStats.Text = "Properties: 0 | Inquiries: 0 | Transactions: 0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading statistics: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupNavigation()
        {
            // Setup navigation click events
            lblHome.Click += (s, e) => FormManager.NavigateTo<Form7>(this);
            lblDashboard.Click += (s, e) => { /* Already on Dashboard page */ };
            lblProperties.Click += (s, e) => FormManager.NavigateTo<Form20>(this); // Agent Properties
            lblInquiries.Click += (s, e) => FormManager.NavigateTo<Form22>(this); // Inquiry System
            lblTransactions.Click += (s, e) => FormManager.NavigateTo<Form23>(this); // Transaction Processing
            lblExit.Click += (s, e) => { GlobalData.Logout(); FormManager.NavigateTo<Form7>(this); };
        }

        private void btnViewProperties_Click(object sender, EventArgs e)
        {
            // Navigate to Agent Properties view (Form20)
            FormManager.NavigateTo<Form20>(this);
        }

        private void btnRecordInquiry_Click(object sender, EventArgs e)
        {
            // Navigate to Record Inquiry form (Form22)
            FormManager.NavigateTo<Form22>(this);
        }

        private void btnProcessTransaction_Click(object sender, EventArgs e)
        {
            // Navigate to Process Transaction form (Form23)
            FormManager.NavigateTo<Form23>(this);
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form36>(this);
        }

        private void lblTransactions_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form23>(this);
        }
    }
}
