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
    public partial class Form16 : Form
    {
        public Form16()
        {
            InitializeComponent();
            Load += Form16_Load;
        }

        private void Form16_Load(object? sender, EventArgs e)
        {
            // Add hover effects for cards
            SetupCardHoverEffects();
            // Setup navigation
            SetupNavigation();
        }

        private void SetupCardHoverEffects()
        {
            // Setup hover effects for all cards
            SetupCardHover(cardMyProperties);
            SetupCardHover(cardStatistics);
            SetupCardHover(cardProfile);
            SetupCardHover(cardMessages);
        }

        private void SetupCardHover(Panel card)
        {
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(240, 240, 240);
            card.MouseLeave += (s, e) => card.BackColor = Color.White;
        }

        private void SetupNavigation()
        {
            // Setup navigation click events
            lblHome.Click += (s, e) => FormManager.NavigateTo<Form11>(this);
            lblDashboard.Click += (s, e) => { /* Already on Dashboard page */ };
            lblProperties.Click += (s, e) => FormManager.NavigateTo<Form17>(this);
            lblExit.Click += (s, e) => FormManager.NavigateTo<Form7>(this);
        }

        private void cardMyProperties_Click(object sender, EventArgs e)
        {
            // Navigate to User Properties (Form17)
            FormManager.NavigateTo<Form17>(this);
        }

        private void cardStatistics_Click(object sender, EventArgs e)
        {
            // Navigate to User Statistics (Form33)
            FormManager.NavigateTo<Form33>(this);
        }

        private void cardProfile_Click(object sender, EventArgs e)
        {
            // Navigate to User Profile (Form34)
            FormManager.NavigateTo<Form34>(this);
        }

        private void cardMessages_Click(object sender, EventArgs e)
        {
            // Navigate to Messages (Form35)
            FormManager.NavigateTo<Form35>(this);
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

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

        private void lblProperties_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form17>(this);
        }
    }
}
