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
    public partial class Form27 : Form
    {
        public Form27()
        {
            InitializeComponent();
        }

        private void Form27_Load(object sender, EventArgs e)
        {
            // Set default date range
            dtpStartDate.Value = DateTime.Now.AddDays(-30);
            dtpEndDate.Value = DateTime.Now;
            cmbReportType.SelectedIndex = 0;

            LoadSummaryData();
            LoadReportData();
        }

        private void LoadSummaryData()
        {
            try
            {
                // DATABASE VERSION - Query database for summary data
                string propertiesQuery = "SELECT COUNT(*) FROM Properties";
                var propertiesResult = DatabaseHelper.ExecuteScalar(propertiesQuery);
                lblTotalProperties.Text = $"{Convert.ToInt32(propertiesResult ?? 0)} Properties";

                string agentsQuery = "SELECT COUNT(*) FROM Agents";
                var agentsResult = DatabaseHelper.ExecuteScalar(agentsQuery);
                lblTotalAgents.Text = $"{Convert.ToInt32(agentsResult ?? 0)} Agents";

                string transactionsQuery = "SELECT COUNT(*) FROM Transactions";
                var transactionsResult = DatabaseHelper.ExecuteScalar(transactionsQuery);
                lblTotalTransactions.Text = $"{Convert.ToInt32(transactionsResult ?? 0)} Transactions";

                string revenueQuery = "SELECT SUM(Amount) FROM Transactions";
                var revenueResult = DatabaseHelper.ExecuteScalar(revenueQuery);
                decimal totalRevenue = 0;
                if (revenueResult != null && revenueResult != DBNull.Value)
                {
                    totalRevenue = Convert.ToDecimal(revenueResult);
                }
                lblTotalRevenue.Text = $"Revenue: {totalRevenue:C}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading summary data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReportData()
        {
            try
            {
                // Apply filters based on report type
                DataTable dt;

                switch (cmbReportType.SelectedItem?.ToString())
                {
                    case "Sales Only":
                        // Query Properties table for sold properties
                        string salesQuery = "SELECT PropertyID, Title, PropertyType, Location, Price, Status FROM Properties WHERE Status = 'Sold' ORDER BY PropertyID DESC";
                        dt = DatabaseHelper.ExecuteQuery(salesQuery);
                        dataGridViewReports.DataSource = dt;
                        dataGridViewReports.Columns["PropertyID"].HeaderText = "ID";
                        dataGridViewReports.Columns["Title"].HeaderText = "Property";
                        dataGridViewReports.Columns["PropertyType"].HeaderText = "Type";
                        dataGridViewReports.Columns["Location"].HeaderText = "Location";
                        dataGridViewReports.Columns["Price"].HeaderText = "Price";
                        dataGridViewReports.Columns["Status"].HeaderText = "Status";
                        return;

                    case "Rentals Only":
                        // Query Properties table for rented properties
                        string rentalsQuery = "SELECT PropertyID, Title, PropertyType, Location, Price, Status FROM Properties WHERE Status = 'Rented' ORDER BY PropertyID DESC";
                        dt = DatabaseHelper.ExecuteQuery(rentalsQuery);
                        dataGridViewReports.DataSource = dt;
                        dataGridViewReports.Columns["PropertyID"].HeaderText = "ID";
                        dataGridViewReports.Columns["Title"].HeaderText = "Property";
                        dataGridViewReports.Columns["PropertyType"].HeaderText = "Type";
                        dataGridViewReports.Columns["Location"].HeaderText = "Location";
                        dataGridViewReports.Columns["Price"].HeaderText = "Price";
                        dataGridViewReports.Columns["Status"].HeaderText = "Status";
                        return;
                    case "By Agent":
                        // Group by agent - use simpler query
                        try
                        {
                            string agentQuery = "SELECT a.AgentID, p.FullName AS AgentName, COUNT(t.TransactionID) AS TransactionCount FROM (Agents a INNER JOIN Persons p ON a.PersonID = p.PersonID) LEFT JOIN (Properties pr INNER JOIN Transactions t ON pr.PropertyID = t.PropertyID) ON a.AgentID = pr.AgentID GROUP BY a.AgentID, p.FullName";
                            var agentDt = DatabaseHelper.ExecuteQuery(agentQuery);
                            dataGridViewReports.DataSource = agentDt;
                            dataGridViewReports.Columns["AgentID"].HeaderText = "Agent ID";
                            dataGridViewReports.Columns["AgentName"].HeaderText = "Agent Name";
                            dataGridViewReports.Columns["TransactionCount"].HeaderText = "Transactions";
                            return;
                        }
                        catch
                        {
                            // Fallback: use separate queries
                            var agentPerformance = new DataTable();
                            agentPerformance.Columns.Add("AgentID", typeof(int));
                            agentPerformance.Columns.Add("AgentName", typeof(string));
                            agentPerformance.Columns.Add("TransactionCount", typeof(int));

                            string agentsQuery = "SELECT a.AgentID, p.FullName FROM Agents a INNER JOIN Persons p ON a.PersonID = p.PersonID";
                            var agentsDt = DatabaseHelper.ExecuteQuery(agentsQuery);

                            foreach (DataRow agentRow in agentsDt.Rows)
                            {
                                int agentId = Convert.ToInt32(agentRow["AgentID"]);
                                string agentName = agentRow["FullName"]?.ToString() ?? "Unknown";

                                string countQuery = "SELECT COUNT(*) FROM Properties WHERE AgentID = ?";
                                var countResult = DatabaseHelper.ExecuteScalar(countQuery, new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer });
                                int count = Convert.ToInt32(countResult ?? 0);

                                agentPerformance.Rows.Add(agentId, agentName, count);
                            }

                            dataGridViewReports.DataSource = agentPerformance;
                            dataGridViewReports.Columns["AgentID"].HeaderText = "Agent ID";
                            dataGridViewReports.Columns["AgentName"].HeaderText = "Agent Name";
                            dataGridViewReports.Columns["TransactionCount"].HeaderText = "Properties";
                            return;
                        }

                    case "By Property Type":
                        // Group by property type - use simpler query
                        try
                        {
                            string typeQuery = "SELECT p.PropertyType, COUNT(t.TransactionID) AS TransactionCount FROM Properties p LEFT JOIN Transactions t ON p.PropertyID = t.PropertyID GROUP BY p.PropertyType";
                            var typeDt = DatabaseHelper.ExecuteQuery(typeQuery);
                            dataGridViewReports.DataSource = typeDt;
                            dataGridViewReports.Columns["PropertyType"].HeaderText = "Property Type";
                            dataGridViewReports.Columns["TransactionCount"].HeaderText = "Transactions";
                            return;
                        }
                        catch
                        {
                            // Fallback: use separate queries
                            var typeStats = new DataTable();
                            typeStats.Columns.Add("PropertyType", typeof(string));
                            typeStats.Columns.Add("TransactionCount", typeof(int));

                            string typesQuery = "SELECT DISTINCT PropertyType FROM Properties";
                            var typesDt = DatabaseHelper.ExecuteQuery(typesQuery);

                            foreach (DataRow typeRow in typesDt.Rows)
                            {
                                string propertyType = typeRow["PropertyType"]?.ToString() ?? "Unknown";

                                string countQuery = "SELECT COUNT(*) FROM Transactions t INNER JOIN Properties p ON t.PropertyID = p.PropertyID WHERE p.PropertyType = ?";
                                var countResult = DatabaseHelper.ExecuteScalar(countQuery, new OleDbParameter("@PropertyType", propertyType) { OleDbType = OleDbType.VarChar });
                                int count = Convert.ToInt32(countResult ?? 0);

                                typeStats.Rows.Add(propertyType, count);
                            }

                            dataGridViewReports.DataSource = typeStats;
                            dataGridViewReports.Columns["PropertyType"].HeaderText = "Property Type";
                            dataGridViewReports.Columns["TransactionCount"].HeaderText = "Transactions";
                            return;
                        }

                    default:
                        // All Transactions - query Transactions table
                        string allQuery = "SELECT t.TransactionID, t.PropertyID, p.Title, t.TransactionDate, t.Amount, t.DealType FROM Transactions t LEFT JOIN Properties p ON t.PropertyID = p.PropertyID ORDER BY t.TransactionDate DESC";
                        dt = DatabaseHelper.ExecuteQuery(allQuery);
                        dataGridViewReports.DataSource = dt;
                        dataGridViewReports.Columns["TransactionID"].HeaderText = "ID";
                        dataGridViewReports.Columns["PropertyID"].HeaderText = "Property ID";
                        dataGridViewReports.Columns["Title"].HeaderText = "Property";
                        dataGridViewReports.Columns["TransactionDate"].HeaderText = "Date";
                        dataGridViewReports.Columns["Amount"].HeaderText = "Amount";
                        dataGridViewReports.Columns["DealType"].HeaderText = "Type";
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading report data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            LoadReportData();
            MessageBox.Show("Report generated successfully!", "Report Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                saveFileDialog.Title = "Export Report";
                saveFileDialog.FileName = $"PropTrack_Report_{DateTime.Now:yyyyMMdd}.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Simple CSV export implementation
                    var csv = new System.Text.StringBuilder();

                    // Add headers
                    for (int i = 0; i < dataGridViewReports.Columns.Count; i++)
                    {
                        csv.Append(dataGridViewReports.Columns[i].HeaderText);
                        if (i < dataGridViewReports.Columns.Count - 1)
                            csv.Append(",");
                    }
                    csv.AppendLine();

                    // Add data rows
                    foreach (DataGridViewRow row in dataGridViewReports.Rows)
                    {
                        for (int i = 0; i < row.Cells.Count; i++)
                        {
                            csv.Append(row.Cells[i].Value?.ToString() ?? "");
                            if (i < row.Cells.Count - 1)
                                csv.Append(",");
                        }
                        csv.AppendLine();
                    }

                    System.IO.File.WriteAllText(saveFileDialog.FileName, csv.ToString());
                    MessageBox.Show("Report exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSummaryData();
            LoadReportData();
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
            // Already on this page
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

        private void label2_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form15>(this);
        }
    }
}
