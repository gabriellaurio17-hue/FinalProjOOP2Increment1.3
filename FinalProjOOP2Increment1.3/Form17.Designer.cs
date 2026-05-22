namespace FinalProjOOP2Increment1._3
{
    partial class Form17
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
            panelNavigation = new Panel();
            lblMessages = new Label();
            lblProfile = new Label();
            lblStatistics = new Label();
            lblLogo = new Label();
            lblHome = new Label();
            lblDashboard = new Label();
            lblProperties = new Label();
            lblExit = new Label();
            panelContent = new Panel();
            panelPropertyList = new Panel();
            panelLevel2Map = new Panel();
            lblLevel2Title = new Label();
            picPropertyImage = new PictureBox();
            panelLevel1Map = new Panel();
            lblLevel1Title = new Label();
            mapArea = new GMap.NET.WindowsForms.GMapControl();
            lblPropertyListTitle = new Label();
            dataGridViewProperties = new DataGridView();
            panelPropertyDetails = new Panel();
            lblPropertyDetailsTitle = new Label();
            lblPropertyId = new Label();
            lblPropertyIdValue = new Label();
            lblPropertyTitle = new Label();
            lblPropertyTitleValue = new Label();
            lblPropertyType = new Label();
            lblPropertyTypeValue = new Label();
            lblPropertyLocation = new Label();
            lblPropertyLocationValue = new Label();
            lblPropertyPrice = new Label();
            lblPropertyPriceValue = new Label();
            lblPropertyStatus = new Label();
            lblPropertyStatusValue = new Label();
            lblAgentInfo = new Label();
            lblAgentName = new Label();
            lblAgentNameValue = new Label();
            lblAgentContact = new Label();
            lblAgentContactValue = new Label();
            btnContactAgent = new Button();
            btnBuyProperty = new Button();
            btnRentProperty = new Button();
            panelMain.SuspendLayout();
            panelNavigation.SuspendLayout();
            panelContent.SuspendLayout();
            panelPropertyList.SuspendLayout();
            panelLevel2Map.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPropertyImage).BeginInit();
            panelLevel1Map.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProperties).BeginInit();
            panelPropertyDetails.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(250, 247, 240);
            panelMain.Controls.Add(panelNavigation);
            panelMain.Controls.Add(panelContent);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(40);
            panelMain.Size = new Size(1200, 700);
            panelMain.TabIndex = 0;
            panelMain.Paint += panelMain_Paint;
            // 
            // panelNavigation
            // 
            panelNavigation.BackColor = Color.FromArgb(255, 255, 255);
            panelNavigation.Controls.Add(lblMessages);
            panelNavigation.Controls.Add(lblProfile);
            panelNavigation.Controls.Add(lblStatistics);
            panelNavigation.Controls.Add(lblLogo);
            panelNavigation.Controls.Add(lblHome);
            panelNavigation.Controls.Add(lblDashboard);
            panelNavigation.Controls.Add(lblProperties);
            panelNavigation.Controls.Add(lblExit);
            panelNavigation.Location = new Point(0, 0);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.Size = new Size(1200, 80);
            panelNavigation.TabIndex = 3;
            // 
            // lblMessages
            // 
            lblMessages.BackColor = Color.White;
            lblMessages.Cursor = Cursors.Hand;
            lblMessages.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessages.ForeColor = Color.FromArgb(44, 62, 107);
            lblMessages.Location = new Point(593, 29);
            lblMessages.Name = "lblMessages";
            lblMessages.Size = new Size(100, 20);
            lblMessages.TabIndex = 10;
            lblMessages.Text = "Messages";
            lblMessages.Click += lblMessages_Click;
            // 
            // lblProfile
            // 
            lblProfile.BackColor = Color.White;
            lblProfile.Cursor = Cursors.Hand;
            lblProfile.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProfile.ForeColor = Color.FromArgb(44, 62, 107);
            lblProfile.Location = new Point(518, 30);
            lblProfile.Name = "lblProfile";
            lblProfile.Size = new Size(80, 20);
            lblProfile.TabIndex = 9;
            lblProfile.Text = "Profile";
            lblProfile.Click += lblProfile_Click;
            // 
            // lblStatistics
            // 
            lblStatistics.BackColor = Color.White;
            lblStatistics.Cursor = Cursors.Hand;
            lblStatistics.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatistics.ForeColor = Color.FromArgb(44, 62, 107);
            lblStatistics.Location = new Point(398, 30);
            lblStatistics.Name = "lblStatistics";
            lblStatistics.Size = new Size(114, 20);
            lblStatistics.TabIndex = 8;
            lblStatistics.Text = "My Statistics";
            lblStatistics.Click += lblStatistics_Click;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(123, 63, 0);
            lblLogo.Location = new Point(22, 25);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(158, 42);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "PropTrack";
            // 
            // lblHome
            // 
            lblHome.Cursor = Cursors.Hand;
            lblHome.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHome.ForeColor = Color.FromArgb(44, 62, 107);
            lblHome.Location = new Point(200, 30);
            lblHome.Name = "lblHome";
            lblHome.Size = new Size(70, 20);
            lblHome.TabIndex = 1;
            lblHome.Text = "Home";
            // 
            // lblDashboard
            // 
            lblDashboard.Cursor = Cursors.Hand;
            lblDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDashboard.ForeColor = Color.FromArgb(44, 62, 107);
            lblDashboard.Location = new Point(290, 30);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(130, 20);
            lblDashboard.TabIndex = 2;
            lblDashboard.Text = "Dashboard";
            // 
            // lblProperties
            // 
            lblProperties.BackColor = Color.FromArgb(245, 240, 230);
            lblProperties.Cursor = Cursors.Hand;
            lblProperties.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProperties.ForeColor = Color.SaddleBrown;
            lblProperties.Location = new Point(709, 30);
            lblProperties.Name = "lblProperties";
            lblProperties.Size = new Size(120, 20);
            lblProperties.TabIndex = 3;
            lblProperties.Text = "Properties";
            // 
            // lblExit
            // 
            lblExit.Cursor = Cursors.Hand;
            lblExit.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExit.Location = new Point(845, 30);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(70, 20);
            lblExit.TabIndex = 5;
            lblExit.Text = "Exit";
            lblExit.Click += lblExit_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.Transparent;
            panelContent.Controls.Add(panelPropertyList);
            panelContent.Controls.Add(panelPropertyDetails);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(40, 40);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1120, 620);
            panelContent.TabIndex = 1;
            // 
            // panelPropertyList
            // 
            panelPropertyList.BackColor = Color.FromArgb(255, 255, 255);
            panelPropertyList.Controls.Add(panelLevel2Map);
            panelPropertyList.Controls.Add(panelLevel1Map);
            panelPropertyList.Controls.Add(lblPropertyListTitle);
            panelPropertyList.Controls.Add(dataGridViewProperties);
            panelPropertyList.Location = new Point(0, 36);
            panelPropertyList.Name = "panelPropertyList";
            panelPropertyList.Padding = new Padding(20);
            panelPropertyList.Size = new Size(600, 584);
            panelPropertyList.TabIndex = 0;
            // 
            // panelLevel2Map
            // 
            panelLevel2Map.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelLevel2Map.BackColor = Color.FromArgb(255, 255, 255);
            panelLevel2Map.Controls.Add(lblLevel2Title);
            panelLevel2Map.Controls.Add(picPropertyImage);
            panelLevel2Map.Location = new Point(306, 295);
            panelLevel2Map.Name = "panelLevel2Map";
            panelLevel2Map.Size = new Size(274, 266);
            panelLevel2Map.TabIndex = 6;
            // 
            // lblLevel2Title
            // 
            lblLevel2Title.AutoSize = true;
            lblLevel2Title.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLevel2Title.ForeColor = Color.FromArgb(44, 62, 107);
            lblLevel2Title.Location = new Point(10, 10);
            lblLevel2Title.Name = "lblLevel2Title";
            lblLevel2Title.Size = new Size(221, 28);
            lblLevel2Title.TabIndex = 0;
            lblLevel2Title.Text = "Level 2: Property Map";
            // 
            // picPropertyImage
            // 
            picPropertyImage.BorderStyle = BorderStyle.FixedSingle;
            picPropertyImage.Location = new Point(0, 41);
            picPropertyImage.Name = "picPropertyImage";
            picPropertyImage.Size = new Size(271, 199);
            picPropertyImage.TabIndex = 1;
            picPropertyImage.TabStop = false;
            picPropertyImage.MouseDown += picPropertyImage_MouseDown;
            picPropertyImage.MouseMove += picPropertyImage_MouseMove;
            picPropertyImage.MouseUp += picPropertyImage_MouseUp;
            picPropertyImage.MouseWheel += picPropertyImage_MouseWheel;
            // 
            // panelLevel1Map
            // 
            panelLevel1Map.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelLevel1Map.BackColor = Color.FromArgb(255, 255, 255);
            panelLevel1Map.Controls.Add(lblLevel1Title);
            panelLevel1Map.Controls.Add(mapArea);
            panelLevel1Map.Location = new Point(20, 295);
            panelLevel1Map.Name = "panelLevel1Map";
            panelLevel1Map.Size = new Size(280, 266);
            panelLevel1Map.TabIndex = 5;
            // 
            // lblLevel1Title
            // 
            lblLevel1Title.AutoSize = true;
            lblLevel1Title.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLevel1Title.ForeColor = Color.FromArgb(44, 62, 107);
            lblLevel1Title.Location = new Point(10, 10);
            lblLevel1Title.Name = "lblLevel1Title";
            lblLevel1Title.Size = new Size(182, 28);
            lblLevel1Title.TabIndex = 0;
            lblLevel1Title.Text = "Level 1: Area Map";
            // 
            // mapArea
            // 
            mapArea.Bearing = 0F;
            mapArea.CanDragMap = true;
            mapArea.EmptyTileColor = Color.Navy;
            mapArea.GrayScaleMode = false;
            mapArea.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            mapArea.LevelsKeepInMemory = 5;
            mapArea.Location = new Point(0, 41);
            mapArea.MarkersEnabled = true;
            mapArea.MaxZoom = 2;
            mapArea.MinZoom = 2;
            mapArea.MouseWheelZoomEnabled = true;
            mapArea.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            mapArea.Name = "mapArea";
            mapArea.NegativeMode = false;
            mapArea.PolygonsEnabled = true;
            mapArea.RetryLoadTile = 0;
            mapArea.RoutesEnabled = true;
            mapArea.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            mapArea.SelectedAreaFillColor = Color.FromArgb(33, 65, 105, 225);
            mapArea.ShowTileGridLines = false;
            mapArea.Size = new Size(277, 199);
            mapArea.TabIndex = 1;
            mapArea.Zoom = 0D;
            // 
            // lblPropertyListTitle
            // 
            lblPropertyListTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyListTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblPropertyListTitle.Location = new Point(20, 15);
            lblPropertyListTitle.Name = "lblPropertyListTitle";
            lblPropertyListTitle.Size = new Size(300, 35);
            lblPropertyListTitle.TabIndex = 0;
            lblPropertyListTitle.Text = "Available Properties";
            // 
            // dataGridViewProperties
            // 
            dataGridViewProperties.AllowUserToOrderColumns = true;
            dataGridViewProperties.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewProperties.BackgroundColor = Color.FromArgb(255, 255, 255);
            dataGridViewProperties.BorderStyle = BorderStyle.None;
            dataGridViewProperties.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewProperties.ColumnHeadersHeight = 40;
            dataGridViewProperties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewProperties.Location = new Point(20, 60);
            dataGridViewProperties.Name = "dataGridViewProperties";
            dataGridViewProperties.RowHeadersVisible = false;
            dataGridViewProperties.RowHeadersWidth = 51;
            dataGridViewProperties.RowTemplate.Height = 35;
            dataGridViewProperties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProperties.Size = new Size(560, 219);
            dataGridViewProperties.TabIndex = 1;
            dataGridViewProperties.CellClick += dataGridViewProperties_CellClick;
            // 
            // panelPropertyDetails
            // 
            panelPropertyDetails.BackColor = Color.FromArgb(255, 255, 255);
            panelPropertyDetails.Controls.Add(lblPropertyDetailsTitle);
            panelPropertyDetails.Controls.Add(lblPropertyId);
            panelPropertyDetails.Controls.Add(lblPropertyIdValue);
            panelPropertyDetails.Controls.Add(lblPropertyTitle);
            panelPropertyDetails.Controls.Add(lblPropertyTitleValue);
            panelPropertyDetails.Controls.Add(lblPropertyType);
            panelPropertyDetails.Controls.Add(lblPropertyTypeValue);
            panelPropertyDetails.Controls.Add(lblPropertyLocation);
            panelPropertyDetails.Controls.Add(lblPropertyLocationValue);
            panelPropertyDetails.Controls.Add(lblPropertyPrice);
            panelPropertyDetails.Controls.Add(lblPropertyPriceValue);
            panelPropertyDetails.Controls.Add(lblPropertyStatus);
            panelPropertyDetails.Controls.Add(lblPropertyStatusValue);
            panelPropertyDetails.Controls.Add(lblAgentInfo);
            panelPropertyDetails.Controls.Add(lblAgentName);
            panelPropertyDetails.Controls.Add(lblAgentNameValue);
            panelPropertyDetails.Controls.Add(lblAgentContact);
            panelPropertyDetails.Controls.Add(lblAgentContactValue);
            panelPropertyDetails.Controls.Add(btnContactAgent);
            panelPropertyDetails.Controls.Add(btnBuyProperty);
            panelPropertyDetails.Controls.Add(btnRentProperty);
            panelPropertyDetails.Location = new Point(600, 36);
            panelPropertyDetails.Name = "panelPropertyDetails";
            panelPropertyDetails.Padding = new Padding(20);
            panelPropertyDetails.Size = new Size(520, 584);
            panelPropertyDetails.TabIndex = 1;
            // 
            // lblPropertyDetailsTitle
            // 
            lblPropertyDetailsTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyDetailsTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblPropertyDetailsTitle.Location = new Point(20, 15);
            lblPropertyDetailsTitle.Name = "lblPropertyDetailsTitle";
            lblPropertyDetailsTitle.Size = new Size(300, 41);
            lblPropertyDetailsTitle.TabIndex = 0;
            lblPropertyDetailsTitle.Text = "Property Details";
            // 
            // lblPropertyId
            // 
            lblPropertyId.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyId.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyId.Location = new Point(20, 80);
            lblPropertyId.Name = "lblPropertyId";
            lblPropertyId.Size = new Size(100, 25);
            lblPropertyId.TabIndex = 1;
            lblPropertyId.Text = "Property ID:";
            // 
            // lblPropertyIdValue
            // 
            lblPropertyIdValue.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPropertyIdValue.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyIdValue.Location = new Point(120, 80);
            lblPropertyIdValue.Name = "lblPropertyIdValue";
            lblPropertyIdValue.Size = new Size(200, 25);
            lblPropertyIdValue.TabIndex = 2;
            lblPropertyIdValue.Text = "Select a property";
            // 
            // lblPropertyTitle
            // 
            lblPropertyTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyTitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyTitle.Location = new Point(20, 120);
            lblPropertyTitle.Name = "lblPropertyTitle";
            lblPropertyTitle.Size = new Size(100, 25);
            lblPropertyTitle.TabIndex = 3;
            lblPropertyTitle.Text = "Title:";
            // 
            // lblPropertyTitleValue
            // 
            lblPropertyTitleValue.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPropertyTitleValue.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyTitleValue.Location = new Point(120, 120);
            lblPropertyTitleValue.Name = "lblPropertyTitleValue";
            lblPropertyTitleValue.Size = new Size(350, 25);
            lblPropertyTitleValue.TabIndex = 4;
            lblPropertyTitleValue.Text = "Select a property";
            // 
            // lblPropertyType
            // 
            lblPropertyType.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyType.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyType.Location = new Point(20, 160);
            lblPropertyType.Name = "lblPropertyType";
            lblPropertyType.Size = new Size(100, 25);
            lblPropertyType.TabIndex = 5;
            lblPropertyType.Text = "Type:";
            // 
            // lblPropertyTypeValue
            // 
            lblPropertyTypeValue.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPropertyTypeValue.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyTypeValue.Location = new Point(120, 160);
            lblPropertyTypeValue.Name = "lblPropertyTypeValue";
            lblPropertyTypeValue.Size = new Size(200, 25);
            lblPropertyTypeValue.TabIndex = 6;
            lblPropertyTypeValue.Text = "Select a property";
            // 
            // lblPropertyLocation
            // 
            lblPropertyLocation.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyLocation.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyLocation.Location = new Point(20, 200);
            lblPropertyLocation.Name = "lblPropertyLocation";
            lblPropertyLocation.Size = new Size(100, 25);
            lblPropertyLocation.TabIndex = 7;
            lblPropertyLocation.Text = "Location:";
            // 
            // lblPropertyLocationValue
            // 
            lblPropertyLocationValue.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPropertyLocationValue.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyLocationValue.Location = new Point(120, 200);
            lblPropertyLocationValue.Name = "lblPropertyLocationValue";
            lblPropertyLocationValue.Size = new Size(350, 25);
            lblPropertyLocationValue.TabIndex = 8;
            lblPropertyLocationValue.Text = "Select a property";
            // 
            // lblPropertyPrice
            // 
            lblPropertyPrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyPrice.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyPrice.Location = new Point(20, 240);
            lblPropertyPrice.Name = "lblPropertyPrice";
            lblPropertyPrice.Size = new Size(100, 25);
            lblPropertyPrice.TabIndex = 9;
            lblPropertyPrice.Text = "Price:";
            // 
            // lblPropertyPriceValue
            // 
            lblPropertyPriceValue.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPropertyPriceValue.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyPriceValue.Location = new Point(120, 240);
            lblPropertyPriceValue.Name = "lblPropertyPriceValue";
            lblPropertyPriceValue.Size = new Size(200, 25);
            lblPropertyPriceValue.TabIndex = 10;
            lblPropertyPriceValue.Text = "Select a property";
            // 
            // lblPropertyStatus
            // 
            lblPropertyStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyStatus.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyStatus.Location = new Point(20, 280);
            lblPropertyStatus.Name = "lblPropertyStatus";
            lblPropertyStatus.Size = new Size(100, 25);
            lblPropertyStatus.TabIndex = 11;
            lblPropertyStatus.Text = "Status:";
            // 
            // lblPropertyStatusValue
            // 
            lblPropertyStatusValue.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPropertyStatusValue.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyStatusValue.Location = new Point(120, 280);
            lblPropertyStatusValue.Name = "lblPropertyStatusValue";
            lblPropertyStatusValue.Size = new Size(200, 25);
            lblPropertyStatusValue.TabIndex = 12;
            lblPropertyStatusValue.Text = "Select a property";
            // 
            // lblAgentInfo
            // 
            lblAgentInfo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgentInfo.ForeColor = Color.FromArgb(123, 63, 0);
            lblAgentInfo.Location = new Point(20, 340);
            lblAgentInfo.Name = "lblAgentInfo";
            lblAgentInfo.Size = new Size(200, 30);
            lblAgentInfo.TabIndex = 13;
            lblAgentInfo.Text = "Agent Information";
            // 
            // lblAgentName
            // 
            lblAgentName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgentName.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentName.Location = new Point(20, 380);
            lblAgentName.Name = "lblAgentName";
            lblAgentName.Size = new Size(100, 25);
            lblAgentName.TabIndex = 14;
            lblAgentName.Text = "Name:";
            // 
            // lblAgentNameValue
            // 
            lblAgentNameValue.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgentNameValue.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentNameValue.Location = new Point(120, 380);
            lblAgentNameValue.Name = "lblAgentNameValue";
            lblAgentNameValue.Size = new Size(350, 25);
            lblAgentNameValue.TabIndex = 15;
            lblAgentNameValue.Text = "Select a property";
            // 
            // lblAgentContact
            // 
            lblAgentContact.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgentContact.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentContact.Location = new Point(20, 420);
            lblAgentContact.Name = "lblAgentContact";
            lblAgentContact.Size = new Size(100, 25);
            lblAgentContact.TabIndex = 16;
            lblAgentContact.Text = "Contact:";
            // 
            // lblAgentContactValue
            // 
            lblAgentContactValue.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgentContactValue.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentContactValue.Location = new Point(120, 420);
            lblAgentContactValue.Name = "lblAgentContactValue";
            lblAgentContactValue.Size = new Size(350, 25);
            lblAgentContactValue.TabIndex = 17;
            lblAgentContactValue.Text = "Select a property";
            // 
            // btnContactAgent
            // 
            btnContactAgent.BackColor = Color.FromArgb(123, 63, 0);
            btnContactAgent.Cursor = Cursors.Hand;
            btnContactAgent.Enabled = false;
            btnContactAgent.FlatStyle = FlatStyle.Flat;
            btnContactAgent.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnContactAgent.ForeColor = Color.White;
            btnContactAgent.Location = new Point(20, 480);
            btnContactAgent.Name = "btnContactAgent";
            btnContactAgent.Size = new Size(200, 40);
            btnContactAgent.TabIndex = 18;
            btnContactAgent.Text = "Contact Agent";
            btnContactAgent.UseVisualStyleBackColor = false;
            btnContactAgent.Click += btnContactAgent_Click;
            // 
            // btnBuyProperty
            // 
            btnBuyProperty.BackColor = Color.FromArgb(44, 62, 107);
            btnBuyProperty.Cursor = Cursors.Hand;
            btnBuyProperty.Enabled = false;
            btnBuyProperty.FlatStyle = FlatStyle.Flat;
            btnBuyProperty.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuyProperty.ForeColor = Color.White;
            btnBuyProperty.Location = new Point(20, 530);
            btnBuyProperty.Name = "btnBuyProperty";
            btnBuyProperty.Size = new Size(95, 40);
            btnBuyProperty.TabIndex = 19;
            btnBuyProperty.Text = "Buy";
            btnBuyProperty.UseVisualStyleBackColor = false;
            btnBuyProperty.Click += btnBuyProperty_Click;
            // 
            // btnRentProperty
            // 
            btnRentProperty.BackColor = Color.FromArgb(39, 174, 96);
            btnRentProperty.Cursor = Cursors.Hand;
            btnRentProperty.Enabled = false;
            btnRentProperty.FlatStyle = FlatStyle.Flat;
            btnRentProperty.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRentProperty.ForeColor = Color.White;
            btnRentProperty.Location = new Point(125, 530);
            btnRentProperty.Name = "btnRentProperty";
            btnRentProperty.Size = new Size(95, 40);
            btnRentProperty.TabIndex = 20;
            btnRentProperty.Text = "Rent";
            btnRentProperty.UseVisualStyleBackColor = false;
            btnRentProperty.Click += btnRentProperty_Click;
            // 
            // Form17
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form17";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PropTrack - Properties";
            panelMain.ResumeLayout(false);
            panelNavigation.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelPropertyList.ResumeLayout(false);
            panelLevel2Map.ResumeLayout(false);
            panelLevel2Map.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPropertyImage).EndInit();
            panelLevel1Map.ResumeLayout(false);
            panelLevel1Map.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProperties).EndInit();
            panelPropertyDetails.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Panel panelNavigation;
        private Label lblLogo;
        private Label lblHome;
        private Label lblDashboard;
        private Label lblProperties;
        private Label lblExit;
        private Panel panelContent;
        private Panel panelPropertyList;
        private Label lblPropertyListTitle;
        private DataGridView dataGridViewProperties;
        private Panel panelPropertyDetails;
        private Label lblPropertyDetailsTitle;
        private Label lblPropertyId;
        private Label lblPropertyIdValue;
        private Label lblPropertyTitle;
        private Label lblPropertyTitleValue;
        private Label lblPropertyType;
        private Label lblPropertyTypeValue;
        private Label lblPropertyLocation;
        private Label lblPropertyLocationValue;
        private Label lblPropertyPrice;
        private Label lblPropertyPriceValue;
        private Label lblPropertyStatus;
        private Label lblPropertyStatusValue;
        private Label lblAgentInfo;
        private Label lblAgentName;
        private Label lblAgentNameValue;
        private Label lblAgentContact;
        private Label lblAgentContactValue;
        private Button btnContactAgent;
        private Button btnBuyProperty;
        private Button btnRentProperty;
        private Label lblStatistics;
        private Label lblProfile;
        private Label lblMessages;
        private Panel panelLevel1Map;
        private Label lblLevel1Title;
        private GMap.NET.WindowsForms.GMapControl mapArea;
        private Panel panelLevel2Map;
        private Label lblLevel2Title;
        private PictureBox picPropertyImage;
    }
}
