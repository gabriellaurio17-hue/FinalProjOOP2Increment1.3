namespace FinalProjOOP2Increment1._3
{
    partial class Form27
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
            panelSummary = new Panel();
            lblTotalProperties = new Label();
            lblTotalAgents = new Label();
            lblTotalTransactions = new Label();
            lblTotalRevenue = new Label();
            panelReportForm = new Panel();
            lblTitle = new Label();
            lblReportType = new Label();
            cmbReportType = new ComboBox();
            lblDateRange = new Label();
            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();
            btnGenerateReport = new Button();
            btnExport = new Button();
            panelReportList = new Panel();
            lblReportData = new Label();
            dataGridViewReports = new DataGridView();
            panelActions = new Panel();
            btnRefresh = new Button();
            panelMain.SuspendLayout();
            panelNavigation.SuspendLayout();
            panelContent.SuspendLayout();
            panelSummary.SuspendLayout();
            panelReportForm.SuspendLayout();
            panelReportList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReports).BeginInit();
            panelActions.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(245, 240, 230);
            panelMain.Controls.Add(panelNavigation);
            panelMain.Controls.Add(panelContent);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Margin = new Padding(3, 4, 3, 4);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(46, 53, 46, 53);
            panelMain.Size = new Size(1200, 700);
            panelMain.TabIndex = 0;
            // 
            // panelNavigation
            // 
            panelNavigation.BackColor = Color.White;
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
            label2.Location = new Point(946, 40);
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
            label1.Location = new Point(619, 40);
            label1.Name = "label1";
            label1.Size = new Size(112, 27);
            label1.TabIndex = 9;
            label1.Text = "Client Mgmt";
            label1.Click += label1_Click;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(139, 69, 19);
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
            lblDashboard.Location = new Point(212, 40);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(149, 27);
            lblDashboard.TabIndex = 2;
            lblDashboard.Text = "Admin Dashboard";
            lblDashboard.Click += lblDashboard_Click;
            // 
            // lblPropertyManagement
            // 
            lblPropertyManagement.Cursor = Cursors.Hand;
            lblPropertyManagement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPropertyManagement.ForeColor = Color.FromArgb(44, 62, 107);
            lblPropertyManagement.Location = new Point(367, 40);
            lblPropertyManagement.Name = "lblPropertyManagement";
            lblPropertyManagement.Size = new Size(138, 27);
            lblPropertyManagement.TabIndex = 3;
            lblPropertyManagement.Text = "Property Mgmt";
            lblPropertyManagement.Click += lblPropertyManagement_Click;
            // 
            // lblAgentManagement
            // 
            lblAgentManagement.Cursor = Cursors.Hand;
            lblAgentManagement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgentManagement.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentManagement.Location = new Point(507, 40);
            lblAgentManagement.Name = "lblAgentManagement";
            lblAgentManagement.Size = new Size(127, 27);
            lblAgentManagement.TabIndex = 4;
            lblAgentManagement.Text = "Agent Mgmt";
            lblAgentManagement.Click += lblAgentManagement_Click;
            // 
            // lblReports
            // 
            lblReports.BackColor = Color.FromArgb(245, 240, 230);
            lblReports.Cursor = Cursors.Hand;
            lblReports.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReports.ForeColor = Color.FromArgb(139, 69, 19);
            lblReports.Location = new Point(735, 40);
            lblReports.Name = "lblReports";
            lblReports.Size = new Size(80, 27);
            lblReports.TabIndex = 5;
            lblReports.Text = "Reports";
            lblReports.Click += lblReports_Click;
            // 
            // lblUserManagement
            // 
            lblUserManagement.Cursor = Cursors.Hand;
            lblUserManagement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserManagement.ForeColor = Color.FromArgb(44, 62, 107);
            lblUserManagement.Location = new Point(837, 40);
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
            lblExit.Location = new Point(1097, 40);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(46, 27);
            lblExit.TabIndex = 7;
            lblExit.Text = "Exit";
            lblExit.Click += lblExit_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.White;
            panelContent.Controls.Add(panelSummary);
            panelContent.Controls.Add(panelReportForm);
            panelContent.Controls.Add(panelReportList);
            panelContent.Controls.Add(panelActions);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(46, 53);
            panelContent.Margin = new Padding(3, 4, 3, 4);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1108, 594);
            panelContent.TabIndex = 2;
            // 
            // panelSummary
            // 
            panelSummary.BackColor = Color.FromArgb(139, 69, 19);
            panelSummary.Controls.Add(lblTotalProperties);
            panelSummary.Controls.Add(lblTotalAgents);
            panelSummary.Controls.Add(lblTotalTransactions);
            panelSummary.Controls.Add(lblTotalRevenue);
            panelSummary.Location = new Point(3, 55);
            panelSummary.Margin = new Padding(3, 4, 3, 4);
            panelSummary.Name = "panelSummary";
            panelSummary.Size = new Size(1105, 97);
            panelSummary.TabIndex = 0;
            // 
            // lblTotalProperties
            // 
            lblTotalProperties.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalProperties.ForeColor = Color.White;
            lblTotalProperties.Location = new Point(23, 27);
            lblTotalProperties.Name = "lblTotalProperties";
            lblTotalProperties.Size = new Size(171, 41);
            lblTotalProperties.TabIndex = 0;
            lblTotalProperties.Text = "0 Properties";
            // 
            // lblTotalAgents
            // 
            lblTotalAgents.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalAgents.ForeColor = Color.White;
            lblTotalAgents.Location = new Point(232, 27);
            lblTotalAgents.Name = "lblTotalAgents";
            lblTotalAgents.Size = new Size(173, 41);
            lblTotalAgents.TabIndex = 1;
            lblTotalAgents.Text = "0 Agents";
            // 
            // lblTotalTransactions
            // 
            lblTotalTransactions.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalTransactions.ForeColor = Color.White;
            lblTotalTransactions.Location = new Point(434, 27);
            lblTotalTransactions.Name = "lblTotalTransactions";
            lblTotalTransactions.Size = new Size(193, 41);
            lblTotalTransactions.TabIndex = 2;
            lblTotalTransactions.Text = "0 Transactions";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalRevenue.ForeColor = Color.White;
            lblTotalRevenue.Location = new Point(686, 27);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(408, 41);
            lblTotalRevenue.TabIndex = 3;
            lblTotalRevenue.Text = "Revenue: $0";
            // 
            // panelReportForm
            // 
            panelReportForm.BackColor = Color.White;
            panelReportForm.Controls.Add(lblTitle);
            panelReportForm.Controls.Add(lblReportType);
            panelReportForm.Controls.Add(cmbReportType);
            panelReportForm.Controls.Add(lblDateRange);
            panelReportForm.Controls.Add(dtpStartDate);
            panelReportForm.Controls.Add(dtpEndDate);
            panelReportForm.Controls.Add(btnGenerateReport);
            panelReportForm.Controls.Add(btnExport);
            panelReportForm.Location = new Point(3, 150);
            panelReportForm.Margin = new Padding(3, 4, 3, 4);
            panelReportForm.Name = "panelReportForm";
            panelReportForm.Size = new Size(1105, 198);
            panelReportForm.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(139, 69, 19);
            lblTitle.Location = new Point(23, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(366, 53);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Reports Dashboard";
            // 
            // lblReportType
            // 
            lblReportType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReportType.ForeColor = Color.FromArgb(139, 69, 19);
            lblReportType.Location = new Point(23, 80);
            lblReportType.Name = "lblReportType";
            lblReportType.Size = new Size(114, 40);
            lblReportType.TabIndex = 1;
            lblReportType.Text = "Report Type:";
            // 
            // cmbReportType
            // 
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbReportType.FormattingEnabled = true;
            cmbReportType.Items.AddRange(new object[] { "All Transactions", "Sales Only", "Rentals Only", "By Agent", "By Property Type" });
            cmbReportType.Location = new Point(149, 80);
            cmbReportType.Margin = new Padding(3, 4, 3, 4);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.Size = new Size(228, 36);
            cmbReportType.TabIndex = 2;
            // 
            // lblDateRange
            // 
            lblDateRange.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDateRange.ForeColor = Color.FromArgb(139, 69, 19);
            lblDateRange.Location = new Point(434, 80);
            lblDateRange.Name = "lblDateRange";
            lblDateRange.Size = new Size(114, 40);
            lblDateRange.TabIndex = 3;
            lblDateRange.Text = "Date Range:";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpStartDate.Location = new Point(560, 80);
            dtpStartDate.Margin = new Padding(3, 4, 3, 4);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(171, 34);
            dtpStartDate.TabIndex = 4;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpEndDate.Location = new Point(743, 80);
            dtpEndDate.Margin = new Padding(3, 4, 3, 4);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(171, 34);
            dtpEndDate.TabIndex = 5;
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.BackColor = Color.FromArgb(139, 69, 19);
            btnGenerateReport.Cursor = Cursors.Hand;
            btnGenerateReport.FlatStyle = FlatStyle.Flat;
            btnGenerateReport.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerateReport.ForeColor = Color.White;
            btnGenerateReport.Location = new Point(23, 133);
            btnGenerateReport.Margin = new Padding(3, 4, 3, 4);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(171, 53);
            btnGenerateReport.TabIndex = 6;
            btnGenerateReport.Text = "Generate Report";
            btnGenerateReport.UseVisualStyleBackColor = false;
            btnGenerateReport.Click += btnGenerateReport_Click;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(40, 167, 69);
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(217, 133);
            btnExport.Margin = new Padding(3, 4, 3, 4);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(137, 53);
            btnExport.TabIndex = 7;
            btnExport.Text = "Export CSV";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // panelReportList
            // 
            panelReportList.BackColor = Color.White;
            panelReportList.Controls.Add(lblReportData);
            panelReportList.Controls.Add(dataGridViewReports);
            panelReportList.Location = new Point(0, 344);
            panelReportList.Margin = new Padding(3, 4, 3, 4);
            panelReportList.Name = "panelReportList";
            panelReportList.Size = new Size(1108, 196);
            panelReportList.TabIndex = 2;
            // 
            // lblReportData
            // 
            lblReportData.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReportData.ForeColor = Color.FromArgb(139, 69, 19);
            lblReportData.Location = new Point(23, 13);
            lblReportData.Name = "lblReportData";
            lblReportData.Size = new Size(229, 40);
            lblReportData.TabIndex = 0;
            lblReportData.Text = "Report Data";
            // 
            // dataGridViewReports
            // 
            dataGridViewReports.AllowUserToOrderColumns = true;
            dataGridViewReports.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReports.BackgroundColor = Color.White;
            dataGridViewReports.BorderStyle = BorderStyle.None;
            dataGridViewReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewReports.Location = new Point(23, 60);
            dataGridViewReports.Margin = new Padding(3, 4, 3, 4);
            dataGridViewReports.Name = "dataGridViewReports";
            dataGridViewReports.RowHeadersWidth = 51;
            dataGridViewReports.RowTemplate.Height = 25;
            dataGridViewReports.Size = new Size(1062, 130);
            dataGridViewReports.TabIndex = 1;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.FromArgb(245, 240, 230);
            panelActions.Controls.Add(btnRefresh);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 541);
            panelActions.Margin = new Padding(3, 4, 3, 4);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1108, 53);
            panelActions.TabIndex = 3;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(139, 69, 19);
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
            // Form27
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form27";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reports Dashboard - PropTrack Admin";
            Load += Form27_Load;
            panelMain.ResumeLayout(false);
            panelNavigation.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelSummary.ResumeLayout(false);
            panelReportForm.ResumeLayout(false);
            panelReportList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewReports).EndInit();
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
        private Panel panelReportForm;
        private Label lblTitle;
        private Label lblReportType;
        private ComboBox cmbReportType;
        private Label lblDateRange;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Button btnGenerateReport;
        private Button btnExport;
        private Panel panelReportList;
        private Label lblReportData;
        private DataGridView dataGridViewReports;
        private Panel panelSummary;
        private Label lblTotalProperties;
        private Label lblTotalAgents;
        private Label lblTotalTransactions;
        private Label lblTotalRevenue;
        private Panel panelActions;
        private Button btnRefresh;
        private Label label1;
        private Label label2;
    }
}
