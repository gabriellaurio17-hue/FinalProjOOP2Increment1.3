namespace FinalProjOOP2Increment1._3
{
    partial class Form15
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
            panelHeader = new Panel();
            button1 = new Button();
            lblTitle = new Label();
            lblDescription = new Label();
            panelDashboard = new Panel();
            panelSummaryCards = new Panel();
            panelCharts = new Panel();
            panelPendingDeals = new Panel();
            lblPendingDealsTitle = new Label();
            lblPendingDealsValue = new Label();
            panelRevenue = new Panel();
            lblRevenueTitle = new Label();
            lblRevenueValue = new Label();
            panelActiveAgents = new Panel();
            lblActiveAgentsTitle = new Label();
            lblActiveAgentsValue = new Label();
            panelTotalProperties = new Panel();
            lblTotalPropertiesTitle = new Label();
            lblTotalPropertiesValue = new Label();
            panelPropertyChart = new Panel();
            lblPropertyChartTitle = new Label();
            picAgentBarChart = new PictureBox();
            panelAgentChart = new Panel();
            lblAgentChartTitle = new Label();
            picSalesChart = new PictureBox();
            panelReports = new Panel();
            btnGenerateReport = new Button();
            btnExportData = new Button();
            btnRefreshData = new Button();
            panelChartPlaceholder1 = new Panel();
            panelChartPlaceholder2 = new Panel();
            panelMain.SuspendLayout();
            panelHeader.SuspendLayout();
            panelDashboard.SuspendLayout();
            panelCharts.SuspendLayout();
            panelPendingDeals.SuspendLayout();
            panelRevenue.SuspendLayout();
            panelActiveAgents.SuspendLayout();
            panelTotalProperties.SuspendLayout();
            panelPropertyChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAgentBarChart).BeginInit();
            panelAgentChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSalesChart).BeginInit();
            panelReports.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(250, 247, 240);
            panelMain.Controls.Add(panelHeader);
            panelMain.Controls.Add(panelDashboard);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(40);
            panelMain.Size = new Size(1200, 700);
            panelMain.TabIndex = 0;
            panelMain.Paint += panelMain_Paint;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(255, 255, 255);
            panelHeader.Controls.Add(button1);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblDescription);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(40, 40);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1120, 120);
            panelHeader.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 255, 255);
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(123, 63, 0);
            button1.Location = new Point(905, 25);
            button1.Name = "button1";
            button1.Size = new Size(180, 45);
            button1.TabIndex = 5;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Analytics Dashboard";
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.FromArgb(44, 62, 107);
            lblDescription.Location = new Point(20, 70);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(600, 30);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Real-time insights and performance metrics for your real estate business";
            // 
            // panelDashboard
            // 
            panelDashboard.BackColor = Color.Transparent;
            panelDashboard.Controls.Add(panelSummaryCards);
            panelDashboard.Controls.Add(panelCharts);
            panelDashboard.Controls.Add(panelReports);
            panelDashboard.Dock = DockStyle.Fill;
            panelDashboard.Location = new Point(40, 40);
            panelDashboard.Name = "panelDashboard";
            panelDashboard.Size = new Size(1120, 620);
            panelDashboard.TabIndex = 1;
            // 
            // panelSummaryCards
            // 
            panelSummaryCards.BackColor = Color.Transparent;
            panelSummaryCards.Dock = DockStyle.Top;
            panelSummaryCards.Location = new Point(0, 0);
            panelSummaryCards.Name = "panelSummaryCards";
            panelSummaryCards.Size = new Size(1120, 146);
            panelSummaryCards.TabIndex = 0;
            // 
            // panelCharts
            // 
            panelCharts.BackColor = Color.Transparent;
            panelCharts.Controls.Add(panelPendingDeals);
            panelCharts.Controls.Add(panelRevenue);
            panelCharts.Controls.Add(panelActiveAgents);
            panelCharts.Controls.Add(panelTotalProperties);
            panelCharts.Controls.Add(panelPropertyChart);
            panelCharts.Controls.Add(panelAgentChart);
            panelCharts.Dock = DockStyle.Fill;
            panelCharts.Location = new Point(0, 0);
            panelCharts.Name = "panelCharts";
            panelCharts.Size = new Size(1120, 570);
            panelCharts.TabIndex = 1;
            // 
            // panelPendingDeals
            // 
            panelPendingDeals.BackColor = Color.FromArgb(255, 255, 255);
            panelPendingDeals.Controls.Add(lblPendingDealsTitle);
            panelPendingDeals.Controls.Add(lblPendingDealsValue);
            panelPendingDeals.Location = new Point(835, 148);
            panelPendingDeals.Name = "panelPendingDeals";
            panelPendingDeals.Size = new Size(250, 110);
            panelPendingDeals.TabIndex = 3;
            // 
            // lblPendingDealsTitle
            // 
            lblPendingDealsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPendingDealsTitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblPendingDealsTitle.Location = new Point(15, 15);
            lblPendingDealsTitle.Name = "lblPendingDealsTitle";
            lblPendingDealsTitle.Size = new Size(220, 25);
            lblPendingDealsTitle.TabIndex = 0;
            lblPendingDealsTitle.Text = "Pending Deals";
            // 
            // lblPendingDealsValue
            // 
            lblPendingDealsValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendingDealsValue.ForeColor = Color.FromArgb(123, 63, 0);
            lblPendingDealsValue.Location = new Point(15, 40);
            lblPendingDealsValue.Name = "lblPendingDealsValue";
            lblPendingDealsValue.Size = new Size(220, 50);
            lblPendingDealsValue.TabIndex = 1;
            lblPendingDealsValue.Text = "0";
            // 
            // panelRevenue
            // 
            panelRevenue.BackColor = Color.FromArgb(255, 255, 255);
            panelRevenue.Controls.Add(lblRevenueTitle);
            panelRevenue.Controls.Add(lblRevenueValue);
            panelRevenue.Location = new Point(565, 148);
            panelRevenue.Name = "panelRevenue";
            panelRevenue.Size = new Size(250, 110);
            panelRevenue.TabIndex = 2;
            // 
            // lblRevenueTitle
            // 
            lblRevenueTitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRevenueTitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblRevenueTitle.Location = new Point(15, 15);
            lblRevenueTitle.Name = "lblRevenueTitle";
            lblRevenueTitle.Size = new Size(220, 25);
            lblRevenueTitle.TabIndex = 0;
            lblRevenueTitle.Text = "Total Revenue";
            // 
            // lblRevenueValue
            // 
            lblRevenueValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevenueValue.ForeColor = Color.FromArgb(123, 63, 0);
            lblRevenueValue.Location = new Point(15, 40);
            lblRevenueValue.Name = "lblRevenueValue";
            lblRevenueValue.Size = new Size(220, 50);
            lblRevenueValue.TabIndex = 1;
            lblRevenueValue.Text = "0";
            // 
            // panelActiveAgents
            // 
            panelActiveAgents.BackColor = Color.FromArgb(255, 255, 255);
            panelActiveAgents.Controls.Add(lblActiveAgentsTitle);
            panelActiveAgents.Controls.Add(lblActiveAgentsValue);
            panelActiveAgents.Location = new Point(273, 152);
            panelActiveAgents.Name = "panelActiveAgents";
            panelActiveAgents.Size = new Size(250, 110);
            panelActiveAgents.TabIndex = 1;
            // 
            // lblActiveAgentsTitle
            // 
            lblActiveAgentsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblActiveAgentsTitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblActiveAgentsTitle.Location = new Point(15, 15);
            lblActiveAgentsTitle.Name = "lblActiveAgentsTitle";
            lblActiveAgentsTitle.Size = new Size(220, 25);
            lblActiveAgentsTitle.TabIndex = 0;
            lblActiveAgentsTitle.Text = "Active Agents";
            // 
            // lblActiveAgentsValue
            // 
            lblActiveAgentsValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActiveAgentsValue.ForeColor = Color.FromArgb(123, 63, 0);
            lblActiveAgentsValue.Location = new Point(15, 40);
            lblActiveAgentsValue.Name = "lblActiveAgentsValue";
            lblActiveAgentsValue.Size = new Size(220, 50);
            lblActiveAgentsValue.TabIndex = 1;
            lblActiveAgentsValue.Text = "0";
            // 
            // panelTotalProperties
            // 
            panelTotalProperties.BackColor = Color.FromArgb(255, 255, 255);
            panelTotalProperties.Controls.Add(lblTotalPropertiesTitle);
            panelTotalProperties.Controls.Add(lblTotalPropertiesValue);
            panelTotalProperties.Location = new Point(6, 152);
            panelTotalProperties.Name = "panelTotalProperties";
            panelTotalProperties.Size = new Size(250, 110);
            panelTotalProperties.TabIndex = 0;
            // 
            // lblTotalPropertiesTitle
            // 
            lblTotalPropertiesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalPropertiesTitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblTotalPropertiesTitle.Location = new Point(15, 15);
            lblTotalPropertiesTitle.Name = "lblTotalPropertiesTitle";
            lblTotalPropertiesTitle.Size = new Size(220, 25);
            lblTotalPropertiesTitle.TabIndex = 0;
            lblTotalPropertiesTitle.Text = "Total Properties";
            // 
            // lblTotalPropertiesValue
            // 
            lblTotalPropertiesValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPropertiesValue.ForeColor = Color.FromArgb(123, 63, 0);
            lblTotalPropertiesValue.Location = new Point(15, 40);
            lblTotalPropertiesValue.Name = "lblTotalPropertiesValue";
            lblTotalPropertiesValue.Size = new Size(220, 50);
            lblTotalPropertiesValue.TabIndex = 1;
            lblTotalPropertiesValue.Text = "0";
            // 
            // panelPropertyChart
            // 
            panelPropertyChart.BackColor = Color.FromArgb(255, 255, 255);
            panelPropertyChart.Controls.Add(lblPropertyChartTitle);
            panelPropertyChart.Controls.Add(picAgentBarChart);
            panelPropertyChart.Location = new Point(3, 267);
            panelPropertyChart.Name = "panelPropertyChart";
            panelPropertyChart.Size = new Size(540, 300);
            panelPropertyChart.TabIndex = 0;
            // 
            // lblPropertyChartTitle
            // 
            lblPropertyChartTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPropertyChartTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblPropertyChartTitle.Location = new Point(20, 12);
            lblPropertyChartTitle.Name = "lblPropertyChartTitle";
            lblPropertyChartTitle.Size = new Size(347, 35);
            lblPropertyChartTitle.TabIndex = 0;
            lblPropertyChartTitle.Text = "Top 5 Performing Agents by Sales";
            // 
            // picAgentBarChart
            // 
            picAgentBarChart.BackColor = Color.FromArgb(255, 255, 255);
            picAgentBarChart.BorderStyle = BorderStyle.FixedSingle;
            picAgentBarChart.Location = new Point(20, 60);
            picAgentBarChart.Name = "picAgentBarChart";
            picAgentBarChart.Size = new Size(500, 220);
            picAgentBarChart.TabIndex = 1;
            picAgentBarChart.TabStop = false;
            // 
            // panelAgentChart
            // 
            panelAgentChart.BackColor = Color.FromArgb(255, 255, 255);
            panelAgentChart.Controls.Add(lblAgentChartTitle);
            panelAgentChart.Controls.Add(picSalesChart);
            panelAgentChart.Location = new Point(565, 264);
            panelAgentChart.Name = "panelAgentChart";
            panelAgentChart.Size = new Size(540, 300);
            panelAgentChart.TabIndex = 1;
            // 
            // lblAgentChartTitle
            // 
            lblAgentChartTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgentChartTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblAgentChartTitle.Location = new Point(20, 15);
            lblAgentChartTitle.Name = "lblAgentChartTitle";
            lblAgentChartTitle.Size = new Size(251, 35);
            lblAgentChartTitle.TabIndex = 0;
            lblAgentChartTitle.Text = "Sales by Property Type";
            // 
            // picSalesChart
            // 
            picSalesChart.BackColor = Color.FromArgb(255, 255, 255);
            picSalesChart.BorderStyle = BorderStyle.FixedSingle;
            picSalesChart.Location = new Point(20, 60);
            picSalesChart.Name = "picSalesChart";
            picSalesChart.Size = new Size(500, 220);
            picSalesChart.TabIndex = 1;
            picSalesChart.TabStop = false;
            // 
            // panelReports
            // 
            panelReports.BackColor = Color.FromArgb(255, 255, 255);
            panelReports.Controls.Add(btnGenerateReport);
            panelReports.Controls.Add(btnExportData);
            panelReports.Controls.Add(btnRefreshData);
            panelReports.Dock = DockStyle.Bottom;
            panelReports.Location = new Point(0, 570);
            panelReports.Name = "panelReports";
            panelReports.Padding = new Padding(20);
            panelReports.Size = new Size(1120, 50);
            panelReports.TabIndex = 2;
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.BackColor = Color.FromArgb(123, 63, 0);
            btnGenerateReport.Cursor = Cursors.Hand;
            btnGenerateReport.FlatStyle = FlatStyle.Flat;
            btnGenerateReport.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerateReport.ForeColor = Color.White;
            btnGenerateReport.Location = new Point(20, 10);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(150, 37);
            btnGenerateReport.TabIndex = 0;
            btnGenerateReport.Text = "Generate Report";
            btnGenerateReport.UseVisualStyleBackColor = false;
            btnGenerateReport.Click += btnGenerateReport_Click;
            // 
            // btnExportData
            // 
            btnExportData.BackColor = Color.FromArgb(44, 62, 107);
            btnExportData.Cursor = Cursors.Hand;
            btnExportData.FlatStyle = FlatStyle.Flat;
            btnExportData.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportData.ForeColor = Color.White;
            btnExportData.Location = new Point(190, 10);
            btnExportData.Name = "btnExportData";
            btnExportData.Size = new Size(120, 37);
            btnExportData.TabIndex = 1;
            btnExportData.Text = "Export Data";
            btnExportData.UseVisualStyleBackColor = false;
            btnExportData.Click += btnExportData_Click;
            // 
            // btnRefreshData
            // 
            btnRefreshData.BackColor = Color.FromArgb(108, 117, 125);
            btnRefreshData.Cursor = Cursors.Hand;
            btnRefreshData.FlatStyle = FlatStyle.Flat;
            btnRefreshData.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefreshData.ForeColor = Color.White;
            btnRefreshData.Location = new Point(330, 10);
            btnRefreshData.Name = "btnRefreshData";
            btnRefreshData.Size = new Size(120, 37);
            btnRefreshData.TabIndex = 2;
            btnRefreshData.Text = "Refresh Data";
            btnRefreshData.UseVisualStyleBackColor = false;
            btnRefreshData.Click += btnRefreshData_Click;
            // 
            // panelChartPlaceholder1
            // 
            panelChartPlaceholder1.Location = new Point(0, 0);
            panelChartPlaceholder1.Name = "panelChartPlaceholder1";
            panelChartPlaceholder1.Size = new Size(200, 100);
            panelChartPlaceholder1.TabIndex = 0;
            // 
            // panelChartPlaceholder2
            // 
            panelChartPlaceholder2.Location = new Point(0, 0);
            panelChartPlaceholder2.Name = "panelChartPlaceholder2";
            panelChartPlaceholder2.Size = new Size(200, 100);
            panelChartPlaceholder2.TabIndex = 0;
            // 
            // Form15
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form15";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PropTrack - Analytics Dashboard";
            panelMain.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelDashboard.ResumeLayout(false);
            panelCharts.ResumeLayout(false);
            panelPendingDeals.ResumeLayout(false);
            panelRevenue.ResumeLayout(false);
            panelActiveAgents.ResumeLayout(false);
            panelTotalProperties.ResumeLayout(false);
            panelPropertyChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picAgentBarChart).EndInit();
            panelAgentChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picSalesChart).EndInit();
            panelReports.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblDescription;
        private Panel panelDashboard;
        private Panel panelSummaryCards;
        private Panel panelTotalProperties;
        private Label lblTotalPropertiesTitle;
        private Label lblTotalPropertiesValue;
        private Panel panelActiveAgents;
        private Label lblActiveAgentsTitle;
        private Label lblActiveAgentsValue;
        private Panel panelRevenue;
        private Label lblRevenueTitle;
        private Label lblRevenueValue;
        private Panel panelPendingDeals;
        private Label lblPendingDealsTitle;
        private Label lblPendingDealsValue;
        private Panel panelCharts;
        private Panel panelPropertyChart;
        private Label lblPropertyChartTitle;
        private PictureBox picAgentBarChart;
        private Panel panelChartPlaceholder1;
        private Panel panelAgentChart;
        private PictureBox picSalesChart;
        private Label lblAgentChartTitle;
        private Panel panelChartPlaceholder2;
        private Panel panelReports;
        private Button btnGenerateReport;
        private Button btnExportData;
        private Button btnRefreshData;
        private Button button1;
    }
}
