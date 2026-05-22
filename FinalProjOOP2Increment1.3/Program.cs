using System;
using System.Collections.Generic;
using System.Windows.Forms;
using RealEstateSystem;

namespace FinalProjOOP2Increment1._3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Initialize the PropertyManager with sample data
            InitializeSampleData();

            Application.Run(new Form7());
        }

        private static void InitializeSampleData()
        {
            // Ensure GlobalData is initialized (InitializeSampleData may be called multiple times)
            GlobalData.PropertyManager ??= new RealEstateSystem.PropertyManager();
            GlobalData.Users ??= new List<RealEstateSystem.User>();

            // Create sample agents only if none exist
            if (GlobalData.PropertyManager.Agents.Count == 0)
            {
                Agent agent1 = new Agent(1, "Maria Santos", "09171234567", "maria@realty.com");
                Agent agent2 = new Agent(2, "John Reyes", "09182345678", "john@realty.com");
                Agent agent3 = new Agent(3, "Ana Cruz", "09193456789", "ana@realty.com");

                GlobalData.PropertyManager.AddAgent(agent1);
                GlobalData.PropertyManager.AddAgent(agent2);
                GlobalData.PropertyManager.AddAgent(agent3);

                // Create sample properties
                HouseAndLot house1 = new HouseAndLot(1, "Villa Santos", "Cebu City", 4500000m,
                    agent1.PersonId, 4, 3, 250.0);
                Condominium condo1 = new Condominium(2, "Modern Condo", "Makati City", 3200000m,
                    agent2.PersonId, "302", 3, 65.0);
                CommercialLot lot1 = new CommercialLot(3, "Beach House", "Boracay", 8750000m,
                    agent3.PersonId, 500.0, "Commercial B");

                GlobalData.PropertyManager.AddProperty(house1);
                GlobalData.PropertyManager.AddProperty(condo1);
                GlobalData.PropertyManager.AddProperty(lot1);
            }

            // Ensure sample users exist
            if (GlobalData.Users.Count == 0)
            {
                GlobalData.Users.Add(new RealEstateSystem.User(1, "admin", "admin123", RealEstateSystem.User.RoleEnum.Admin));
                GlobalData.Users.Add(new RealEstateSystem.User(2, "agent1", "agent123", RealEstateSystem.User.RoleEnum.Agent));
                GlobalData.Users.Add(new RealEstateSystem.User(3, "agent2", "agent123", RealEstateSystem.User.RoleEnum.Agent));
            }
        }
    }

    // Global data class to share data across forms (always initialized)
    public static class GlobalData
    {
        // Initialized so the app works even if user navigates to admin pages first
        public static RealEstateSystem.PropertyManager PropertyManager { get; set; } = new RealEstateSystem.PropertyManager();
        public static List<RealEstateSystem.User> Users { get; set; } = new List<RealEstateSystem.User>();
        public static RealEstateSystem.User? CurrentUser { get; set; }
        public static RealEstateSystem.Agent? CurrentAgent { get; set; }
        public static int? SelectedPropertyId { get; set; }

        // Logout method to clear session
        public static void Logout()
        {
            SessionHelper.LogLogout();
            CurrentUser = null;
            CurrentAgent = null;
        }
    }
}