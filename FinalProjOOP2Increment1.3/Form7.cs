using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RealEstateSystem;

namespace FinalProjOOP2Increment1._3
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
            Load += Form7_Load;
        }

        private void Form7_Load(object? sender, EventArgs e)
        {
            UpdateUIForLoginStatus();
        }

        private void UpdateUIForLoginStatus()
        {
            try
            {
                // Check if agent is logged in
                if (GlobalData.CurrentAgent != null)
                {
                    // Show agent-specific options
                    ShowAgentOptions();
                }
                else if (GlobalData.CurrentUser != null)
                {
                    // Show user-specific options
                    ShowUserOptions();
                }
                else
                {
                    // Show default options
                    ShowDefaultOptions();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating UI: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAgentOptions()
        {
            // Update labels for agent
            lblWelcome.Text = $"Welcome, {GlobalData.CurrentAgent?.FullName ?? "Agent"}!";

            // Update admin panel
            lblAdminTitle.Text = "Admin Dashboard";
            lblAdminDesc.Text = "Manage system settings and users";
            btnAdminAccess.Text = "Admin Dashboard";

            // Update agent panel
            lblAgentTitle.Text = "Agent Dashboard";
            lblAgentDesc.Text = "Manage properties, inquiries, and transactions";
            btnAgentAccess.Text = "Agent Dashboard";

            // Update user panel
            lblUserTitle.Text = "Property Listings";
            lblUserDesc.Text = "Browse available properties";
            btnUserAccess.Text = "View Properties";

            // Show logout button
            btnLogout.Visible = true;
        }

        private void ShowUserOptions()
        {
            // Update labels for regular user
            lblWelcome.Text = "Welcome to PropTrack!";

            // Update admin panel
            lblAdminTitle.Text = "Admin Access";
            lblAdminDesc.Text = "System administration (Admin only)";
            btnAdminAccess.Text = "Admin Login";

            // Update agent panel
            lblAgentTitle.Text = "Agent Access";
            lblAgentDesc.Text = "Agent portal (Agents only)";
            btnAgentAccess.Text = "Agent Login";

            // Update user panel
            lblUserTitle.Text = "User Dashboard";
            lblUserDesc.Text = "View your dashboard and properties";
            btnUserAccess.Text = "User Dashboard";

            // Show logout button
            btnLogout.Visible = true;
        }

        private void ShowDefaultOptions()
        {
            // Update labels for default (no login)
            lblWelcome.Text = "Welcome to PropTrack!";

            // Update admin panel
            lblAdminTitle.Text = "Admin Access";
            lblAdminDesc.Text = "System administration (Admin only)";
            btnAdminAccess.Text = "Admin Login";

            // Update agent panel
            lblAgentTitle.Text = "Agent Access";
            lblAgentDesc.Text = "Agent portal (Agents only)";
            btnAgentAccess.Text = "Agent Login";

            // Update user panel
            lblUserTitle.Text = "User Access";
            lblUserDesc.Text = "User portal and property browsing";
            btnUserAccess.Text = "User Login";

            // Hide logout button
            btnLogout.Visible = false;
        }

        private void panelAdminPortal_Click(object sender, EventArgs e)
        {
            if (GlobalData.CurrentUser != null && GlobalData.CurrentUser.Role == User.RoleEnum.Admin)
            {
                // Admin logged in - go to Admin Dashboard (Form29)
                FormManager.NavigateTo<Form29>(this);
            }
            else if (GlobalData.CurrentAgent != null)
            {
                // Agent logged in - go to Admin Dashboard (Form29)
                FormManager.NavigateTo<Form29>(this);
            }
            else
            {
                // No admin logged in - go to Admin Login
                FormManager.NavigateTo<Form24>(this);
            }
        }

        private void panelAgentPortal_Click(object sender, EventArgs e)
        {
            if (GlobalData.CurrentAgent != null)
            {
                // Agent logged in - go to Agent Dashboard (Form19)
                FormManager.NavigateTo<Form19>(this);
            }
            else if (GlobalData.CurrentUser != null)
            {
                // Regular user logged in - go to Agent Login
                FormManager.NavigateTo<Form18>(this);
            }
            else
            {
                // No one logged in - go to Agent Login
                FormManager.NavigateTo<Form18>(this);
            }
        }

        private void panelUserPortal_Click(object sender, EventArgs e)
        {
            if (GlobalData.CurrentAgent != null)
            {
                // Agent logged in - go to Agent Properties (Form20)
                FormManager.NavigateTo<Form20>(this);
            }
            else if (GlobalData.CurrentUser != null)
            {
                // Regular user logged in - go to User Dashboard (Form11)
                FormManager.NavigateTo<Form11>(this);
            }
            else
            {
                // No one logged in - go to User Login
                FormManager.NavigateTo<Form10>(this);
            }
        }

        private void lblSupport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Support: gabriellaurio17@gmail.com\nPhone: 09684922589", "Support Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("PropTrack Real Estate Management System\nVersion 1.0\n© 2024 PropTrack Inc.\n\nA comprehensive solution for real estate professionals.", "About PropTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            try
            {
                // Use GlobalData.Logout() to properly log session to UserSessions table
                GlobalData.Logout();

                MessageBox.Show("You have been logged out successfully.", "Logout Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Update UI to show default options
                UpdateUIForLoginStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during logout: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAdminAccess_Click(object sender, EventArgs e)
        {
            if (GlobalData.CurrentUser != null && GlobalData.CurrentUser.Role == User.RoleEnum.Admin)
            {
                // Admin logged in - go to Admin Dashboard (Form29)
                FormManager.NavigateTo<Form29>(this);
            }
            else if (GlobalData.CurrentAgent != null)
            {
                // Agent logged in - go to Admin Dashboard (Form29)
                FormManager.NavigateTo<Form29>(this);
            }
            else
            {
                // No admin logged in - go to Admin Login
                FormManager.NavigateTo<Form24>(this);
            }
        }

        private void btnAgentAccess_Click(object sender, EventArgs e)
        {
            if (GlobalData.CurrentAgent != null)
            {
                // Agent logged in - go to Agent Dashboard (Form19)
                FormManager.NavigateTo<Form19>(this);
            }
            else if (GlobalData.CurrentUser != null)
            {
                // Regular user logged in - go to Agent Login
                FormManager.NavigateTo<Form18>(this);
            }
            else
            {
                // No one logged in - go to Agent Login
                FormManager.NavigateTo<Form18>(this);
            }
        }

        private void btnUserAccess_Click(object sender, EventArgs e)
        {
            if (GlobalData.CurrentAgent != null)
            {
                // Agent logged in - go to Agent Properties (Form20)
                FormManager.NavigateTo<Form20>(this);
            }
            else if (GlobalData.CurrentUser != null)
            {
                // Check if it's a regular user (not admin)
                if (GlobalData.CurrentUser.Role == User.RoleEnum.Admin)
                {
                    MessageBox.Show("Admins cannot access user dashboard. Please use Admin Dashboard.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Regular user logged in - go to User Dashboard
                FormManager.NavigateTo<Form11>(this);
            }
            else
            {
                // No one logged in - go to User Login
                FormManager.NavigateTo<Form10>(this);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panelPortals_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
