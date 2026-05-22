namespace FinalProjOOP2Increment1._3
{
    partial class Form20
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
            label1 = new Label();
            lblLogo = new Label();
            lblHome = new Label();
            lblDashboard = new Label();
            lblProperties = new Label();
            lblInquiries = new Label();
            lblTransactions = new Label();
            lblExit = new Label();
            panelContent = new Panel();
            lblTitle = new Label();
            dataGridViewAgentProperties = new DataGridView();
            panelActions = new Panel();
                        btnRefresh = new Button();
            panelLevel1Map = new Panel();
            lblLevel1Title = new Label();
            mapArea = new GMap.NET.WindowsForms.GMapControl();
            panelLevel2Map = new Panel();
            lblLevel2Title = new Label();
            picPropertyImage = new PictureBox();
            panelMain.SuspendLayout();
            panelNavigation.SuspendLayout();
            panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAgentProperties).BeginInit();
            panelActions.SuspendLayout();
            panelLevel1Map.SuspendLayout();
            panelLevel2Map.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPropertyImage).BeginInit();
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
            panelNavigation.Controls.Add(label1);
            panelNavigation.Controls.Add(lblLogo);
            panelNavigation.Controls.Add(lblHome);
            panelNavigation.Controls.Add(lblDashboard);
            panelNavigation.Controls.Add(lblProperties);
            panelNavigation.Controls.Add(lblInquiries);
            panelNavigation.Controls.Add(lblTransactions);
            panelNavigation.Controls.Add(lblExit);
            panelNavigation.Location = new Point(0, 0);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.Size = new Size(1200, 80);
            panelNavigation.TabIndex = 1;
            // 
            // label1
            // 
            label1.Cursor = Cursors.Hand;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(44, 62, 107);
            label1.Location = new Point(826, 30);
            label1.Name = "label1";
            label1.Size = new Size(120, 20);
            label1.TabIndex = 8;
            label1.Text = "Messages";
            label1.Click += label1_Click;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(44, 62, 107);
            lblLogo.Location = new Point(22, 25);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(158, 42);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "PropTrack";
            // 
            // lblHome
            // 
            lblHome.Cursor = Cursors.Hand;
            lblHome.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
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
            lblProperties.ForeColor = Color.FromArgb(123, 63, 0);
            lblProperties.Location = new Point(440, 30);
            lblProperties.Name = "lblProperties";
            lblProperties.Size = new Size(120, 20);
            lblProperties.TabIndex = 3;
            lblProperties.Text = "Properties";
            // 
            // lblInquiries
            // 
            lblInquiries.Cursor = Cursors.Hand;
            lblInquiries.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInquiries.Location = new Point(580, 30);
            lblInquiries.Name = "lblInquiries";
            lblInquiries.Size = new Size(100, 20);
            lblInquiries.TabIndex = 4;
            lblInquiries.Text = "Inquiries";
            lblInquiries.Click += lblInquiries_Click;
            // 
            // lblTransactions
            // 
            lblTransactions.Cursor = Cursors.Hand;
            lblTransactions.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTransactions.Location = new Point(700, 30);
            lblTransactions.Name = "lblTransactions";
            lblTransactions.Size = new Size(120, 20);
            lblTransactions.TabIndex = 5;
            lblTransactions.Text = "Transactions";
            // 
            // lblExit
            // 
            lblExit.Cursor = Cursors.Hand;
            lblExit.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExit.Location = new Point(1050, 29);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(70, 20);
            lblExit.TabIndex = 6;
            lblExit.Text = "Exit";
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.Transparent;
            panelContent.Controls.Add(panelLevel2Map);
            panelContent.Controls.Add(panelLevel1Map);
            panelContent.Controls.Add(lblTitle);
            panelContent.Controls.Add(dataGridViewAgentProperties);
            panelContent.Controls.Add(panelActions);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(40, 40);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1120, 620);
            panelContent.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblTitle.Location = new Point(0, 37);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Properties";
            // 
            // dataGridViewAgentProperties
            // 
            dataGridViewAgentProperties.AllowUserToOrderColumns = true;
            dataGridViewAgentProperties.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewAgentProperties.BackgroundColor = Color.FromArgb(255, 255, 255);
            dataGridViewAgentProperties.BorderStyle = BorderStyle.None;
            dataGridViewAgentProperties.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewAgentProperties.ColumnHeadersHeight = 40;
            dataGridViewAgentProperties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewAgentProperties.Location = new Point(0, 94);
            dataGridViewAgentProperties.Name = "dataGridViewAgentProperties";
            dataGridViewAgentProperties.RowHeadersVisible = false;
            dataGridViewAgentProperties.RowHeadersWidth = 51;
            dataGridViewAgentProperties.RowTemplate.Height = 35;
            dataGridViewAgentProperties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewAgentProperties.Size = new Size(461, 436);
            dataGridViewAgentProperties.TabIndex = 1;
            dataGridViewAgentProperties.CellClick += dataGridViewAgentProperties_CellClick;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.FromArgb(255, 255, 255);
                        panelActions.Controls.Add(btnRefresh);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 540);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1120, 80);
            panelActions.TabIndex = 2;
            // 
                        // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(123, 63, 0);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(950, 20);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(150, 40);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // panelLevel1Map
            // 
            panelLevel1Map.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelLevel1Map.BackColor = Color.FromArgb(255, 255, 255);
            panelLevel1Map.Controls.Add(lblLevel1Title);
            panelLevel1Map.Controls.Add(mapArea);
            panelLevel1Map.Location = new Point(467, 94);
            panelLevel1Map.Name = "panelLevel1Map";
            panelLevel1Map.Size = new Size(650, 210);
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
            mapArea.Size = new Size(650, 169);
            mapArea.TabIndex = 1;
            mapArea.Zoom = 0D;
            // 
            // panelLevel2Map
            // 
            panelLevel2Map.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelLevel2Map.BackColor = Color.FromArgb(255, 255, 255);
            panelLevel2Map.Controls.Add(lblLevel2Title);
            panelLevel2Map.Controls.Add(picPropertyImage);
            panelLevel2Map.Location = new Point(467, 313);
            panelLevel2Map.Name = "panelLevel2Map";
            panelLevel2Map.Size = new Size(650, 221);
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
            picPropertyImage.Size = new Size(650, 180);
            picPropertyImage.SizeMode = PictureBoxSizeMode.Normal;
            picPropertyImage.TabIndex = 1;
            picPropertyImage.TabStop = false;
            picPropertyImage.MouseDown += picPropertyImage_MouseDown;
            picPropertyImage.MouseMove += picPropertyImage_MouseMove;
            picPropertyImage.MouseUp += picPropertyImage_MouseUp;
            picPropertyImage.MouseWheel += picPropertyImage_MouseWheel;
            // 
            // Form20
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form20";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PropTrack - Agent Properties";
            panelMain.ResumeLayout(false);
            panelNavigation.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewAgentProperties).EndInit();
            panelActions.ResumeLayout(false);
            panelLevel1Map.ResumeLayout(false);
            panelLevel1Map.PerformLayout();
            panelLevel2Map.ResumeLayout(false);
            panelLevel2Map.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPropertyImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Panel panelNavigation;
        private Label lblLogo;
        private Label lblHome;
        private Label lblDashboard;
        private Label lblProperties;
        private Label lblInquiries;
        private Label lblTransactions;
        private Label lblExit;
        private Panel panelContent;
        private Label lblTitle;
        private DataGridView dataGridViewAgentProperties;
        private Panel panelActions;
                private Button btnRefresh;
        private Label label1;
        private Panel panelLevel1Map;
        private Label lblLevel1Title;
        private GMap.NET.WindowsForms.GMapControl mapArea;
        private Panel panelLevel2Map;
        private Label lblLevel2Title;
        private PictureBox picPropertyImage;
    }
}
