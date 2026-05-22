using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RealEstateSystem;

namespace FinalProjOOP2Increment1._3
{
    public partial class Form15 : Form
    {
        public Form15()
        {
            InitializeComponent();
            Load += Form15_Load;
        }

        private void Form15_Load(object? sender, EventArgs e)
        {
            LoadAnalyticsData();
            SetupChartPlaceholders();
        }

        private void LoadAnalyticsData()
        {
            try
            {
                // DATABASE VERSION - Query database for statistics
                var totalProperties = GetTotalProperties();
                var activeAgents = GetActiveAgents();
                var totalRevenue = CalculateTotalRevenue();
                var pendingDeals = CountPendingDeals();

                // Update summary cards
                lblTotalPropertiesValue.Text = totalProperties.ToString();
                lblActiveAgentsValue.Text = activeAgents.ToString();
                lblRevenueValue.Text = $"${totalRevenue:N0}";
                lblPendingDealsValue.Text = pendingDeals.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading analytics data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetTotalProperties()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Properties";
                var result = DatabaseHelper.ExecuteScalar(query);
                return Convert.ToInt32(result ?? 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting total properties: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private int GetActiveAgents()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Agents";
                var result = DatabaseHelper.ExecuteScalar(query);
                return Convert.ToInt32(result ?? 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting active agents: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private decimal CalculateTotalRevenue()
        {
            // DATABASE VERSION - Calculate total revenue from transactions
            try
            {
                string query = "SELECT SUM(Amount) FROM Transactions";
                var result = DatabaseHelper.ExecuteScalar(query);
                decimal revenue = 0;
                if (result != null && result != DBNull.Value)
                {
                    revenue = Convert.ToDecimal(result);
                }
                return revenue;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error calculating total revenue: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private int CountPendingDeals()
        {
            // DATABASE VERSION - Count pending inquiries
            try
            {
                string query = "SELECT COUNT(*) FROM Inquiries WHERE Status = 'Pending'";
                var result = DatabaseHelper.ExecuteScalar(query);
                return Convert.ToInt32(result ?? 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error counting pending deals: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private void SetupChartPlaceholders()
        {
            try
            {
                SetupPropertyChartPlaceholder();
                SetupAgentChartPlaceholder();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error setting up chart placeholders: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupPropertyChartPlaceholder()
        {
            // DATABASE VERSION - Create bar chart for top 5 performing agents by sales
            try
            {
                var agentSales = new Dictionary<string, decimal>();

                // Query to get sales by agent (Access SQL syntax)
                string query = "SELECT p.FullName, SUM(t.Amount) AS TotalSales FROM ((Transactions t INNER JOIN Properties pr ON t.PropertyID = pr.PropertyID) INNER JOIN Agents a ON pr.AgentID = a.AgentID) INNER JOIN Persons p ON a.PersonID = p.PersonID GROUP BY p.FullName ORDER BY SUM(t.Amount) DESC";

                var dt = DatabaseHelper.ExecuteQuery(query);

                foreach (DataRow row in dt.Rows)
                {
                    string agentName = row["FullName"]?.ToString() ?? "Unknown";
                    decimal totalSales = row["TotalSales"] != DBNull.Value ? Convert.ToDecimal(row["TotalSales"]) : 0;
                    agentSales[agentName] = totalSales;
                }

                // Take top 5 agents
                var topAgents = agentSales.Take(5).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

                // Draw bar chart on PictureBox
                DrawAgentBarChart(topAgents);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error setting up agent chart: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawAgentBarChart(Dictionary<string, decimal> agentSales)
        {
            try
            {
                Bitmap bmp = new Bitmap(picAgentBarChart.Width, picAgentBarChart.Height);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                    if (agentSales.Count == 0)
                    {
                        g.DrawString("No sales data available", new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0),
                            new SolidBrush(Color.FromArgb(150, 150, 150)), picAgentBarChart.Width / 2 - 80, picAgentBarChart.Height / 2);
                        picAgentBarChart.Image = bmp;
                        return;
                    }

                    decimal maxSales = agentSales.Values.Max();
                    if (maxSales == 0) maxSales = 1;

                    // Chart dimensions
                    int chartLeft = 100;
                    int chartTop = 30;
                    int chartWidth = picAgentBarChart.Width - chartLeft - 50;
                    int chartHeight = picAgentBarChart.Height - chartTop - 40;
                    int barWidth = chartWidth / agentSales.Count - 20;

                    // Draw bars
                    int barIndex = 0;
                    int y = chartTop;
                    int barHeight = chartHeight / agentSales.Count - 10;

                    foreach (var kvp in agentSales)
                    {
                        // Calculate bar width based on sales
                        int barLen = (int)((kvp.Value / maxSales) * (chartWidth - 100));

                        // Draw bar with gradient
                        Rectangle barRect = new Rectangle(chartLeft, y, barLen, barHeight);
                        using (LinearGradientBrush brush = new LinearGradientBrush(
                            barRect, Color.FromArgb(52, 152, 219), Color.FromArgb(41, 128, 185), LinearGradientMode.Horizontal))
                        {
                            g.FillRectangle(brush, barRect);
                        }

                        // Draw agent name on the left
                        string displayName = kvp.Key.Length > 15 ? kvp.Key.Substring(0, 15) + "..." : kvp.Key;
                        g.DrawString(displayName, new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0),
                            new SolidBrush(Color.FromArgb(50, 50, 50)), 10, y + barHeight / 2 - 6);

                        // Draw sales amount on the right of the bar
                        g.DrawString($"₱{kvp.Value:N0}", new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0),
                            new SolidBrush(Color.FromArgb(50, 50, 50)), chartLeft + barLen + 5, y + barHeight / 2 - 6);

                        y += barHeight + 10;
                        barIndex++;
                    }

                    // Draw title
                    g.DrawString("Sales Amount (₱)", new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0),
                        new SolidBrush(Color.FromArgb(100, 100, 100)), chartLeft + chartWidth / 2 - 40, chartTop - 20);
                }

                picAgentBarChart.Image = bmp;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error drawing bar chart: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupAgentChartPlaceholder()
        {
            // DATABASE VERSION - Create pie chart for sales by property type
            try
            {
                var salesByType = new Dictionary<string, decimal>();

                // Query to get sales by property type from Transactions and Properties tables
                string query = @"
                    SELECT p.PropertyType, SUM(t.Amount) AS TotalSales
                    FROM Transactions t
                    INNER JOIN Properties p ON t.PropertyID = p.PropertyID
                    GROUP BY p.PropertyType";

                var dt = DatabaseHelper.ExecuteQuery(query);

                foreach (DataRow row in dt.Rows)
                {
                    string propertyType = row["PropertyType"]?.ToString() ?? "Unknown";
                    decimal totalSales = row["TotalSales"] != DBNull.Value ? Convert.ToDecimal(row["TotalSales"]) : 0;

                    // Normalize property type names to handle variations
                    string normalizedType = NormalizePropertyType(propertyType);
                    salesByType[normalizedType] = salesByType.GetValueOrDefault(normalizedType, 0) + totalSales;
                }

                // Ensure we have data for the three main property types
                if (!salesByType.ContainsKey("House and Lot")) salesByType["House and Lot"] = 0;
                if (!salesByType.ContainsKey("Condominium")) salesByType["Condominium"] = 0;
                if (!salesByType.ContainsKey("Commercial Lot")) salesByType["Commercial Lot"] = 0;

                // Draw pie chart on PictureBox
                DrawSalesPieChart(salesByType);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error setting up sales chart: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string NormalizePropertyType(string propertyType)
        {
            // Normalize property type to handle different naming conventions
            if (string.IsNullOrEmpty(propertyType))
                return "Unknown";

            string normalized = propertyType.Trim().ToLower().Replace(" ", "");

            if (normalized.Contains("house") && normalized.Contains("lot"))
                return "House and Lot";
            if (normalized.Contains("house"))
                return "House and Lot";
            if (normalized.Contains("condominium") || normalized.Contains("condo"))
                return "Condominium";
            if (normalized.Contains("commercial"))
                return "Commercial Lot";

            // Return original if no match
            return propertyType;
        }

        private void DrawSalesPieChart(Dictionary<string, decimal> salesByType)
        {
            try
            {
                Bitmap bmp = new Bitmap(picSalesChart.Width, picSalesChart.Height);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                    // Calculate total sales
                    decimal totalSales = salesByType.Values.Sum();
                    if (totalSales == 0) totalSales = 1;

                    // Define colors for each property type
                    var colors = new Dictionary<string, Color>
                    {
                        { "House and Lot", Color.FromArgb(52, 152, 219) },
                        { "Condominium", Color.FromArgb(46, 204, 113) },
                        { "Commercial Lot", Color.FromArgb(241, 196, 15) }
                    };

                    // Calculate chart dimensions
                    int centerX = picSalesChart.Width / 2 - 80;
                    int centerY = picSalesChart.Height / 2;
                    int radius = Math.Min(picSalesChart.Width, picSalesChart.Height) / 3;

                    // Draw pie slices
                    float startAngle = 0;
                    int legendY = 20;

                    foreach (var kvp in salesByType)
                    {
                        float sweepAngle = (float)(kvp.Value / totalSales * 360);

                        if (sweepAngle > 0)
                        {
                            g.FillPie(new SolidBrush(colors[kvp.Key]),
                                centerX - radius, centerY - radius, radius * 2, radius * 2,
                                startAngle, sweepAngle);
                        }

                        // Draw legend on the right side
                        int legendX = picSalesChart.Width - 150;
                        g.FillRectangle(new SolidBrush(colors[kvp.Key]), legendX, legendY, 15, 15);
                        g.DrawString($"{kvp.Key}", new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0),
                            new SolidBrush(Color.FromArgb(50, 50, 50)), legendX + 20, legendY);
                        g.DrawString($"₱{kvp.Value:N0}", new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0),
                            new SolidBrush(Color.FromArgb(50, 50, 50)), legendX + 20, legendY + 15);
                        g.DrawString($"({(kvp.Value / totalSales * 100):F1}%)", new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0),
                            new SolidBrush(Color.FromArgb(100, 100, 100)), legendX + 20, legendY + 28);

                        legendY += 45;
                        startAngle += sweepAngle;
                    }

                    // Draw total in center
                    if (radius > 30)
                    {
                        g.DrawString("Total Sales", new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0),
                            new SolidBrush(Color.FromArgb(100, 100, 100)), centerX - 35, centerY - 15);
                        g.DrawString($"₱{totalSales:N0}", new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0),
                            new SolidBrush(Color.FromArgb(50, 50, 50)), centerX - 45, centerY - 2);
                    }
                }

                picSalesChart.Image = bmp;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error drawing pie chart: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                var report = GenerateAnalyticsReport();
                MessageBox.Show(report, "Analytics Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateAnalyticsReport()
        {
            var totalProperties = GetTotalProperties();
            var activeAgents = GetActiveAgents();
            var totalRevenue = CalculateTotalRevenue();
            var pendingDeals = CountPendingDeals();

            var report = $"ANALYTICS REPORT\n" +
                        $"================\n\n" +
                        $"SUMMARY METRICS:\n" +
                        $"----------------\n" +
                        $"Total Properties: {totalProperties}\n" +
                        $"Active Agents: {activeAgents}\n" +
                        $"Total Revenue: ${totalRevenue:N0}\n" +
                        $"Pending Deals: {pendingDeals}\n\n" +
                        $"PROPERTY BREAKDOWN:\n" +
                        $"------------------\n";

            // Add property type breakdown from database
            try
            {
                string query = "SELECT PropertyType, COUNT(*) AS PropCount FROM Properties GROUP BY PropertyType";
                var dt = DatabaseHelper.ExecuteQuery(query);

                foreach (DataRow row in dt.Rows)
                {
                    report += $"{row["PropertyType"]}: {row["PropCount"]} properties\n";
                }
            }
            catch
            {
                report += "Unable to load property breakdown\n";
            }

            report += $"\nAGENT PERFORMANCE:\n" +
                     $"------------------\n";

            // Add agent performance from database
            try
            {
                var agentPerformance = new Dictionary<string, int>();

                // Get all agents with their PersonID
                string agentQuery = "SELECT a.AgentID, p.FullName FROM Agents a INNER JOIN Persons p ON a.PersonID = p.PersonID";
                var agentsDt = DatabaseHelper.ExecuteQuery(agentQuery);

                foreach (DataRow agentRow in agentsDt.Rows)
                {
                    int agentId = Convert.ToInt32(agentRow["AgentID"]);
                    string fullName = agentRow["FullName"]?.ToString() ?? "Unknown";

                    // Get property count for this agent
                    string countQuery = "SELECT COUNT(*) FROM Properties WHERE AgentID = ?";
                    var countResult = DatabaseHelper.ExecuteScalar(countQuery, new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer });
                    int propertyCount = Convert.ToInt32(countResult ?? 0);

                    agentPerformance[fullName] = propertyCount;
                }

                // Sort by property count
                foreach (var kvp in agentPerformance.OrderByDescending(x => x.Value))
                {
                    report += $"{kvp.Key}: {kvp.Value} properties\n";
                }
            }
            catch
            {
                report += "Unable to load agent performance\n";
            }

            report += $"\nGenerated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";

            return report;
        }

        private void btnExportData_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                saveFileDialog.Title = "Export Analytics Data";
                saveFileDialog.FileName = $"PropTrack_Analytics_{DateTime.Now:yyyyMMdd}.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var csv = new System.Text.StringBuilder();

                    // Export sales by property type data
                    csv.AppendLine("Analytics Report - PropTrack");
                    csv.AppendLine($"Export Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    csv.AppendLine();

                    // Sales by Property Type
                    csv.AppendLine("Sales by Property Type");
                    csv.AppendLine("Property Type,Total Sales");

                    string query = @"
                        SELECT p.PropertyType, SUM(t.Amount) AS TotalSales
                        FROM Transactions t
                        INNER JOIN Properties p ON t.PropertyID = p.PropertyID
                        GROUP BY p.PropertyType";

                    var dtSalesByType = DatabaseHelper.ExecuteQuery(query);
                    foreach (DataRow row in dtSalesByType.Rows)
                    {
                        string propertyType = row["PropertyType"]?.ToString() ?? "Unknown";
                        decimal totalSales = row["TotalSales"] != DBNull.Value ? Convert.ToDecimal(row["TotalSales"]) : 0;
                        csv.AppendLine($"{propertyType},₱{totalSales:N2}");
                    }

                    csv.AppendLine();

                    // Top 5 Agents by Sales
                    csv.AppendLine("Top 5 Agents by Sales");
                    csv.AppendLine("Agent Name,Total Sales");

                    string agentQuery = @"
                        SELECT p.FullName, SUM(t.Amount) AS TotalSales
                        FROM ((Transactions t
                        INNER JOIN Properties pr ON t.PropertyID = pr.PropertyID)
                        INNER JOIN Agents a ON pr.AgentID = a.AgentID)
                        INNER JOIN Persons p ON a.PersonID = p.PersonID
                        GROUP BY p.FullName
                        ORDER BY SUM(t.Amount) DESC";

                    var dtAgents = DatabaseHelper.ExecuteQuery(agentQuery);
                    int agentCount = 0;
                    foreach (DataRow row in dtAgents.Rows)
                    {
                        if (agentCount >= 5) break;
                        string agentName = row["FullName"]?.ToString() ?? "Unknown";
                        decimal totalSales = row["TotalSales"] != DBNull.Value ? Convert.ToDecimal(row["TotalSales"]) : 0;
                        csv.AppendLine($"{agentName},₱{totalSales:N2}");
                        agentCount++;
                    }

                    System.IO.File.WriteAllText(saveFileDialog.FileName, csv.ToString());
                    MessageBox.Show("Analytics data exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefreshData_Click(object sender, EventArgs e)
        {
            try
            {
                LoadAnalyticsData();
                SetupChartPlaceholders();
                MessageBox.Show("Analytics data refreshed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error refreshing data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form29>(this);
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
