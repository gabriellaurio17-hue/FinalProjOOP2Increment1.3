namespace FinalProjOOP2Increment1._3
{
    partial class Form32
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
            lblClientManagement = new Label();
            lblReports = new Label();
            lblUserManagement = new Label();
            lblExit = new Label();
            panelContent = new Panel();
            lblTitle = new Label();
            panelClientForm = new Panel();
            panelSearchFilter = new Panel();
            txtSearch = new TextBox();
            lblSearch = new Label();
            btnSearch = new Button();
            cmbFilterType = new ComboBox();
            lblFilterType = new Label();
            dataGridViewClients = new DataGridView();
            panelActions = new Panel();
            btnEditClient = new Button();
            btnDeleteClient = new Button();
            btnRefresh = new Button();
            panelMain.SuspendLayout();
            panelNavigation.SuspendLayout();
            panelContent.SuspendLayout();
            panelClientForm.SuspendLayout();
            panelSearchFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewClients).BeginInit();
            panelActions.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(255, 255, 255);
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
            panelNavigation.Controls.Add(label2);
            panelNavigation.Controls.Add(label1);
            panelNavigation.Controls.Add(lblLogo);
            panelNavigation.Controls.Add(lblDashboard);
            panelNavigation.Controls.Add(lblPropertyManagement);
            panelNavigation.Controls.Add(lblAgentManagement);
            panelNavigation.Controls.Add(lblClientManagement);
            panelNavigation.Controls.Add(lblReports);
            panelNavigation.Controls.Add(lblUserManagement);
            panelNavigation.Controls.Add(lblExit);
            panelNavigation.Location = new Point(0, 0);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.Size = new Size(1200, 80);
            panelNavigation.TabIndex = 1;
            // 
            // label2
            // 
            label2.Cursor = Cursors.Hand;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(44, 62, 107);
            label2.Location = new Point(986, 37);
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
            label1.Location = new Point(1118, 37);
            label1.Name = "label1";
            label1.Size = new Size(70, 20);
            label1.TabIndex = 9;
            label1.Text = "Exit";
            label1.Click += label1_Click;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(123, 63, 0);
            lblLogo.Location = new Point(22, 25);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(158, 42);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "PropTrack";
            // 
            // lblDashboard
            // 
            lblDashboard.Cursor = Cursors.Hand;
            lblDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDashboard.ForeColor = Color.FromArgb(44, 62, 107);
            lblDashboard.Location = new Point(200, 37);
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
            lblPropertyManagement.Location = new Point(355, 37);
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
            lblAgentManagement.Location = new Point(510, 37);
            lblAgentManagement.Name = "lblAgentManagement";
            lblAgentManagement.Size = new Size(137, 27);
            lblAgentManagement.TabIndex = 4;
            lblAgentManagement.Text = "Agent Mgmt";
            lblAgentManagement.Click += lblAgentManagement_Click;
            // 
            // lblClientManagement
            // 
            lblClientManagement.BackColor = Color.FromArgb(250, 247, 240);
            lblClientManagement.Cursor = Cursors.Hand;
            lblClientManagement.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClientManagement.ForeColor = Color.FromArgb(123, 63, 0);
            lblClientManagement.Location = new Point(644, 37);
            lblClientManagement.Name = "lblClientManagement";
            lblClientManagement.Size = new Size(137, 27);
            lblClientManagement.TabIndex = 5;
            lblClientManagement.Text = "Client Mgmt";
            lblClientManagement.Click += lblClientManagement_Click;
            // 
            // lblReports
            // 
            lblReports.Cursor = Cursors.Hand;
            lblReports.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReports.ForeColor = Color.FromArgb(44, 62, 107);
            lblReports.Location = new Point(798, 37);
            lblReports.Name = "lblReports";
            lblReports.Size = new Size(80, 27);
            lblReports.TabIndex = 6;
            lblReports.Text = "Reports";
            lblReports.Click += lblReports_Click;
            // 
            // lblUserManagement
            // 
            lblUserManagement.Cursor = Cursors.Hand;
            lblUserManagement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserManagement.ForeColor = Color.FromArgb(44, 62, 107);
            lblUserManagement.Location = new Point(884, 37);
            lblUserManagement.Name = "lblUserManagement";
            lblUserManagement.Size = new Size(126, 27);
            lblUserManagement.TabIndex = 7;
            lblUserManagement.Text = "User Mgmt";
            lblUserManagement.Click += lblUserManagement_Click;
            // 
            // lblExit
            // 
            lblExit.Cursor = Cursors.Hand;
            lblExit.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExit.ForeColor = Color.FromArgb(44, 62, 107);
            lblExit.Location = new Point(1210, 40);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(46, 27);
            lblExit.TabIndex = 8;
            lblExit.Text = "Exit";
            lblExit.Click += lblExit_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.Transparent;
            panelContent.Controls.Add(lblTitle);
            panelContent.Controls.Add(panelClientForm);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(40, 40);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1120, 620);
            panelContent.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblTitle.Location = new Point(0, 42);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(382, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Client Management";
            // 
            // panelClientForm
            // 
            panelClientForm.BackColor = Color.FromArgb(255, 255, 255);
            panelClientForm.Controls.Add(panelSearchFilter);
            panelClientForm.Controls.Add(dataGridViewClients);
            panelClientForm.Controls.Add(panelActions);
            panelClientForm.Location = new Point(0, 80);
            panelClientForm.Name = "panelClientForm";
            panelClientForm.Size = new Size(1120, 540);
            panelClientForm.TabIndex = 1;
            // 
            // panelSearchFilter
            // 
            panelSearchFilter.BackColor = Color.FromArgb(250, 247, 240);
            panelSearchFilter.Controls.Add(txtSearch);
            panelSearchFilter.Controls.Add(lblSearch);
            panelSearchFilter.Controls.Add(btnSearch);
            panelSearchFilter.Controls.Add(cmbFilterType);
            panelSearchFilter.Controls.Add(lblFilterType);
            panelSearchFilter.Dock = DockStyle.Top;
            panelSearchFilter.Location = new Point(0, 0);
            panelSearchFilter.Name = "panelSearchFilter";
            panelSearchFilter.Size = new Size(1120, 60);
            panelSearchFilter.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(150, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 34);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.FromArgb(44, 62, 107);
            lblSearch.Location = new Point(50, 20);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(80, 25);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search:";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(44, 62, 107);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(360, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 40);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // cmbFilterType
            // 
            cmbFilterType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbFilterType.FormattingEnabled = true;
            cmbFilterType.Items.AddRange(new object[] { "All Clients", "Buy", "Rent" });
            cmbFilterType.Location = new Point(550, 15);
            cmbFilterType.Name = "cmbFilterType";
            cmbFilterType.Size = new Size(200, 36);
            cmbFilterType.TabIndex = 3;
            cmbFilterType.SelectedIndexChanged += cmbFilterType_SelectedIndexChanged;
            // 
            // lblFilterType
            // 
            lblFilterType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFilterType.ForeColor = Color.FromArgb(44, 62, 107);
            lblFilterType.Location = new Point(470, 20);
            lblFilterType.Name = "lblFilterType";
            lblFilterType.Size = new Size(60, 25);
            lblFilterType.TabIndex = 2;
            lblFilterType.Text = "Type:";
            // 
            // dataGridViewClients
            // 
            dataGridViewClients.AllowUserToOrderColumns = true;
            dataGridViewClients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewClients.BackgroundColor = Color.FromArgb(255, 255, 255);
            dataGridViewClients.BorderStyle = BorderStyle.None;
            dataGridViewClients.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewClients.Location = new Point(20, 70);
            dataGridViewClients.Name = "dataGridViewClients";
            dataGridViewClients.RowHeadersVisible = false;
            dataGridViewClients.RowHeadersWidth = 51;
            dataGridViewClients.RowTemplate.Height = 35;
            dataGridViewClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewClients.Size = new Size(1080, 350);
            dataGridViewClients.TabIndex = 1;
            dataGridViewClients.CellClick += dataGridViewClients_CellClick;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.Transparent;
            panelActions.Controls.Add(btnEditClient);
            panelActions.Controls.Add(btnDeleteClient);
            panelActions.Controls.Add(btnRefresh);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 460);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1120, 80);
            panelActions.TabIndex = 2;
            // 
            // btnEditClient
            // 
            btnEditClient.BackColor = Color.FromArgb(44, 62, 107);
            btnEditClient.Cursor = Cursors.Hand;
            btnEditClient.Enabled = false;
            btnEditClient.FlatStyle = FlatStyle.Flat;
            btnEditClient.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditClient.ForeColor = Color.White;
            btnEditClient.Location = new Point(20, 20);
            btnEditClient.Name = "btnEditClient";
            btnEditClient.Size = new Size(150, 40);
            btnEditClient.TabIndex = 1;
            btnEditClient.Text = "Edit Client";
            btnEditClient.UseVisualStyleBackColor = false;
            btnEditClient.Click += btnEditClient_Click;
            // 
            // btnDeleteClient
            // 
            btnDeleteClient.BackColor = Color.FromArgb(44, 62, 107);
            btnDeleteClient.Cursor = Cursors.Hand;
            btnDeleteClient.Enabled = false;
            btnDeleteClient.FlatStyle = FlatStyle.Flat;
            btnDeleteClient.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteClient.ForeColor = Color.White;
            btnDeleteClient.Location = new Point(188, 20);
            btnDeleteClient.Name = "btnDeleteClient";
            btnDeleteClient.Size = new Size(150, 40);
            btnDeleteClient.TabIndex = 2;
            btnDeleteClient.Text = "Delete Client";
            btnDeleteClient.UseVisualStyleBackColor = false;
            btnDeleteClient.Click += btnDeleteClient_Click;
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
            // Form32
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form32";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PropTrack - Client Management";
            panelMain.ResumeLayout(false);
            panelNavigation.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelClientForm.ResumeLayout(false);
            panelSearchFilter.ResumeLayout(false);
            panelSearchFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewClients).EndInit();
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
        private Label lblClientManagement;
        private Label lblReports;
        private Label lblUserManagement;
        private Label lblExit;
        private Panel panelContent;
        private Label lblTitle;
        private Panel panelClientForm;
        private Panel panelSearchFilter;
        private TextBox txtSearch;
        private Label lblSearch;
        private Button btnSearch;
        private ComboBox cmbFilterType;
        private Label lblFilterType;
        private DataGridView dataGridViewClients;
        private Panel panelActions;
        private Button btnEditClient;
        private Button btnDeleteClient;
        private Button btnRefresh;
        private Label label1;
        private Label label2;
    }
}
