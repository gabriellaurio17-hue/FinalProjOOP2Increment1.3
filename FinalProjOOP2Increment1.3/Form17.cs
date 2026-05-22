using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using RealEstateSystem;

namespace FinalProjOOP2Increment1._3
{
    public partial class Form17 : Form
    {
        private int? selectedPropertyId;
        private DataRow? selectedPropertyRow;
        private Dictionary<string, PointLatLng> locationCoordinates;
        private float zoomLevel = 1.0f;
        private Point panOffset = Point.Empty;
        private bool isDragging = false;
        private Point dragStartPoint = Point.Empty;
        private Image originalImage = null;
        private Point? imageMarkPosition = null;

        public Form17()
        {
            InitializeComponent();
            Load += Form17_Load;
            locationCoordinates = InitializeLocationCoordinates();
            InitializeMaps();
        }

        private void Form17_Load(object? sender, EventArgs e)
        {
            LoadProperties();
            ClearPropertyDetails();
            SetupNavigation();
        }

        private void SetupNavigation()
        {
            // Setup navigation click events
            lblHome.Click += (s, e) => FormManager.NavigateTo<Form11>(this);
            lblDashboard.Click += (s, e) => FormManager.NavigateTo<Form16>(this);
            lblProperties.Click += (s, e) => { /* Already on Properties page */ };
            lblExit.Click += (s, e) => FormManager.NavigateTo<Form7>(this);
        }

        private Dictionary<string, PointLatLng> InitializeLocationCoordinates()
        {
            return new Dictionary<string, PointLatLng>
            {
                // Cebu City locations
                { "Cebu City", new PointLatLng(10.3157, 123.8854) },
                { "Beverly Hills (premium)", new PointLatLng(10.3220, 123.8920) },
                { "Maria Luisa Estate Park (exclusive)", new PointLatLng(10.3300, 123.9080) },
                { "Banilad Town Centre Residences", new PointLatLng(10.3330, 123.9120) },
                { "Montebello Villa Residences", new PointLatLng(10.3380, 123.9180) },
                { "Cebu Garden Village", new PointLatLng(10.3345, 123.9080) },
                { "Talamban Estate", new PointLatLng(10.3550, 123.9250) },
                { "Capitol Heights", new PointLatLng(10.3180, 123.8920) },
                { "Mabolo Garden Village", new PointLatLng(10.3220, 123.9050) },
                { "Guadalupe Heights", new PointLatLng(10.3020, 123.8880) },
                { "Tisa Heights", new PointLatLng(10.2880, 123.8680) },
                { "Basak San Nicolas Subdivision", new PointLatLng(10.2780, 123.8580) },
                { "Pardo Subdivision", new PointLatLng(10.2680, 123.8480) },
                // Mandaue City locations
                { "Mandaue City", new PointLatLng(10.3490, 123.9270) },
                { "Camella Homes Mandaue", new PointLatLng(10.3580, 123.9380) },
                { "Azienda Cebu", new PointLatLng(10.3520, 123.9320) },
                { "Northfield Residences", new PointLatLng(10.3620, 123.9420) },
                { "Mandaue Heights", new PointLatLng(10.3480, 123.9280) },
                { "Tipolo Heights", new PointLatLng(10.3430, 123.9230) },
                // Consolacion/Liloan locations
                { "Consolacion/Liloan", new PointLatLng(10.3950, 123.9550) },
                { "Maria Luisa Subdivision", new PointLatLng(10.3980, 123.9580) },
                { "San Jose Village", new PointLatLng(10.4020, 123.9620) },
                { "Casili Heights", new PointLatLng(10.3920, 123.9480) },
                // Condominium locations
                { "Cebu IT Park", new PointLatLng(10.3170, 123.9050) },
                { "The Persimmon", new PointLatLng(10.3175, 123.9060) },
                { "i1 Building", new PointLatLng(10.3180, 123.9070) },
                { "i2 Building", new PointLatLng(10.3185, 123.9080) },
                { "Asiatown IT Park Condos", new PointLatLng(10.3190, 123.9090) },
                { "The Padgett Place", new PointLatLng(10.3195, 123.9100) },
                { "Cebu Business Park", new PointLatLng(10.3180, 123.8950) },
                { "Ayala Center Cebu Condos", new PointLatLng(10.3185, 123.8960) },
                { "Cebu City Residences", new PointLatLng(10.3190, 123.8970) },
                { "The Columns Ayala", new PointLatLng(10.3195, 123.8980) },
                { "The Regency", new PointLatLng(10.3200, 123.8990) },
                { "Grand Residences", new PointLatLng(10.3205, 123.9000) },
                { "Banilad", new PointLatLng(10.3320, 123.9150) },
                { "City Suites", new PointLatLng(10.3325, 123.9160) },
                { "The Alexandria", new PointLatLng(10.3330, 123.9170) },
                { "One Pavillion Place", new PointLatLng(10.3335, 123.9180) },
                { "The Residences at Cebu IT Park", new PointLatLng(10.3340, 123.9190) },
                { "Mabolo", new PointLatLng(10.3220, 123.9050) },
                { "Horizon Residences", new PointLatLng(10.3225, 123.9060) },
                { "City Center Condominiums", new PointLatLng(10.3230, 123.9070) },
                { "The St. Patrick", new PointLatLng(10.3235, 123.9080) },
                { "Mactan", new PointLatLng(10.3000, 123.9700) },
                { "Shangri-La's Mactan Resort & Spa Residences", new PointLatLng(10.2890, 123.9790) },
                { "Mactan Newtown Condos", new PointLatLng(10.2940, 123.9740) },
                { "Bluewater Resorts", new PointLatLng(10.2840, 123.9840) },
                // Commercial lot locations
                { "Mandaue", new PointLatLng(10.3490, 123.9270) },
                { "North Reclamation Area (NRA) industrial lots", new PointLatLng(10.3540, 123.9340) },
                { "Pacific Mall commercial zone", new PointLatLng(10.3490, 123.9290) },
                { "Mandaue reclamation area", new PointLatLng(10.3470, 123.9270) },
                { "Mactan Island", new PointLatLng(10.3000, 123.9700) },
                { "Mactan Export Zone (MEZ) lots", new PointLatLng(10.3040, 123.9740) },
                { "Shangri-La commercial areas", new PointLatLng(10.2890, 123.9790) },
                { "Mactan Newtown commercial zones", new PointLatLng(10.2940, 123.9740) },
                { "SRP", new PointLatLng(10.2790, 123.8790) },
                { "SRP commercial waterfront lots", new PointLatLng(10.2840, 123.8840) },
                { "SM Seaside City commercial zones", new PointLatLng(10.2890, 123.8890) },
                { "Il Corso commercial lots", new PointLatLng(10.2940, 123.8940) },
                { "Downtown Cebu", new PointLatLng(10.3150, 123.8850) },
                { "Colon Street commercial lots", new PointLatLng(10.3090, 123.8790) },
                { "Magellan's Cross area", new PointLatLng(10.3140, 123.8840) },
                { "Fuente Osmena Circle commercial zones", new PointLatLng(10.3190, 123.8890) }
            };
        }

        private void InitializeMaps()
        {
            // Configure Area Map (Level 1)
            mapArea.MapProvider = GoogleMapProvider.Instance;
            mapArea.Position = new PointLatLng(10.3157, 123.8854); // Cebu City center
            mapArea.MinZoom = 2;
            mapArea.MaxZoom = 18;
            mapArea.Zoom = 12;
            mapArea.CanDragMap = true;
            mapArea.DragButton = MouseButtons.Left;
        }

        private void LoadProperties()
        {
            try
            {
                // DATABASE VERSION - Load from database (Access SQL requires parentheses for multiple JOINs)
                string query = @"
                    SELECT p.PropertyID, p.Title, p.PropertyType, p.Location, p.Price, p.Status, p.AgentID, p.Description, p.Bedrooms, p.Bathrooms, p.FloorArea,
                           p2.FullName as AgentName, p2.ContactNo, p2.Email
                    FROM (Properties p
                    LEFT JOIN Agents a ON p.AgentID = a.AgentID)
                    LEFT JOIN Persons p2 ON a.PersonID = p2.PersonID";

                var dt = DatabaseHelper.ExecuteQuery(query);
                dataGridViewProperties.DataSource = dt;

                dataGridViewProperties.Columns["PropertyID"].HeaderText = "ID";
                dataGridViewProperties.Columns["Title"].HeaderText = "Title";
                dataGridViewProperties.Columns["PropertyType"].HeaderText = "Type";
                dataGridViewProperties.Columns["Location"].HeaderText = "Location";
                dataGridViewProperties.Columns["Price"].HeaderText = "Price";
                dataGridViewProperties.Columns["Status"].HeaderText = "Status";
                dataGridViewProperties.Columns["AgentID"].Visible = false;
                dataGridViewProperties.Columns["AgentName"].HeaderText = "Agent Name";
                dataGridViewProperties.Columns["ContactNo"].Visible = false;
                dataGridViewProperties.Columns["Email"].Visible = false;
                dataGridViewProperties.Columns["Description"].Visible = false;
                dataGridViewProperties.Columns["Bedrooms"].Visible = false;
                dataGridViewProperties.Columns["Bathrooms"].Visible = false;
                dataGridViewProperties.Columns["FloorArea"].Visible = false;

                // Auto-size columns
                dataGridViewProperties.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading properties: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearPropertyDetails()
        {
            lblPropertyIdValue.Text = "Select a property";
            lblPropertyTitleValue.Text = "Select a property";
            lblPropertyTypeValue.Text = "Select a property";
            lblPropertyLocationValue.Text = "Select a property";
            lblPropertyPriceValue.Text = "Select a property";
            lblPropertyStatusValue.Text = "Select a property";
            lblAgentNameValue.Text = "Select a property";
            lblAgentContactValue.Text = "Select a property";
            btnContactAgent.Enabled = false;
            selectedPropertyId = null;
            selectedPropertyRow = null;
        }

        private void dataGridViewProperties_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && dataGridViewProperties.DataSource is DataTable dt)
                {
                    var row = ((DataRowView)dataGridViewProperties.Rows[e.RowIndex].DataBoundItem).Row;
                    selectedPropertyRow = row;
                    selectedPropertyId = Convert.ToInt32(row["PropertyID"]);
                    DisplayPropertyDetails(row);

                    // Load property map
                    LoadPropertyMap(selectedPropertyId.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error selecting property: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPropertyMap(int propertyId)
        {
            try
            {
                string query = "SELECT * FROM Properties WHERE PropertyID = ?";
                var dt = DatabaseHelper.ExecuteQuery(query,
                    new OleDbParameter("@PropertyID", propertyId) { OleDbType = OleDbType.Integer });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Property not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow row = dt.Rows[0];
                string title = row["Title"]?.ToString() ?? "";
                string propertyType = row["PropertyType"]?.ToString() ?? "";
                string location = row["Location"]?.ToString() ?? "";
                decimal price = row["Price"] != DBNull.Value ? Convert.ToDecimal(row["Price"]) : 0;

                // Load property image
                var imagePath = row["ImagePath"]?.ToString();
                if (!string.IsNullOrWhiteSpace(imagePath))
                {
                    string fullPath = Path.Combine(Application.StartupPath, imagePath);
                    if (File.Exists(fullPath))
                    {
                        originalImage = Image.FromFile(fullPath);
                        zoomLevel = 1.0f;
                        panOffset = Point.Empty;
                        picPropertyImage.SizeMode = PictureBoxSizeMode.Normal;

                        // Load and draw mark position if exists
                        var markX = row["ImageMarkX"];
                        var markY = row["ImageMarkY"];
                        if (markX != DBNull.Value && markY != DBNull.Value)
                        {
                            int mx = Convert.ToInt32(markX);
                            int my = Convert.ToInt32(markY);
                            if (mx >= 0 && my >= 0)
                            {
                                imageMarkPosition = new Point(mx, my);
                                DrawImage();
                            }
                            else
                            {
                                imageMarkPosition = null;
                                DrawImage();
                            }
                        }
                        else
                        {
                            imageMarkPosition = null;
                            DrawImage();
                        }
                    }
                    else
                    {
                        picPropertyImage.Image = null;
                        originalImage = null;
                        imageMarkPosition = null;
                    }
                }
                else
                {
                    picPropertyImage.Image = null;
                    originalImage = null;
                    imageMarkPosition = null;
                }

                // Get coordinates from location mapping
                if (!locationCoordinates.TryGetValue(location, out PointLatLng coordinates))
                {
                    // If location not found in mapping, use default Cebu City coordinates
                    coordinates = new PointLatLng(10.3157, 123.8854);
                }

                // Load Level 1 Map (Area)
                LoadAreaMap(coordinates.Lat, coordinates.Lng, location);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading property map: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAreaMap(double lat, double lng, string areaName)
        {
            try
            {
                mapArea.Overlays.Clear();
                var overlay = new GMapOverlay("Area");

                var marker = new GMarkerGoogle(new PointLatLng(lat, lng), GMarkerGoogleType.red);
                marker.ToolTipText = areaName;
                marker.ToolTipMode = MarkerTooltipMode.Always;

                overlay.Markers.Add(marker);
                mapArea.Overlays.Add(overlay);
                mapArea.Position = new PointLatLng(lat, lng);
                mapArea.Zoom = 12;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading area map: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawImage()
        {
            if (originalImage == null) return;

            Bitmap bmp = new Bitmap(picPropertyImage.Width, picPropertyImage.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                int scaledWidth = (int)(originalImage.Width * zoomLevel);
                int scaledHeight = (int)(originalImage.Height * zoomLevel);

                g.DrawImage(originalImage, panOffset.X, panOffset.Y, scaledWidth, scaledHeight);

                // Draw mark if exists
                if (imageMarkPosition.HasValue)
                {
                    int markX = (int)(imageMarkPosition.Value.X * zoomLevel) + panOffset.X;
                    int markY = (int)(imageMarkPosition.Value.Y * zoomLevel) + panOffset.Y;
                    g.DrawEllipse(new Pen(Color.Red, 5), markX - 10, markY - 10, 20, 20);
                    g.FillEllipse(new SolidBrush(Color.Red), markX - 5, markY - 5, 10, 10);
                }
            }

            picPropertyImage.Image = bmp;
        }

        private void picPropertyImage_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                dragStartPoint = e.Location;
            }
        }

        private void picPropertyImage_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point delta = new Point(e.Location.X - dragStartPoint.X, e.Location.Y - dragStartPoint.Y);
                panOffset = new Point(panOffset.X + delta.X, panOffset.Y + delta.Y);
                dragStartPoint = e.Location;
                DrawImage();
            }
        }

        private void picPropertyImage_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        private void picPropertyImage_MouseWheel(object sender, MouseEventArgs e)
        {
            if (originalImage == null) return;

            float zoomFactor = e.Delta > 0 ? 1.1f : 0.9f;
            float newZoom = zoomLevel * zoomFactor;

            // Limit zoom level
            if (newZoom < 0.5f) newZoom = 0.5f;
            if (newZoom > 5.0f) newZoom = 5.0f;

            // Adjust pan offset to zoom towards mouse position
            float zoomChange = newZoom / zoomLevel;
            int mouseX = e.Location.X - panOffset.X;
            int mouseY = e.Location.Y - panOffset.Y;

            panOffset.X = e.Location.X - (int)(mouseX * zoomChange);
            panOffset.Y = e.Location.Y - (int)(mouseY * zoomChange);

            zoomLevel = newZoom;
            DrawImage();
        }

        private void DisplayPropertyDetails(DataRow row)
        {
            try
            {
                // Update property information
                lblPropertyIdValue.Text = row["PropertyID"]?.ToString() ?? "";
                lblPropertyTitleValue.Text = row["Title"]?.ToString() ?? "";
                lblPropertyTypeValue.Text = row["PropertyType"]?.ToString() ?? "";
                lblPropertyLocationValue.Text = row["Location"]?.ToString() ?? "";
                decimal price = Convert.ToDecimal(row["Price"] ?? 0);
                lblPropertyPriceValue.Text = $"₱{price:N0}";
                lblPropertyStatusValue.Text = row["Status"]?.ToString() ?? "";

                // Display agent information from the joined query
                string agentName = row["AgentName"]?.ToString() ?? "Not assigned";
                string contactNo = row["ContactNo"]?.ToString() ?? "";
                string email = row["Email"]?.ToString() ?? "";

                if (!string.IsNullOrEmpty(agentName) && agentName != "Not assigned")
                {
                    lblAgentNameValue.Text = agentName;
                    lblAgentContactValue.Text = $"{contactNo} | {email}";
                    btnContactAgent.Enabled = true;
                    
                    // Check if property is already sold or rented
                    string status = row["Status"]?.ToString() ?? "";
                    if (status == "Sold" || status == "Rented")
                    {
                        btnBuyProperty.Enabled = false;
                        btnRentProperty.Enabled = false;
                    }
                    else
                    {
                        btnBuyProperty.Enabled = true;
                        btnRentProperty.Enabled = true;
                    }
                }
                else
                {
                    lblAgentNameValue.Text = "Agent not assigned";
                    lblAgentContactValue.Text = "No contact information";
                    btnContactAgent.Enabled = false;
                    btnBuyProperty.Enabled = false;
                    btnRentProperty.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying property details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnContactAgent_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedPropertyRow != null)
                {
                    string agentName = selectedPropertyRow["AgentName"]?.ToString() ?? "Agent";
                    string title = selectedPropertyRow["Title"]?.ToString() ?? "";
                    string location = selectedPropertyRow["Location"]?.ToString() ?? "";
                    decimal price = Convert.ToDecimal(selectedPropertyRow["Price"] ?? 0);
                    int propertyId = Convert.ToInt32(selectedPropertyRow["PropertyID"]);

                    string message = $"Hello {agentName},\n\nI'm interested in the property:\n\n" +
                                   $"Title: {title}\n" +
                                   $"Location: {location}\n" +
                                   $"Price: ₱{price:N0}\n\n" +
                                   $"Please contact me for more information.\n\nThank you!";

                    int agentId = Convert.ToInt32(selectedPropertyRow["AgentID"]);

                    // DATABASE VERSION - Save inquiry to database
                    string query = "INSERT INTO Inquiries (PropertyID, ClientID, AgentID, InquiryDate, Notes, Status) VALUES (?, ?, ?, ?, ?, ?)";
                    DatabaseHelper.ExecuteNonQuery(query,
                        new OleDbParameter("@PropertyID", propertyId) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@ClientID", GlobalData.CurrentUser?.UserId ?? 1) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@InquiryDate", DateTime.Now) { OleDbType = OleDbType.Date },
                        new OleDbParameter("@Notes", message) { OleDbType = OleDbType.LongVarWChar },
                        new OleDbParameter("@Status", "New") { OleDbType = OleDbType.VarChar });

                    // Get the newly inserted InquiryID
                    string getInquiryIdQuery = "SELECT MAX(InquiryID) FROM Inquiries WHERE PropertyID = ? AND ClientID = ? AND AgentID = ?";
                    var inquiryIdResult = DatabaseHelper.ExecuteScalar(getInquiryIdQuery,
                        new OleDbParameter("@PropertyID", propertyId) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@ClientID", GlobalData.CurrentUser?.UserId ?? 1) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer });

                    if (inquiryIdResult != null && inquiryIdResult != DBNull.Value)
                    {
                        int inquiryId = Convert.ToInt32(inquiryIdResult);

                        // Insert into Messages table
                        string messageQuery = "INSERT INTO Messages (InquiryID, SenderID, ReceiverID, SenderRole, ReceiverRole, MessageText, MessageDate, IsRead) VALUES (?, ?, ?, ?, ?, ?, ?, ?)";
                        DatabaseHelper.ExecuteNonQuery(messageQuery,
                            new OleDbParameter("@InquiryID", inquiryId) { OleDbType = OleDbType.Integer },
                            new OleDbParameter("@SenderID", GlobalData.CurrentUser?.UserId ?? 1) { OleDbType = OleDbType.Integer },
                            new OleDbParameter("@ReceiverID", agentId) { OleDbType = OleDbType.Integer },
                            new OleDbParameter("@SenderRole", "Client") { OleDbType = OleDbType.VarChar },
                            new OleDbParameter("@ReceiverRole", "Agent") { OleDbType = OleDbType.VarChar },
                            new OleDbParameter("@MessageText", message) { OleDbType = OleDbType.LongVarWChar },
                            new OleDbParameter("@MessageDate", DateTime.Now) { OleDbType = OleDbType.Date },
                            new OleDbParameter("@IsRead", false) { OleDbType = OleDbType.Boolean });
                    }

                    MessageBox.Show($"Message sent to {agentName}!\n\n{message}",
                                  "Contact Agent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Please select a property first.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error contacting agent: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {
            // Optional: Add custom painting if needed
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

        private void btnBuyProperty_Click(object? sender, EventArgs e)
        {
            ProcessPropertyTransaction("Buy");
        }

        private void btnRentProperty_Click(object? sender, EventArgs e)
        {
            ProcessPropertyTransaction("Rent");
        }

        private void ProcessPropertyTransaction(string transactionType)
        {
            try
            {
                if (selectedPropertyRow == null)
                {
                    MessageBox.Show("Please select a property first.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string title = selectedPropertyRow["Title"]?.ToString() ?? "";
                decimal price = Convert.ToDecimal(selectedPropertyRow["Price"] ?? 0);
                int propertyId = Convert.ToInt32(selectedPropertyRow["PropertyID"]);
                int agentId = Convert.ToInt32(selectedPropertyRow["AgentID"]);

                var result = MessageBox.Show(
                    $"Are you sure you want to {transactionType.ToLower()} this property?\n\n" +
                    $"Title: {title}\n" +
                    $"Price: ₱{price:N0}\n\n" +
                    $"This will record you as a client for this property.",
                    $"Confirm {transactionType}",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int userId = GlobalData.CurrentUser?.UserId ?? 1;

                    // Insert into Clients table (using correct schema)
                    string clientQuery = "INSERT INTO Clients (PersonID, ClientType, BudgetRange, PreferredLocation) VALUES (?, ?, ?, ?)";
                    DatabaseHelper.ExecuteNonQuery(clientQuery,
                        new OleDbParameter("@PersonID", userId) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@ClientType", transactionType) { OleDbType = OleDbType.VarChar },
                        new OleDbParameter("@BudgetRange", price) { OleDbType = OleDbType.Currency },
                        new OleDbParameter("@PreferredLocation", selectedPropertyRow["Location"]?.ToString() ?? "") { OleDbType = OleDbType.VarChar });

                    // Get the newly created ClientID
                    string getClientIdQuery = "SELECT MAX(ClientID) FROM Clients WHERE PersonID = ?";
                    var clientIdResult = DatabaseHelper.ExecuteScalar(getClientIdQuery,
                        new OleDbParameter("@PersonID", userId) { OleDbType = OleDbType.Integer });

                    if (clientIdResult == null || clientIdResult == DBNull.Value)
                    {
                        MessageBox.Show("Failed to create client record.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int clientId = Convert.ToInt32(clientIdResult);

                    // Update property status
                    string newStatus = transactionType == "Buy" ? "Sold" : "Rented";
                    string updatePropertyQuery = "UPDATE Properties SET Status = ? WHERE PropertyID = ?";
                    DatabaseHelper.ExecuteNonQuery(updatePropertyQuery,
                        new OleDbParameter("@Status", newStatus) { OleDbType = OleDbType.VarChar },
                        new OleDbParameter("@PropertyID", propertyId) { OleDbType = OleDbType.Integer });

                    // Insert into Transactions table (using ClientID from Clients table)
                    string transactionQuery = "INSERT INTO Transactions (PropertyID, ClientID, AgentID, DealType, Amount, TransactionDate, Status) VALUES (?, ?, ?, ?, ?, ?, ?)";
                    DatabaseHelper.ExecuteNonQuery(transactionQuery,
                        new OleDbParameter("@PropertyID", propertyId) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@ClientID", clientId) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@DealType", transactionType) { OleDbType = OleDbType.VarChar },
                        new OleDbParameter("@Amount", price) { OleDbType = OleDbType.Currency },
                        new OleDbParameter("@TransactionDate", DateTime.Now) { OleDbType = OleDbType.Date },
                        new OleDbParameter("@Status", "Completed") { OleDbType = OleDbType.VarChar });

                    MessageBox.Show(
                        $"Congratulations! You have successfully {transactionType.ToLower()}ed the property.\n\n" +
                        $"You are now recorded as a client for this property.",
                        $"{transactionType} Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Refresh the property list
                    LoadProperties();
                    ClearPropertyDetails();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing {transactionType.ToLower()}: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
