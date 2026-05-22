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
    public partial class Form29 : Form
    {
        public Form29()
        {
            InitializeComponent();
        }

        private void Form29_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                // DATABASE VERSION - Query database for counts
                string propertiesQuery = "SELECT COUNT(*) FROM Properties";
                var propertiesResult = DatabaseHelper.ExecuteScalar(propertiesQuery);
                lblPropertiesCount.Text = Convert.ToInt32(propertiesResult ?? 0).ToString();

                string agentsQuery = "SELECT COUNT(*) FROM Agents";
                var agentsResult = DatabaseHelper.ExecuteScalar(agentsQuery);
                lblAgentsCount.Text = Convert.ToInt32(agentsResult ?? 0).ToString();

                string clientsQuery = "SELECT COUNT(*) FROM Clients";
                var clientsResult = DatabaseHelper.ExecuteScalar(clientsQuery);
                lblClientsCount.Text = Convert.ToInt32(clientsResult ?? 0).ToString();

                string transactionsQuery = "SELECT COUNT(*) FROM Transactions";
                var transactionsResult = DatabaseHelper.ExecuteScalar(transactionsQuery);
                lblReportsCount.Text = Convert.ToInt32(transactionsResult ?? 0).ToString();

                string usersQuery = "SELECT COUNT(*) FROM Users";
                var usersResult = DatabaseHelper.ExecuteScalar(usersQuery);
                lblUsersCount.Text = Convert.ToInt32(usersResult ?? 0).ToString();

                // Load recent sold properties and clients
                LoadRecentSoldProperties();
                LoadRecentClients();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecentSoldProperties()
        {
            try
            {
                string query = @"
                    SELECT TOP 3 Title, Location, Status
                    FROM Properties
                    WHERE Status = 'Sold'
                    ORDER BY PropertyID DESC";
                var dt = DatabaseHelper.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    // Property 1
                    if (dt.Rows.Count >= 1)
                    {
                        sold1Title.Text = dt.Rows[0]["Title"]?.ToString() ?? "No Data";
                        sold1Location.Text = dt.Rows[0]["Location"]?.ToString() ?? "N/A";
                        sold1Status.Text = "Sold";
                    }

                    // Property 2
                    if (dt.Rows.Count >= 2)
                    {
                        sold2Title.Text = dt.Rows[1]["Title"]?.ToString() ?? "No Data";
                        sold2Location.Text = dt.Rows[1]["Location"]?.ToString() ?? "N/A";
                        sold2Status.Text = "Sold";
                    }

                    // Property 3
                    if (dt.Rows.Count >= 3)
                    {
                        sold3Title.Text = dt.Rows[2]["Title"]?.ToString() ?? "No Data";
                        sold3Location.Text = dt.Rows[2]["Location"]?.ToString() ?? "N/A";
                        sold3Status.Text = "Sold";
                    }
                }
                else
                {
                    sold1Title.Text = "No Data";
                    sold1Location.Text = "N/A";
                    sold2Title.Text = "No Data";
                    sold2Location.Text = "N/A";
                    sold3Title.Text = "No Data";
                    sold3Location.Text = "N/A";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading recent sold properties: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadRecentClients()
        {
            try
            {
                string query = @"
                    SELECT TOP 3 u.Username, c.ClientType
                    FROM Clients c INNER JOIN Users u ON c.PersonID = u.UserID
                    ORDER BY c.ClientID DESC";
                var dt = DatabaseHelper.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    // Client 1
                    if (dt.Rows.Count >= 1)
                    {
                        client1Name.Text = dt.Rows[0]["Username"]?.ToString() ?? "No Data";
                        client1Type.Text = dt.Rows[0]["ClientType"]?.ToString() ?? "N/A";
                    }

                    // Client 2
                    if (dt.Rows.Count >= 2)
                    {
                        client2Name.Text = dt.Rows[1]["Username"]?.ToString() ?? "No Data";
                        client2Type.Text = dt.Rows[1]["ClientType"]?.ToString() ?? "N/A";
                    }

                    // Client 3
                    if (dt.Rows.Count >= 3)
                    {
                        client3Name.Text = dt.Rows[2]["Username"]?.ToString() ?? "No Data";
                        client3Type.Text = dt.Rows[2]["ClientType"]?.ToString() ?? "N/A";
                    }
                }
                else
                {
                    client1Name.Text = "No Data";
                    client1Type.Text = "N/A";
                    client2Name.Text = "No Data";
                    client2Type.Text = "N/A";
                    client3Name.Text = "No Data";
                    client3Type.Text = "N/A";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading recent clients: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void btnTestDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                // Test database connection
                string query = "SELECT COUNT(*) FROM Users";
                var result = DatabaseHelper.ExecuteScalar(query);

                MessageBox.Show(
                    $"✅ Database Connection Successful!\n\n" +
                    $"Total Users in Database: {result}\n\n" +
                    $"Your database is connected and working.",
                    "Database Test",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ Database Connection Failed!\n\n" +
                    $"Error: {ex.Message}\n\n" +
                    $"Please check:\n" +
                    $"1. Database file path in DatabaseHelper.cs\n" +
                    $"2. Microsoft Access Database Engine is installed\n" +
                    $"3. Database file exists and is not locked",
                    "Database Test",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnProperties_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form25>(this);
        }

        private void btnAgents_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form26>(this);
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form32>(this);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form27>(this);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form28>(this);
        }

        private void lblHome_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form7>(this);
        }

        private void lblDashboard_Click(object sender, EventArgs e)
        {
            // Already on this page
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
