using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using RealEstateSystem;

namespace FinalProjOOP2Increment1._3
{
    public partial class Form37 : Form
    {
        private float zoomLevel = 1.0f;
        private Point panOffset = Point.Empty;
        private bool isDragging = false;
        private Point dragStartPoint = Point.Empty;
        private Image originalImage = null;
        private Point? imageMarkPosition = null;

        // Location to coordinate mapping for Cebu City area
        private static readonly Dictionary<string, PointLatLng> locationCoordinates = new Dictionary<string, PointLatLng>
        {
            // Cebu City locations - more accurate coordinates for actual subdivisions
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
            // Mandaue City locations - more accurate coordinates
            { "Mandaue City", new PointLatLng(10.3490, 123.9270) },
            { "Camella Homes Mandaue", new PointLatLng(10.3580, 123.9380) },
            { "Azienda Cebu", new PointLatLng(10.3520, 123.9320) },
            { "Northfield Residences", new PointLatLng(10.3620, 123.9420) },
            { "Mandaue Heights", new PointLatLng(10.3480, 123.9280) },
            { "Tipolo Heights", new PointLatLng(10.3430, 123.9230) },
            // Consolacion/Liloan locations - more accurate coordinates
            { "Consolacion/Liloan", new PointLatLng(10.3950, 123.9550) },
            { "Maria Luisa Subdivision", new PointLatLng(10.3980, 123.9580) },
            { "San Jose Village", new PointLatLng(10.4020, 123.9620) },
            { "Casili Heights", new PointLatLng(10.3920, 123.9480) },
            // Condominium locations - more accurate coordinates for actual buildings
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
            // Commercial lot locations - more accurate coordinates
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

        public Form37()
        {
            InitializeComponent();
            InitializeMaps();
        }

        private void InitializeMaps()
        {
            // Configure Area Map (Level 1) - Standard view
            mapArea.MapProvider = GoogleMapProvider.Instance;
            mapArea.Position = new PointLatLng(10.3157, 123.8854); // Cebu City center
            mapArea.MinZoom = 2;
            mapArea.MaxZoom = 18;
            mapArea.Zoom = 12;
            mapArea.CanDragMap = true;
            mapArea.DragButton = MouseButtons.Left;

            // Configure Property Map (Level 2) - Hybrid view for maximum visibility
            mapProperty.MapProvider = GoogleHybridMapProvider.Instance;
            mapProperty.Position = new PointLatLng(10.3157, 123.8854); // Cebu City center
            mapProperty.MinZoom = 2;
            mapProperty.MaxZoom = 20;
            mapProperty.Zoom = 18;
            mapProperty.CanDragMap = true;
            mapProperty.DragButton = MouseButtons.Left;
        }

        private void Form37_Load(object? sender, EventArgs e)
        {
            LoadProperties();

            // If a property was selected from previous form, load it
            if (GlobalData.SelectedPropertyId != null)
            {
                // Select the property in combo box
                foreach (var item in cmbProperties.Items)
                {
                    if (item.ToString().StartsWith(GlobalData.SelectedPropertyId.Value + ":"))
                    {
                        cmbProperties.SelectedItem = item;
                        LoadPropertyMap(GlobalData.SelectedPropertyId.Value);
                        break;
                    }
                }
            }
        }

        private void LoadProperties()
        {
            try
            {
                cmbProperties.Items.Clear();

                string query = "SELECT PropertyID, Title FROM Properties";

                // Filter by agent if logged in as agent
                if (GlobalData.CurrentAgent != null)
                {
                    // Get AgentID from PersonID
                    string agentIdQuery = "SELECT AgentID FROM Agents WHERE PersonID = ?";
                    var agentIdResult = DatabaseHelper.ExecuteScalar(agentIdQuery,
                        new OleDbParameter("@PersonID", GlobalData.CurrentAgent.PersonId) { OleDbType = OleDbType.Integer });

                    if (agentIdResult != null && agentIdResult != DBNull.Value)
                    {
                        int agentId = Convert.ToInt32(agentIdResult);
                        query += " WHERE AgentID = " + agentId;
                    }
                }

                var dt = DatabaseHelper.ExecuteQuery(query);

                foreach (DataRow row in dt.Rows)
                {
                    cmbProperties.Items.Add($"{row["PropertyID"]}: {row["Title"]}");
                }

                if (cmbProperties.Items.Count > 0)
                {
                    cmbProperties.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading properties: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewMap_Click(object? sender, EventArgs e)
        {
            if (cmbProperties.SelectedItem == null)
            {
                MessageBox.Show("Please select a property first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selected = cmbProperties.SelectedItem.ToString();
            int propertyId = int.Parse(selected.Split(':')[0]);

            LoadPropertyMap(propertyId);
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
                    MessageBox.Show("Property not found.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var row = dt.Rows[0];
                string title = row["Title"].ToString();
                string location = row["Location"].ToString();
                string propertyType = row["PropertyType"].ToString();
                decimal price = Convert.ToDecimal(row["Price"]);

                // Update info label
                lblPropertyInfo.Text = $"{title} - {propertyType} | {location} | Price: ₱{price:N2}";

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
                    MessageBox.Show($"Location '{location}' not found in coordinate mapping. Using default Cebu City coordinates.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Load Level 1 Map (Area)
                LoadAreaMap(coordinates.Lat, coordinates.Lng, location);

                // Level 2 now only displays the property image (no map)
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading property map: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawMarkOnImage(Point markPoint)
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
                int markX = (int)(markPoint.X * zoomLevel) + panOffset.X;
                int markY = (int)(markPoint.Y * zoomLevel) + panOffset.Y;
                g.DrawEllipse(new Pen(Color.Red, 5), markX - 10, markY - 10, 20, 20);
                g.FillEllipse(new SolidBrush(Color.Red), markX - 5, markY - 5, 10, 10);
            }

            picPropertyImage.Image = bmp;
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

        private void LoadPropertyDetailMap(double lat, double lng, string title)
        {
            try
            {
                mapProperty.Overlays.Clear();
                var overlay = new GMapOverlay("Property");

                // Add random offset to place marker randomly within the village area
                Random random = new Random();
                double randomLatOffset = (random.NextDouble() - 0.5) * 0.003; // +/- 0.0015 degrees
                double randomLngOffset = (random.NextDouble() - 0.5) * 0.003; // +/- 0.0015 degrees

                double actualLat = lat + randomLatOffset;
                double actualLng = lng + randomLngOffset;

                // Create marker at random position within village
                var marker = new GMarkerGoogle(new PointLatLng(actualLat, actualLng), GMarkerGoogleType.red);
                marker.ToolTipText = title;
                marker.ToolTipMode = MarkerTooltipMode.Always;

                // Create polygon to show property area around the random marker
                var polygon = new GMapPolygon(new List<PointLatLng>
                {
                    new PointLatLng(actualLat + 0.0008, actualLng + 0.0008),
                    new PointLatLng(actualLat + 0.0008, actualLng - 0.0008),
                    new PointLatLng(actualLat - 0.0008, actualLng - 0.0008),
                    new PointLatLng(actualLat - 0.0008, actualLng + 0.0008)
                }, "Property Area");
                polygon.Fill = new SolidBrush(Color.FromArgb(100, 255, 0, 0));
                polygon.Stroke = new Pen(Color.Red, 3);

                // Add circle around property for additional emphasis
                var circle = new GMapPolygon(new List<PointLatLng>(), "Property Circle");
                for (int i = 0; i <= 360; i += 10)
                {
                    double angle = i * Math.PI / 180;
                    double radius = 0.0015;
                    double circleLat = actualLat + (radius * Math.Cos(angle));
                    double circleLng = actualLng + (radius * Math.Sin(angle) / Math.Cos(actualLat * Math.PI / 180));
                    circle.Points.Add(new PointLatLng(circleLat, circleLng));
                }
                circle.Fill = new SolidBrush(Color.FromArgb(30, 255, 255, 0));
                circle.Stroke = new Pen(Color.Yellow, 2);

                overlay.Markers.Add(marker);
                overlay.Polygons.Add(polygon);
                overlay.Polygons.Add(circle);
                mapProperty.Overlays.Add(overlay);
                mapProperty.Position = new PointLatLng(actualLat, actualLng);
                mapProperty.Zoom = 19; // Maximum zoom for detailed view
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading property detail map: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form25>(this);
        }
    }
}
