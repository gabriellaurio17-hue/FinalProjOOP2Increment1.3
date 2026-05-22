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
    public partial class Form25 : Form
    {
        private string selectedImagePath = "";
        private Point? imageMarkPosition = null;
        private float zoomLevel = 1.0f;
        private Point panOffset = Point.Empty;
        private bool isDragging = false;
        private Point dragStartPoint = Point.Empty;
        private Image originalImage = null;

        public Form25()
        {
            InitializeComponent();
        }

        private void Form25_Load(object sender, EventArgs e)
        {
            LoadProperties();
            LoadAgents();
        }

        private void LoadProperties()
        {
            try
            {
                string query = "SELECT PropertyID, Title, PropertyType, Location, Price, Status, AgentID, Description, Bedrooms, Bathrooms, FloorArea FROM Properties";
                var dt = DatabaseHelper.ExecuteQuery(query);

                dataGridViewProperties.DataSource = dt;
                dataGridViewProperties.Columns["PropertyID"].HeaderText = "ID";
                dataGridViewProperties.Columns["Title"].HeaderText = "Property Name";
                dataGridViewProperties.Columns["PropertyType"].HeaderText = "Type";
                dataGridViewProperties.Columns["Location"].HeaderText = "Location";
                dataGridViewProperties.Columns["Price"].HeaderText = "Price";
                dataGridViewProperties.Columns["AgentID"].HeaderText = "Agent ID";
                dataGridViewProperties.Columns["Status"].HeaderText = "Status";
                dataGridViewProperties.Columns["Description"].HeaderText = "Description";
                dataGridViewProperties.Columns["Bedrooms"].HeaderText = "Bedrooms";
                dataGridViewProperties.Columns["Bathrooms"].HeaderText = "Bathrooms";
                dataGridViewProperties.Columns["FloorArea"].HeaderText = "Floor Area";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading properties: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAgents()
        {
            try
            {
                string query = @"
                    SELECT a.AgentID, p.FullName
                    FROM Agents a
                    INNER JOIN Persons p ON a.PersonID = p.PersonID";
                var dt = DatabaseHelper.ExecuteQuery(query);

                cmbAgent.DataSource = dt;
                cmbAgent.DisplayMember = "FullName";
                cmbAgent.ValueMember = "AgentID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading agents: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddProperty_Click(object sender, EventArgs e)
        {
            try
            {
                string title = txtPropertyName.Text.Trim();
                string type = cmbPropertyType.SelectedItem?.ToString() ?? "HouseAndLot";
                string locationCategory = cmbLocation.SelectedItem?.ToString() ?? "";
                string description = txtDescription.Text.Trim();
                int bedrooms = int.TryParse(txtBedrooms.Text.Trim(), out int beds) ? beds : 0;
                int bathrooms = int.TryParse(txtBathrooms.Text.Trim(), out int baths) ? baths : 0;
                decimal floorArea = decimal.TryParse(txtFloorArea.Text.Trim(), out decimal area) ? area : 0;

                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(locationCategory) ||
                    !decimal.TryParse(txtPrice.Text, out decimal price))
                {
                    MessageBox.Show("Please enter property name, select location, and valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Auto-assign specific location based on property type and location category
                string specificLocation = PropertyLocationHelper.GetSpecificLocation(type, locationCategory);

                // Handle image upload
                string imagePath = "";
                if (!string.IsNullOrWhiteSpace(selectedImagePath))
                {
                    // Create PropertyImages folder if it doesn't exist
                    string imagesFolder = Path.Combine(Application.StartupPath, "PropertyImages");
                    if (!Directory.Exists(imagesFolder))
                    {
                        Directory.CreateDirectory(imagesFolder);
                    }

                    // Copy image to PropertyImages folder with unique name
                    string fileExtension = Path.GetExtension(selectedImagePath);
                    string uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                    string destinationPath = Path.Combine(imagesFolder, uniqueFileName);
                    File.Copy(selectedImagePath, destinationPath, true);
                    imagePath = $"PropertyImages/{uniqueFileName}";
                }

                // Handle mark coordinates
                int markX = imageMarkPosition.HasValue ? imageMarkPosition.Value.X : -1;
                int markY = imageMarkPosition.HasValue ? imageMarkPosition.Value.Y : -1;

                int agentId = cmbAgent.SelectedIndex >= 0 ? Convert.ToInt32(cmbAgent.SelectedValue) : 1;

                string query = @"
                    INSERT INTO Properties (Title, PropertyType, Location, Price, Status, AgentID, DateListed, Description, Bedrooms, Bathrooms, FloorArea, ImagePath, ImageMarkX, ImageMarkY)
                    VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";
                DatabaseHelper.ExecuteNonQuery(query,
                    new OleDbParameter("@Title", title) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@PropertyType", type) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Location", specificLocation) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Price", price) { OleDbType = OleDbType.Decimal },
                    new OleDbParameter("@Status", "Available") { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@DateListed", DateTime.Now) { OleDbType = OleDbType.Date },
                    new OleDbParameter("@Description", description) { OleDbType = OleDbType.LongVarWChar },
                    new OleDbParameter("@Bedrooms", bedrooms) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@Bathrooms", bathrooms) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@FloorArea", floorArea) { OleDbType = OleDbType.Decimal },
                    new OleDbParameter("@ImagePath", imagePath) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@ImageMarkX", markX) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@ImageMarkY", markY) { OleDbType = OleDbType.Integer });

                MessageBox.Show($"Property added successfully!\nLocation: {specificLocation}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadProperties();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding property: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtPropertyName.Clear();
            cmbLocation.SelectedIndex = -1;
            txtPrice.Clear();
            txtDescription.Clear();
            txtBedrooms.Clear();
            txtBathrooms.Clear();
            txtFloorArea.Clear();
            cmbPropertyType.SelectedIndex = -1;
            cmbAgent.SelectedIndex = -1;
            picPropertyImage.Image = null;
            selectedImagePath = "";
            imageMarkPosition = null;
            zoomLevel = 1.0f;
            panOffset = Point.Empty;
            originalImage = null;
            txtPropertyName.Focus();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProperties();
            LoadAgents();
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
            // Already on this page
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

        private void dataGridViewProperties_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    txtPropertyName.Text = dataGridViewProperties.Rows[e.RowIndex].Cells["Title"].Value?.ToString() ?? "";
                    cmbLocation.Text = dataGridViewProperties.Rows[e.RowIndex].Cells["Location"].Value?.ToString() ?? "";
                    txtPrice.Text = dataGridViewProperties.Rows[e.RowIndex].Cells["Price"].Value?.ToString() ?? "0";
                    txtDescription.Text = dataGridViewProperties.Rows[e.RowIndex].Cells["Description"].Value?.ToString() ?? "";
                    txtBedrooms.Text = dataGridViewProperties.Rows[e.RowIndex].Cells["Bedrooms"].Value?.ToString() ?? "0";
                    txtBathrooms.Text = dataGridViewProperties.Rows[e.RowIndex].Cells["Bathrooms"].Value?.ToString() ?? "0";
                    txtFloorArea.Text = dataGridViewProperties.Rows[e.RowIndex].Cells["FloorArea"].Value?.ToString() ?? "0";
                    cmbPropertyType.SelectedItem = dataGridViewProperties.Rows[e.RowIndex].Cells["PropertyType"].Value?.ToString() ?? "HouseAndLot";
                    cmbAgent.SelectedValue = dataGridViewProperties.Rows[e.RowIndex].Cells["AgentID"].Value;

                    // Load property image
                    var imagePath = dataGridViewProperties.Rows[e.RowIndex].Cells["ImagePath"]?.Value?.ToString();
                    if (!string.IsNullOrWhiteSpace(imagePath))
                    {
                        string fullPath = Path.Combine(Application.StartupPath, imagePath);
                        if (File.Exists(fullPath))
                        {
                            originalImage = Image.FromFile(fullPath);
                            zoomLevel = 1.0f;
                            panOffset = Point.Empty;
                            picPropertyImage.SizeMode = PictureBoxSizeMode.Normal;

                            // Load mark position if exists
                            var markX = dataGridViewProperties.Rows[e.RowIndex].Cells["ImageMarkX"]?.Value;
                            var markY = dataGridViewProperties.Rows[e.RowIndex].Cells["ImageMarkY"]?.Value;
                            if (markX != DBNull.Value && markY != DBNull.Value)
                            {
                                int mx = Convert.ToInt32(markX);
                                int my = Convert.ToInt32(markY);
                                if (mx >= 0 && my >= 0)
                                {
                                    imageMarkPosition = new Point(mx, my);
                                }
                                else
                                {
                                    imageMarkPosition = null;
                                }
                            }
                            else
                            {
                                imageMarkPosition = null;
                            }

                            DrawImage();
                        }
                    }
                    else
                    {
                        picPropertyImage.Image = null;
                        originalImage = null;
                    }
                    selectedImagePath = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading property: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnUpdateProperty_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewProperties.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a property to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string title = txtPropertyName.Text.Trim();
                string locationCategory = cmbLocation.SelectedItem?.ToString() ?? "";
                string type = cmbPropertyType.SelectedItem?.ToString() ?? "HouseAndLot";
                string description = txtDescription.Text.Trim();
                int bedrooms = int.TryParse(txtBedrooms.Text.Trim(), out int beds) ? beds : 0;
                int bathrooms = int.TryParse(txtBathrooms.Text.Trim(), out int baths) ? baths : 0;
                decimal floorArea = decimal.TryParse(txtFloorArea.Text.Trim(), out decimal area) ? area : 0;

                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(locationCategory) ||
                    !decimal.TryParse(txtPrice.Text, out decimal price))
                {
                    MessageBox.Show("Please enter property name, select location, and valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Auto-assign specific location based on property type and location category
                string specificLocation = PropertyLocationHelper.GetSpecificLocation(type, locationCategory);

                // Handle image upload
                string imagePath = "";
                if (!string.IsNullOrWhiteSpace(selectedImagePath))
                {
                    // Create PropertyImages folder if it doesn't exist
                    string imagesFolder = Path.Combine(Application.StartupPath, "PropertyImages");
                    if (!Directory.Exists(imagesFolder))
                    {
                        Directory.CreateDirectory(imagesFolder);
                    }

                    // Copy image to PropertyImages folder with unique name
                    string fileExtension = Path.GetExtension(selectedImagePath);
                    string uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                    string destinationPath = Path.Combine(imagesFolder, uniqueFileName);
                    File.Copy(selectedImagePath, destinationPath, true);
                    imagePath = $"PropertyImages/{uniqueFileName}";
                }
                else
                {
                    // Keep existing image if no new image uploaded
                    var existingImagePath = dataGridViewProperties.SelectedRows[0].Cells["ImagePath"]?.Value?.ToString();
                    imagePath = existingImagePath ?? "";
                }

                // Handle mark coordinates
                int markX = imageMarkPosition.HasValue ? imageMarkPosition.Value.X : -1;
                int markY = imageMarkPosition.HasValue ? imageMarkPosition.Value.Y : -1;

                // If no new mark, keep existing mark
                if (markX == -1 && markY == -1)
                {
                    var existingMarkX = dataGridViewProperties.SelectedRows[0].Cells["ImageMarkX"]?.Value;
                    var existingMarkY = dataGridViewProperties.SelectedRows[0].Cells["ImageMarkY"]?.Value;
                    if (existingMarkX != DBNull.Value && existingMarkY != DBNull.Value)
                    {
                        markX = Convert.ToInt32(existingMarkX);
                        markY = Convert.ToInt32(existingMarkY);
                    }
                }

                int propertyId = Convert.ToInt32(dataGridViewProperties.SelectedRows[0].Cells["PropertyID"].Value);
                int agentId = cmbAgent.SelectedIndex >= 0 ? Convert.ToInt32(cmbAgent.SelectedValue) : 1;

                string query = @"
                    UPDATE Properties
                    SET Title = ?, PropertyType = ?, Location = ?, Price = ?, AgentID = ?, Description = ?, Bedrooms = ?, Bathrooms = ?, FloorArea = ?, ImagePath = ?, ImageMarkX = ?, ImageMarkY = ?
                    WHERE PropertyID = ?";
                DatabaseHelper.ExecuteNonQuery(query,
                    new OleDbParameter("@Title", title) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@PropertyType", type) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Location", specificLocation) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@Price", price) { OleDbType = OleDbType.Decimal },
                    new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@Description", description) { OleDbType = OleDbType.LongVarWChar },
                    new OleDbParameter("@Bedrooms", bedrooms) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@Bathrooms", bathrooms) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@FloorArea", floorArea) { OleDbType = OleDbType.Decimal },
                    new OleDbParameter("@ImagePath", imagePath) { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@ImageMarkX", markX) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@ImageMarkY", markY) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@PropertyID", propertyId) { OleDbType = OleDbType.Integer });

                MessageBox.Show("Property updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadProperties();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating property: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteProperty_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewProperties.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a property to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int propertyId = Convert.ToInt32(dataGridViewProperties.SelectedRows[0].Cells["PropertyID"].Value);

                if (MessageBox.Show("Are you sure you want to delete this property?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string query = "DELETE FROM Properties WHERE PropertyID = ?";
                    DatabaseHelper.ExecuteNonQuery(query, new OleDbParameter("@PropertyID", propertyId) { OleDbType = OleDbType.Integer });

                    MessageBox.Show("Property deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadProperties();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting property: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form32>(this);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form15>(this);
        }

        private void btnViewMap_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form37>(this);
        }

        private void cmbPropertyType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPropertyType.SelectedItem != null)
            {
                string type = cmbPropertyType.SelectedItem?.ToString() ?? "HouseAndLot";
                var locations = PropertyLocationHelper.GetLocationCategories(type);
                
                cmbLocation.Items.Clear();
                foreach (var location in locations)
                {
                    cmbLocation.Items.Add(location);
                }
                
                if (cmbLocation.Items.Count > 0)
                {
                    cmbLocation.SelectedIndex = 0;
                }
            }
        }

        private void btnUploadImage_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Select Property Image";
                openFileDialog.InitialDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = openFileDialog.FileName;
                    originalImage = Image.FromFile(selectedImagePath);
                    zoomLevel = 1.0f;
                    panOffset = Point.Empty;
                    picPropertyImage.SizeMode = PictureBoxSizeMode.Normal;
                    DrawImage();
                    imageMarkPosition = null; // Reset mark when new image is uploaded
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error uploading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void picPropertyImage_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Please upload an image first.", "No Image", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Get click coordinates relative to PictureBox
            MouseEventArgs me = (MouseEventArgs)e;
            Point clickPoint = me.Location;

            // Convert click coordinates to original image coordinates (accounting for zoom and pan)
            int originalX = (int)((clickPoint.X - panOffset.X) / zoomLevel);
            int originalY = (int)((clickPoint.Y - panOffset.Y) / zoomLevel);

            // Store the mark position in original image coordinates
            imageMarkPosition = new Point(originalX, originalY);

            // Redraw the image with the mark
            DrawImage();
        }
    }
}
