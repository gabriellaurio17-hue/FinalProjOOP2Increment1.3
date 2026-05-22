namespace FinalProjOOP2Increment1._3
{
    partial class Form25
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelMain = new Panel();
            panelPropertyList = new Panel();
            lblPropertyList = new Label();
            dataGridViewProperties = new DataGridView();
            panelPropertyForm = new Panel();
            lblTitle = new Label();
            lblPropertyName = new Label();
            txtPropertyName = new TextBox();
            lblPropertyType = new Label();
            cmbPropertyType = new ComboBox();
            lblLocation = new Label();
            cmbLocation = new ComboBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblAgent = new Label();
            cmbAgent = new ComboBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblBedrooms = new Label();
            txtBedrooms = new TextBox();
            lblBathrooms = new Label();
            txtBathrooms = new TextBox();
            lblFloorArea = new Label();
            txtFloorArea = new TextBox();
            lblPropertyImage = new Label();
            picPropertyImage = new PictureBox();
            btnUploadImage = new Button();
            btnAddProperty = new Button();
            btnClear = new Button();
            btnViewMap = new Button();
            panelNavigation = new Panel();
            label2 = new Label();
            label1 = new Label();
            lblLogo = new Label();
            lblDashboard = new Label();
            lblPropertyManagement = new Label();
            lblAgentManagement = new Label();
            lblReports = new Label();
            lblUserManagement = new Label();
            lblExit = new Label();
            panelContent = new Panel();
            panelActions = new Panel();
            btnRefresh = new Button();
            btnUpdateProperty = new Button();
            btnDeleteProperty = new Button();
            panelMain.SuspendLayout();
            panelPropertyList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProperties).BeginInit();
            panelPropertyForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPropertyImage).BeginInit();
            panelNavigation.SuspendLayout();
            panelContent.SuspendLayout();
            panelActions.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.Controls.Add(panelPropertyList);
            panelMain.Controls.Add(panelPropertyForm);
            panelMain.Controls.Add(panelNavigation);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Margin = new Padding(3, 4, 3, 4);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(46, 53, 46, 53);
            panelMain.Size = new Size(1200, 700);
            panelMain.TabIndex = 0;
            // 
            // panelPropertyList
            // 
            panelPropertyList.BackColor = Color.FromArgb(255, 255, 255);
            panelPropertyList.Controls.Add(lblPropertyList);
            panelPropertyList.Controls.Add(dataGridViewProperties);
            panelPropertyList.Location = new Point(46, 438);
            panelPropertyList.Margin = new Padding(3, 4, 3, 4);
            panelPropertyList.Name = "panelPropertyList";
            panelPropertyList.Size = new Size(1111, 250);
            panelPropertyList.TabIndex = 1;
            // 
            // lblPropertyList
            // 
            lblPropertyList.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyList.ForeColor = Color.FromArgb(123, 63, 0);
            lblPropertyList.Location = new Point(23, 13);
            lblPropertyList.Name = "lblPropertyList";
            lblPropertyList.Size = new Size(229, 40);
            lblPropertyList.TabIndex = 0;
            lblPropertyList.Text = "Property List";
            // 
            // dataGridViewProperties
            // 
            dataGridViewProperties.AllowUserToOrderColumns = true;
            dataGridViewProperties.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewProperties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewProperties.BackgroundColor = Color.FromArgb(255, 255, 255);
            dataGridViewProperties.BorderStyle = BorderStyle.None;
            dataGridViewProperties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewProperties.Location = new Point(23, 50);
            dataGridViewProperties.Margin = new Padding(3, 4, 3, 4);
            dataGridViewProperties.Name = "dataGridViewProperties";
            dataGridViewProperties.RowHeadersWidth = 51;
            dataGridViewProperties.RowTemplate.Height = 25;
            dataGridViewProperties.Size = new Size(1065, 184);
            dataGridViewProperties.TabIndex = 1;
            dataGridViewProperties.CellContentClick += dataGridViewProperties_CellContentClick;
            // 
            // panelPropertyForm
            // 
            panelPropertyForm.BackColor = Color.FromArgb(255, 255, 255);
            panelPropertyForm.Controls.Add(lblTitle);
            panelPropertyForm.Controls.Add(lblPropertyName);
            panelPropertyForm.Controls.Add(txtPropertyName);
            panelPropertyForm.Controls.Add(lblPropertyType);
            panelPropertyForm.Controls.Add(cmbPropertyType);
            panelPropertyForm.Controls.Add(lblLocation);
            panelPropertyForm.Controls.Add(cmbLocation);
            panelPropertyForm.Controls.Add(lblPrice);
            panelPropertyForm.Controls.Add(txtPrice);
            panelPropertyForm.Controls.Add(lblAgent);
            panelPropertyForm.Controls.Add(cmbAgent);
            panelPropertyForm.Controls.Add(lblDescription);
            panelPropertyForm.Controls.Add(txtDescription);
            panelPropertyForm.Controls.Add(lblBedrooms);
            panelPropertyForm.Controls.Add(txtBedrooms);
            panelPropertyForm.Controls.Add(lblBathrooms);
            panelPropertyForm.Controls.Add(txtBathrooms);
            panelPropertyForm.Controls.Add(lblFloorArea);
            panelPropertyForm.Controls.Add(txtFloorArea);
            panelPropertyForm.Controls.Add(lblPropertyImage);
            panelPropertyForm.Controls.Add(picPropertyImage);
            panelPropertyForm.Controls.Add(btnUploadImage);
            panelPropertyForm.Controls.Add(btnAddProperty);
            panelPropertyForm.Controls.Add(btnClear);
            panelPropertyForm.Controls.Add(btnViewMap);
            panelPropertyForm.Location = new Point(46, 110);
            panelPropertyForm.Margin = new Padding(3, 4, 3, 4);
            panelPropertyForm.Name = "panelPropertyForm";
            panelPropertyForm.Size = new Size(1108, 337);
            panelPropertyForm.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblTitle.Location = new Point(3, 1);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(366, 53);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Property Management";
            // 
            // lblPropertyName
            // 
            lblPropertyName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyName.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyName.Location = new Point(23, 67);
            lblPropertyName.Name = "lblPropertyName";
            lblPropertyName.Size = new Size(137, 40);
            lblPropertyName.TabIndex = 1;
            lblPropertyName.Text = "Property Name:";
            // 
            // txtPropertyName
            // 
            txtPropertyName.BorderStyle = BorderStyle.FixedSingle;
            txtPropertyName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPropertyName.Location = new Point(166, 58);
            txtPropertyName.Margin = new Padding(3, 4, 3, 4);
            txtPropertyName.Name = "txtPropertyName";
            txtPropertyName.PlaceholderText = "Enter property name";
            txtPropertyName.Size = new Size(228, 34);
            txtPropertyName.TabIndex = 2;
            // 
            // lblPropertyType
            // 
            lblPropertyType.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyType.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyType.Location = new Point(434, 58);
            lblPropertyType.Name = "lblPropertyType";
            lblPropertyType.Size = new Size(114, 40);
            lblPropertyType.TabIndex = 3;
            lblPropertyType.Text = "Type:";
            // 
            // cmbPropertyType
            // 
            cmbPropertyType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPropertyType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbPropertyType.FormattingEnabled = true;
            cmbPropertyType.Items.AddRange(new object[] { "HouseAndLot", "Condominium", "CommercialLot" });
            cmbPropertyType.Location = new Point(560, 50);
            cmbPropertyType.Margin = new Padding(3, 4, 3, 4);
            cmbPropertyType.Name = "cmbPropertyType";
            cmbPropertyType.Size = new Size(171, 36);
            cmbPropertyType.TabIndex = 4;
            cmbPropertyType.SelectedIndexChanged += cmbPropertyType_SelectedIndexChanged;
            // 
            // lblLocation
            // 
            lblLocation.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLocation.ForeColor = Color.FromArgb(44, 62, 107);
            lblLocation.Location = new Point(23, 103);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(137, 40);
            lblLocation.TabIndex = 5;
            lblLocation.Text = "Location:";
            // 
            // cmbLocation
            // 
            cmbLocation.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLocation.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbLocation.FormattingEnabled = true;
            cmbLocation.Location = new Point(166, 96);
            cmbLocation.Margin = new Padding(3, 4, 3, 4);
            cmbLocation.Name = "cmbLocation";
            cmbLocation.Size = new Size(228, 36);
            cmbLocation.TabIndex = 6;
            // 
            // lblPrice
            // 
            lblPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrice.ForeColor = Color.FromArgb(44, 62, 107);
            lblPrice.Location = new Point(434, 98);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(114, 40);
            lblPrice.TabIndex = 7;
            lblPrice.Text = "Price:";
            // 
            // txtPrice
            // 
            txtPrice.BorderStyle = BorderStyle.FixedSingle;
            txtPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrice.Location = new Point(560, 91);
            txtPrice.Margin = new Padding(3, 4, 3, 4);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "Enter property price";
            txtPrice.Size = new Size(171, 34);
            txtPrice.TabIndex = 8;
            // 
            // lblAgent
            // 
            lblAgent.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgent.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgent.Location = new Point(23, 143);
            lblAgent.Name = "lblAgent";
            lblAgent.Size = new Size(137, 40);
            lblAgent.TabIndex = 9;
            lblAgent.Text = "Assigned Agent:";
            // 
            // cmbAgent
            // 
            cmbAgent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAgent.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbAgent.FormattingEnabled = true;
            cmbAgent.Location = new Point(166, 135);
            cmbAgent.Margin = new Padding(3, 4, 3, 4);
            cmbAgent.Name = "cmbAgent";
            cmbAgent.Size = new Size(228, 36);
            cmbAgent.TabIndex = 10;
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.FromArgb(44, 62, 107);
            lblDescription.Location = new Point(434, 131);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(114, 40);
            lblDescription.TabIndex = 11;
            lblDescription.Text = "Description:";
            // 
            // txtDescription
            // 
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescription.Location = new Point(560, 136);
            txtDescription.Margin = new Padding(3, 4, 3, 4);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Enter property description";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(171, 53);
            txtDescription.TabIndex = 12;
            // 
            // lblBedrooms
            // 
            lblBedrooms.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBedrooms.ForeColor = Color.FromArgb(44, 62, 107);
            lblBedrooms.Location = new Point(23, 183);
            lblBedrooms.Name = "lblBedrooms";
            lblBedrooms.Size = new Size(137, 40);
            lblBedrooms.TabIndex = 13;
            lblBedrooms.Text = "Bedrooms:";
            // 
            // txtBedrooms
            // 
            txtBedrooms.BorderStyle = BorderStyle.FixedSingle;
            txtBedrooms.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBedrooms.Location = new Point(166, 176);
            txtBedrooms.Margin = new Padding(3, 4, 3, 4);
            txtBedrooms.Name = "txtBedrooms";
            txtBedrooms.PlaceholderText = "0";
            txtBedrooms.Size = new Size(100, 34);
            txtBedrooms.TabIndex = 14;
            // 
            // lblBathrooms
            // 
            lblBathrooms.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBathrooms.ForeColor = Color.FromArgb(44, 62, 107);
            lblBathrooms.Location = new Point(434, 193);
            lblBathrooms.Name = "lblBathrooms";
            lblBathrooms.Size = new Size(137, 40);
            lblBathrooms.TabIndex = 15;
            lblBathrooms.Text = "Bathrooms:";
            // 
            // txtBathrooms
            // 
            txtBathrooms.BorderStyle = BorderStyle.FixedSingle;
            txtBathrooms.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBathrooms.Location = new Point(577, 189);
            txtBathrooms.Margin = new Padding(3, 4, 3, 4);
            txtBathrooms.Name = "txtBathrooms";
            txtBathrooms.PlaceholderText = "0";
            txtBathrooms.Size = new Size(100, 34);
            txtBathrooms.TabIndex = 16;
            // 
            // lblFloorArea
            // 
            lblFloorArea.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFloorArea.ForeColor = Color.FromArgb(44, 62, 107);
            lblFloorArea.Location = new Point(434, 233);
            lblFloorArea.Name = "lblFloorArea";
            lblFloorArea.Size = new Size(137, 40);
            lblFloorArea.TabIndex = 17;
            lblFloorArea.Text = "Floor Area:";
            // 
            // txtFloorArea
            // 
            txtFloorArea.BorderStyle = BorderStyle.FixedSingle;
            txtFloorArea.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFloorArea.Location = new Point(577, 231);
            txtFloorArea.Margin = new Padding(3, 4, 3, 4);
            txtFloorArea.Name = "txtFloorArea";
            txtFloorArea.PlaceholderText = "0";
            txtFloorArea.Size = new Size(100, 34);
            txtFloorArea.TabIndex = 18;
            // 
            // lblPropertyImage
            // 
            lblPropertyImage.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyImage.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyImage.Location = new Point(710, 233);
            lblPropertyImage.Name = "lblPropertyImage";
            lblPropertyImage.Size = new Size(137, 40);
            lblPropertyImage.TabIndex = 19;
            lblPropertyImage.Text = "Property Image:";
            // 
            // picPropertyImage
            // 
            picPropertyImage.BorderStyle = BorderStyle.FixedSingle;
            picPropertyImage.Location = new Point(809, 22);
            picPropertyImage.Name = "picPropertyImage";
            picPropertyImage.Size = new Size(279, 243);
            picPropertyImage.SizeMode = PictureBoxSizeMode.StretchImage;
            picPropertyImage.TabIndex = 20;
            picPropertyImage.TabStop = false;
            picPropertyImage.Click += picPropertyImage_Click;
            picPropertyImage.MouseDown += picPropertyImage_MouseDown;
            picPropertyImage.MouseMove += picPropertyImage_MouseMove;
            picPropertyImage.MouseUp += picPropertyImage_MouseUp;
            picPropertyImage.MouseWheel += picPropertyImage_MouseWheel;
            // 
            // btnUploadImage
            // 
            btnUploadImage.BackColor = Color.FromArgb(44, 62, 107);
            btnUploadImage.FlatStyle = FlatStyle.Flat;
            btnUploadImage.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUploadImage.ForeColor = Color.White;
            btnUploadImage.Location = new Point(853, 271);
            btnUploadImage.Name = "btnUploadImage";
            btnUploadImage.Size = new Size(200, 30);
            btnUploadImage.TabIndex = 21;
            btnUploadImage.Text = "Upload Image";
            btnUploadImage.UseVisualStyleBackColor = false;
            btnUploadImage.Click += btnUploadImage_Click;
            // 
            // btnAddProperty
            // 
            btnAddProperty.BackColor = Color.FromArgb(123, 63, 0);
            btnAddProperty.FlatStyle = FlatStyle.Flat;
            btnAddProperty.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddProperty.ForeColor = Color.White;
            btnAddProperty.Location = new Point(23, 267);
            btnAddProperty.Margin = new Padding(3, 4, 3, 4);
            btnAddProperty.Name = "btnAddProperty";
            btnAddProperty.Size = new Size(160, 53);
            btnAddProperty.TabIndex = 11;
            btnAddProperty.Text = "Add Property";
            btnAddProperty.UseVisualStyleBackColor = false;
            btnAddProperty.Click += btnAddProperty_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Transparent;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(123, 63, 0);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.FromArgb(123, 63, 0);
            btnClear.Location = new Point(189, 267);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(160, 53);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnViewMap
            // 
            btnViewMap.BackColor = Color.FromArgb(44, 62, 107);
            btnViewMap.FlatStyle = FlatStyle.Flat;
            btnViewMap.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewMap.ForeColor = Color.White;
            btnViewMap.Location = new Point(355, 267);
            btnViewMap.Margin = new Padding(3, 4, 3, 4);
            btnViewMap.Name = "btnViewMap";
            btnViewMap.Size = new Size(156, 53);
            btnViewMap.TabIndex = 13;
            btnViewMap.Text = "View Map";
            btnViewMap.UseVisualStyleBackColor = false;
            btnViewMap.Click += btnViewMap_Click;
            // 
            // panelNavigation
            // 
            panelNavigation.BackColor = Color.FromArgb(255, 255, 255);
            panelNavigation.Controls.Add(label2);
            panelNavigation.Controls.Add(label1);
            panelNavigation.Controls.Add(lblLogo);
            panelNavigation.Controls.Add(lblDashboard);
            panelNavigation.Controls.Add(lblPropertyManagement);
            panelNavigation.Controls.Add(lblAgentManagement);
            panelNavigation.Controls.Add(lblReports);
            panelNavigation.Controls.Add(lblUserManagement);
            panelNavigation.Controls.Add(lblExit);
            panelNavigation.Location = new Point(0, 0);
            panelNavigation.Margin = new Padding(3, 4, 3, 4);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.Size = new Size(1371, 107);
            panelNavigation.TabIndex = 1;
            // 
            // label2
            // 
            label2.Cursor = Cursors.Hand;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(44, 62, 107);
            label2.Location = new Point(951, 40);
            label2.Name = "label2";
            label2.Size = new Size(126, 27);
            label2.TabIndex = 11;
            label2.Text = "Analytics";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.Cursor = Cursors.Hand;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(44, 62, 107);
            label1.Location = new Point(654, 40);
            label1.Name = "label1";
            label1.Size = new Size(112, 27);
            label1.TabIndex = 9;
            label1.Text = "Client Mgmt";
            label1.Click += label1_Click;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(123, 63, 0);
            lblLogo.Location = new Point(25, 33);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(181, 56);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "PropTrack";
            // 
            // lblDashboard
            // 
            lblDashboard.Cursor = Cursors.Hand;
            lblDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDashboard.ForeColor = Color.FromArgb(44, 62, 107);
            lblDashboard.Location = new Point(203, 40);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(149, 27);
            lblDashboard.TabIndex = 2;
            lblDashboard.Text = "Admin Dashboard";
            lblDashboard.Click += lblDashboard_Click;
            // 
            // lblPropertyManagement
            // 
            lblPropertyManagement.BackColor = Color.FromArgb(245, 240, 230);
            lblPropertyManagement.Cursor = Cursors.Hand;
            lblPropertyManagement.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyManagement.ForeColor = Color.FromArgb(123, 63, 0);
            lblPropertyManagement.Location = new Point(358, 40);
            lblPropertyManagement.Name = "lblPropertyManagement";
            lblPropertyManagement.Size = new Size(160, 27);
            lblPropertyManagement.TabIndex = 3;
            lblPropertyManagement.Text = "Property Mgmt";
            lblPropertyManagement.Click += lblPropertyManagement_Click;
            // 
            // lblAgentManagement
            // 
            lblAgentManagement.Cursor = Cursors.Hand;
            lblAgentManagement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgentManagement.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentManagement.Location = new Point(533, 40);
            lblAgentManagement.Name = "lblAgentManagement";
            lblAgentManagement.Size = new Size(137, 27);
            lblAgentManagement.TabIndex = 4;
            lblAgentManagement.Text = "Agent Mgmt";
            lblAgentManagement.Click += lblAgentManagement_Click;
            // 
            // lblReports
            // 
            lblReports.Cursor = Cursors.Hand;
            lblReports.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReports.ForeColor = Color.FromArgb(44, 62, 107);
            lblReports.Location = new Point(772, 40);
            lblReports.Name = "lblReports";
            lblReports.Size = new Size(71, 27);
            lblReports.TabIndex = 5;
            lblReports.Text = "Reports";
            lblReports.Click += lblReports_Click;
            // 
            // lblUserManagement
            // 
            lblUserManagement.Cursor = Cursors.Hand;
            lblUserManagement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserManagement.ForeColor = Color.FromArgb(44, 62, 107);
            lblUserManagement.Location = new Point(844, 40);
            lblUserManagement.Name = "lblUserManagement";
            lblUserManagement.Size = new Size(126, 27);
            lblUserManagement.TabIndex = 6;
            lblUserManagement.Text = "User Mgmt";
            lblUserManagement.Click += lblUserManagement_Click;
            // 
            // lblExit
            // 
            lblExit.Cursor = Cursors.Hand;
            lblExit.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExit.ForeColor = Color.FromArgb(44, 62, 107);
            lblExit.Location = new Point(1097, 40);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(46, 27);
            lblExit.TabIndex = 7;
            lblExit.Text = "Exit";
            lblExit.Click += lblExit_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(255, 255, 255);
            panelContent.Controls.Add(panelActions);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(46, 53);
            panelContent.Margin = new Padding(3, 4, 3, 4);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1108, 594);
            panelContent.TabIndex = 2;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.FromArgb(250, 247, 240);
            panelActions.Controls.Add(btnRefresh);
            panelActions.Controls.Add(btnUpdateProperty);
            panelActions.Controls.Add(btnDeleteProperty);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 541);
            panelActions.Margin = new Padding(3, 4, 3, 4);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1108, 53);
            panelActions.TabIndex = 2;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(123, 63, 0);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(23, 7);
            btnRefresh.Margin = new Padding(3, 4, 3, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(91, 40);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnUpdateProperty
            // 
            btnUpdateProperty.BackColor = Color.FromArgb(44, 62, 107);
            btnUpdateProperty.Cursor = Cursors.Hand;
            btnUpdateProperty.FlatStyle = FlatStyle.Flat;
            btnUpdateProperty.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateProperty.ForeColor = Color.White;
            btnUpdateProperty.Location = new Point(166, 6);
            btnUpdateProperty.Margin = new Padding(3, 4, 3, 4);
            btnUpdateProperty.Name = "btnUpdateProperty";
            btnUpdateProperty.Size = new Size(137, 40);
            btnUpdateProperty.TabIndex = 1;
            btnUpdateProperty.Text = "Update";
            btnUpdateProperty.UseVisualStyleBackColor = false;
            btnUpdateProperty.Click += btnUpdateProperty_Click;
            // 
            // btnDeleteProperty
            // 
            btnDeleteProperty.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteProperty.Cursor = Cursors.Hand;
            btnDeleteProperty.FlatStyle = FlatStyle.Flat;
            btnDeleteProperty.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteProperty.ForeColor = Color.White;
            btnDeleteProperty.Location = new Point(217, 7);
            btnDeleteProperty.Margin = new Padding(3, 4, 3, 4);
            btnDeleteProperty.Name = "btnDeleteProperty";
            btnDeleteProperty.Size = new Size(91, 40);
            btnDeleteProperty.TabIndex = 2;
            btnDeleteProperty.Text = "Delete";
            btnDeleteProperty.UseVisualStyleBackColor = false;
            btnDeleteProperty.Click += btnDeleteProperty_Click;
            // 
            // Form25
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form25";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Property Management - PropTrack Admin";
            Load += Form25_Load;
            panelMain.ResumeLayout(false);
            panelPropertyList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewProperties).EndInit();
            panelPropertyForm.ResumeLayout(false);
            panelPropertyForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPropertyImage).EndInit();
            panelNavigation.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Panel panelNavigation;
        private Label lblLogo;
        private Label lblDashboard;
        private Label lblPropertyManagement;
        private Label lblAgentManagement;
        private Label lblReports;
        private Label lblUserManagement;
        private Label lblExit;
        private Panel panelContent;
        private Panel panelPropertyForm;
        private Label lblTitle;
        private Label lblPropertyName;
        private TextBox txtPropertyName;
        private Label lblPropertyType;
        private ComboBox cmbPropertyType;
        private Label lblLocation;
        private ComboBox cmbLocation;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblAgent;
        private ComboBox cmbAgent;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblBedrooms;
        private TextBox txtBedrooms;
        private Label lblBathrooms;
        private TextBox txtBathrooms;
        private Label lblFloorArea;
        private TextBox txtFloorArea;
        private Label lblPropertyImage;
        private PictureBox picPropertyImage;
        private Button btnUploadImage;
        private Button btnAddProperty;
        private Button btnClear;
        private Panel panelPropertyList;
        private Label lblPropertyList;
        private DataGridView dataGridViewProperties;
        private Panel panelActions;
        private Button btnRefresh;
        private Button btnUpdateProperty;
        private Button btnDeleteProperty;
        private Button btnViewMap;
        private Label label1;
        private Label label2;
    }
}
