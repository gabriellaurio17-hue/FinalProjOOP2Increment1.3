namespace FinalProjOOP2Increment1._3
{
    partial class Form37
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
            panelContent = new Panel();
            panelLevel2Map = new Panel();
            lblLevel2Title = new Label();
            mapProperty = new GMap.NET.WindowsForms.GMapControl();
            panelLevel1Map = new Panel();
            lblLevel1Title = new Label();
            mapArea = new GMap.NET.WindowsForms.GMapControl();
            panelHeader = new Panel();
            lblPropertyInfo = new Label();
            lblPageTitle = new Label();
            this.btnViewMap = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.cmbProperties = new System.Windows.Forms.ComboBox();
            this.lblSelectProperty = new System.Windows.Forms.Label();
            this.picPropertyImage = new System.Windows.Forms.PictureBox();
            panelMain.SuspendLayout();
            panelContent.SuspendLayout();
            panelLevel2Map.SuspendLayout();
            panelLevel1Map.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(250, 247, 240);
            panelMain.Controls.Add(panelContent);
            panelMain.Controls.Add(panelHeader);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1200, 700);
            panelMain.TabIndex = 0;
            // 
            // panelContent
            // 
            panelContent.Controls.Add(panelLevel2Map);
            panelContent.Controls.Add(panelLevel1Map);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 120);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1200, 580);
            panelContent.TabIndex = 1;
            // 
            // panelLevel2Map
            // 
            panelLevel2Map.BackColor = Color.FromArgb(255, 255, 255);
            panelLevel2Map.Controls.Add(lblLevel2Title);
            panelLevel2Map.Controls.Add(this.picPropertyImage);
            panelLevel2Map.Location = new Point(600, 0);
            panelLevel2Map.Name = "panelLevel2Map";
            panelLevel2Map.Size = new Size(600, 580);
            panelLevel2Map.TabIndex = 1;
            // 
            // lblLevel2Title
            // 
            lblLevel2Title.BackColor = Color.FromArgb(123, 63, 0);
            lblLevel2Title.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLevel2Title.ForeColor = Color.White;
            lblLevel2Title.Location = new Point(0, 57);
            lblLevel2Title.Name = "lblLevel2Title";
            lblLevel2Title.Size = new Size(600, 40);
            lblLevel2Title.TabIndex = 1;
            lblLevel2Title.Text = "Level 2: Property Map (Exact Location)";
            lblLevel2Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // mapProperty
            // 
            mapProperty.Bearing = 0F;
            mapProperty.CanDragMap = true;
            mapProperty.EmptyTileColor = Color.Navy;
            mapProperty.GrayScaleMode = false;
            mapProperty.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            mapProperty.LevelsKeepInMemory = 5;
            mapProperty.Location = new Point(0, 100);
            mapProperty.MarkersEnabled = true;
            mapProperty.MaxZoom = 2;
            mapProperty.MinZoom = 2;
            mapProperty.MouseWheelZoomEnabled = true;
            mapProperty.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            mapProperty.Name = "mapProperty";
            mapProperty.NegativeMode = false;
            mapProperty.PolygonsEnabled = true;
            mapProperty.RetryLoadTile = 0;
            mapProperty.RoutesEnabled = true;
            mapProperty.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            mapProperty.SelectedAreaFillColor = Color.FromArgb(33, 65, 105, 225);
            mapProperty.ShowTileGridLines = false;
            mapProperty.Size = new Size(600, 480);
            mapProperty.TabIndex = 0;
            mapProperty.Zoom = 0D;
            // 
            // picPropertyImage
            // 
            this.picPropertyImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPropertyImage.Location = new System.Drawing.Point(10, 100);
            this.picPropertyImage.Name = "picPropertyImage";
            this.picPropertyImage.Size = new System.Drawing.Size(580, 470);
            this.picPropertyImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Normal;
            this.picPropertyImage.TabIndex = 2;
            this.picPropertyImage.TabStop = false;
            this.picPropertyImage.MouseDown += picPropertyImage_MouseDown;
            this.picPropertyImage.MouseMove += picPropertyImage_MouseMove;
            this.picPropertyImage.MouseUp += picPropertyImage_MouseUp;
            this.picPropertyImage.MouseWheel += picPropertyImage_MouseWheel;
            // 
            // panelLevel1Map
            // 
            panelLevel1Map.BackColor = Color.FromArgb(255, 255, 255);
            panelLevel1Map.Controls.Add(lblPropertyInfo);
            panelLevel1Map.Controls.Add(lblLevel1Title);
            panelLevel1Map.Controls.Add(mapArea);
            panelLevel1Map.Dock = DockStyle.Fill;
            panelLevel1Map.Location = new Point(0, 0);
            panelLevel1Map.Name = "panelLevel1Map";
            panelLevel1Map.Size = new Size(1200, 580);
            panelLevel1Map.TabIndex = 0;
            // 
            // lblLevel1Title
            // 
            lblLevel1Title.BackColor = Color.FromArgb(44, 62, 107);
            lblLevel1Title.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLevel1Title.ForeColor = Color.White;
            lblLevel1Title.Location = new Point(3, 57);
            lblLevel1Title.Name = "lblLevel1Title";
            lblLevel1Title.Size = new Size(600, 40);
            lblLevel1Title.TabIndex = 1;
            lblLevel1Title.Text = "Level 1: Area Map (General Location)";
            lblLevel1Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // mapArea
            // 
            mapArea.Bearing = 0F;
            mapArea.CanDragMap = true;
            mapArea.EmptyTileColor = Color.Navy;
            mapArea.GrayScaleMode = false;
            mapArea.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            mapArea.LevelsKeepInMemory = 5;
            mapArea.Location = new Point(0, 100);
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
            mapArea.Size = new Size(600, 480);
            mapArea.TabIndex = 0;
            mapArea.Zoom = 0D;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(255, 255, 255);
            panelHeader.Controls.Add(lblPageTitle);
            panelHeader.Controls.Add(btnViewMap);
            panelHeader.Controls.Add(btnBack);
            panelHeader.Controls.Add(cmbProperties);
            panelHeader.Controls.Add(lblSelectProperty);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1200, 120);
            panelHeader.TabIndex = 0;
            panelHeader.Paint += panelHeader_Paint;
            // 
            // lblPropertyInfo
            // 
            lblPropertyInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPropertyInfo.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyInfo.Location = new Point(3, 0);
            lblPropertyInfo.Name = "lblPropertyInfo";
            lblPropertyInfo.Size = new Size(500, 30);
            lblPropertyInfo.TabIndex = 4;
            lblPropertyInfo.Text = "Select a property to view its location on the maps below";
            // 
            // lblPageTitle
            // 
            lblPageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPageTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblPageTitle.Location = new Point(12, 26);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(300, 40);
            lblPageTitle.TabIndex = 3;
            lblPageTitle.Text = "Property Map Viewer";
            // 
            // btnViewMap
            // 
            btnViewMap.BackColor = Color.FromArgb(123, 63, 0);
            btnViewMap.FlatStyle = FlatStyle.Flat;
            btnViewMap.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewMap.ForeColor = Color.White;
            btnViewMap.Location = new Point(469, 85);
            btnViewMap.Name = "btnViewMap";
            btnViewMap.Size = new Size(100, 35);
            btnViewMap.TabIndex = 2;
            btnViewMap.Text = "View Map";
            btnViewMap.UseVisualStyleBackColor = false;
            btnViewMap.Click += btnViewMap_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(44, 62, 107);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(1080, 85);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 35);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // cmbProperties
            // 
            cmbProperties.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbProperties.FormattingEnabled = true;
            cmbProperties.Location = new Point(74, 89);
            cmbProperties.Name = "cmbProperties";
            cmbProperties.Size = new Size(380, 31);
            cmbProperties.TabIndex = 1;
            // 
            // lblSelectProperty
            // 
            lblSelectProperty.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSelectProperty.ForeColor = Color.FromArgb(44, 62, 107);
            lblSelectProperty.Location = new Point(12, 97);
            lblSelectProperty.Name = "lblSelectProperty";
            lblSelectProperty.Size = new Size(120, 20);
            lblSelectProperty.TabIndex = 0;
            lblSelectProperty.Text = "Select Property:";
            // 
            // Form37
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form37";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Property Map Viewer";
            Load += Form37_Load;
            panelMain.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelLevel2Map.ResumeLayout(false);
            panelLevel1Map.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelLevel2Map;
        private System.Windows.Forms.Label lblLevel2Title;
        private GMap.NET.WindowsForms.GMapControl mapProperty;
        private System.Windows.Forms.Panel panelLevel1Map;
        private System.Windows.Forms.Label lblLevel1Title;
        private GMap.NET.WindowsForms.GMapControl mapArea;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblPropertyInfo;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Button btnViewMap;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.ComboBox cmbProperties;
        private System.Windows.Forms.Label lblSelectProperty;
        private System.Windows.Forms.PictureBox picPropertyImage;
    }
}
