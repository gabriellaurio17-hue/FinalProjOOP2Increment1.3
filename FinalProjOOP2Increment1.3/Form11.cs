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

namespace FinalProjOOP2Increment1._3
{
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
            LoadStatistics();
            LoadRecentSoldProperties();
        }

        private void LoadRecentSoldProperties()
        {
            try
            {
                // DATABASE VERSION - Load top 3 recent sold properties
                string query = @"
                    SELECT TOP 3 Title, Location, Status
                    FROM Properties
                    WHERE Status = 'Sold'
                    ORDER BY PropertyID DESC";
                var dt = DatabaseHelper.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    // Card 1
                    if (dt.Rows.Count >= 1)
                    {
                        card1Title.Text = dt.Rows[0]["Title"]?.ToString() ?? "No Data";
                        card1Location.Text = dt.Rows[0]["Location"]?.ToString() ?? "N/A";
                        card1Price.Text = "Sold";
                        card1Status.Text = "Sold";
                        card1Status.BackColor = Color.FromArgb(244, 67, 54);
                    }

                    // Card 2
                    if (dt.Rows.Count >= 2)
                    {
                        card2Title.Text = dt.Rows[1]["Title"]?.ToString() ?? "No Data";
                        card2Location.Text = dt.Rows[1]["Location"]?.ToString() ?? "N/A";
                        card2Price.Text = "Sold";
                        card2Status.Text = "Sold";
                        card2Status.BackColor = Color.FromArgb(244, 67, 54);
                    }

                    // Card 3
                    if (dt.Rows.Count >= 3)
                    {
                        card3Title.Text = dt.Rows[2]["Title"]?.ToString() ?? "No Data";
                        card3Location.Text = dt.Rows[2]["Location"]?.ToString() ?? "N/A";
                        card3Price.Text = "Sold";
                        card3Status.Text = "Sold";
                        card3Status.BackColor = Color.FromArgb(244, 67, 54);
                    }
                }
                else
                {
                    // Hide property cards if no sold properties
                    propertyCard1.Visible = false;
                    propertyCard2.Visible = false;
                    propertyCard3.Visible = false;
                    lblFeaturedProperties.Text = "Recent Sold Properties (No Data)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading recent sold properties: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                // DATABASE VERSION - Load actual statistics
                
                // Count properties with Available status
                string propertiesQuery = "SELECT COUNT(*) FROM Properties WHERE Status = 'Available'";
                var propertiesResult = DatabaseHelper.ExecuteScalar(propertiesQuery);
                lblActiveListings.Text = Convert.ToInt32(propertiesResult ?? 0).ToString();

                // Count all agents
                string agentsQuery = "SELECT COUNT(*) FROM Agents";
                var agentsResult = DatabaseHelper.ExecuteScalar(agentsQuery);
                lblAgents.Text = Convert.ToInt32(agentsResult ?? 0).ToString();

                // Count sold and rented properties
                string dealsQuery = "SELECT COUNT(*) FROM Properties WHERE Status = 'Sold' OR Status = 'Rented'";
                var dealsResult = DatabaseHelper.ExecuteScalar(dealsQuery);
                lblDealsClosed.Text = Convert.ToInt32(dealsResult ?? 0).ToString();
            }
            catch (Exception ex)
            {
                // On error, keep default values from designer
                MessageBox.Show($"Error loading statistics: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblDashboard_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form16>(this);
        }

        private void lblProperties_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form17>(this);
        }

        private void lblExit_Click(object sender, EventArgs e)
        {
            GlobalData.Logout();
            FormManager.NavigateTo<Form7>(this);
        }

        private void lblStatistics_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form33>(this);
        }

        private void lblProfile_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form34>(this);
        }

        private void lblMessages_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form35>(this);
        }

        private void btnBrowseListings_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form17>(this);
        }
    }
}
