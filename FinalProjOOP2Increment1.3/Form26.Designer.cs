namespace FinalProjOOP2Increment1._3
{
    partial class Form26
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
            panelAgentForm = new Panel();
            lblTitle = new Label();
            lblAgentName = new Label();
            txtAgentName = new TextBox();
            lblAgentEmail = new Label();
            txtAgentEmail = new TextBox();
            lblAgentPhone = new Label();
            txtAgentPhone = new TextBox();
            btnAddAgent = new Button();
            btnEditAgent = new Button();
            btnUpdateAgent = new Button();
            btnDeleteAgent = new Button();
            btnClear = new Button();
            panelAgentList = new Panel();
            lblAgentList = new Label();
            dataGridViewAgents = new DataGridView();
            panelContent = new Panel();
            panelActions = new Panel();
            btnRefresh = new Button();
            label3 = new Label();
            panelMain.SuspendLayout();
            panelNavigation.SuspendLayout();
            panelAgentForm.SuspendLayout();
            panelAgentList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAgents).BeginInit();
            panelContent.SuspendLayout();
            panelActions.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.Controls.Add(panelNavigation);
            panelMain.Controls.Add(panelAgentList);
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
            panelNavigation.Paint += panelNavigation_Paint;
            // 
            // label2
            // 
            label2.Cursor = Cursors.Hand;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(44, 62, 107);
            label2.Location = new Point(974, 40);
            label2.Name = "label2";
            label2.Size = new Size(126, 27);
            label2.TabIndex = 10;
            label2.Text = "Analytics";
            // 
            // label1
            // 
            label1.Cursor = Cursors.Hand;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(44, 62, 107);
            label1.Location = new Point(670, 40);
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
            lblPropertyManagement.Location = new Point(379, 40);
            lblPropertyManagement.Name = "lblPropertyManagement";
            lblPropertyManagement.Size = new Size(130, 27);
            lblPropertyManagement.TabIndex = 3;
            lblPropertyManagement.Text = "Property Mgmt";
            lblPropertyManagement.Click += lblPropertyManagement_Click;
            // 
            // lblAgentManagement
            // 
            lblAgentManagement.BackColor = Color.FromArgb(245, 240, 230);
            lblAgentManagement.Cursor = Cursors.Hand;
            lblAgentManagement.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgentManagement.ForeColor = Color.FromArgb(123, 63, 0);
            lblAgentManagement.Location = new Point(515, 40);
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
            lblReports.Location = new Point(788, 40);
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
            lblUserManagement.Location = new Point(864, 40);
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
            lblExit.Location = new Point(1117, 40);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(46, 27);
            lblExit.TabIndex = 7;
            lblExit.Text = "Exit";
            lblExit.Click += lblExit_Click;
            // 
            // panelAgentForm
            // 
            panelAgentForm.BackColor = Color.FromArgb(255, 255, 255);
            panelAgentForm.Controls.Add(lblTitle);
            panelAgentForm.Controls.Add(lblAgentName);
            panelAgentForm.Controls.Add(txtAgentName);
            panelAgentForm.Controls.Add(lblAgentEmail);
            panelAgentForm.Controls.Add(txtAgentEmail);
            panelAgentForm.Controls.Add(lblAgentPhone);
            panelAgentForm.Controls.Add(txtAgentPhone);
            panelAgentForm.Controls.Add(btnAddAgent);
            panelAgentForm.Controls.Add(btnEditAgent);
            panelAgentForm.Controls.Add(btnUpdateAgent);
            panelAgentForm.Controls.Add(btnDeleteAgent);
            panelAgentForm.Controls.Add(btnClear);
            panelAgentForm.Location = new Point(3, 57);
            panelAgentForm.Margin = new Padding(3, 4, 3, 4);
            panelAgentForm.Name = "panelAgentForm";
            panelAgentForm.Size = new Size(1102, 306);
            panelAgentForm.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblTitle.Location = new Point(23, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(423, 53);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Agent Management";
            // 
            // lblAgentName
            // 
            lblAgentName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgentName.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentName.Location = new Point(23, 107);
            lblAgentName.Name = "lblAgentName";
            lblAgentName.Size = new Size(137, 40);
            lblAgentName.TabIndex = 1;
            lblAgentName.Text = "Agent Name:";
            // 
            // txtAgentName
            // 
            txtAgentName.BorderStyle = BorderStyle.FixedSingle;
            txtAgentName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAgentName.Location = new Point(171, 107);
            txtAgentName.Margin = new Padding(3, 4, 3, 4);
            txtAgentName.Name = "txtAgentName";
            txtAgentName.PlaceholderText = "Enter agent name";
            txtAgentName.Size = new Size(228, 34);
            txtAgentName.TabIndex = 2;
            // 
            // lblAgentEmail
            // 
            lblAgentEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgentEmail.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentEmail.Location = new Point(434, 107);
            lblAgentEmail.Name = "lblAgentEmail";
            lblAgentEmail.Size = new Size(114, 40);
            lblAgentEmail.TabIndex = 3;
            lblAgentEmail.Text = "Email:";
            // 
            // txtAgentEmail
            // 
            txtAgentEmail.BorderStyle = BorderStyle.FixedSingle;
            txtAgentEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAgentEmail.Location = new Point(560, 107);
            txtAgentEmail.Margin = new Padding(3, 4, 3, 4);
            txtAgentEmail.Name = "txtAgentEmail";
            txtAgentEmail.PlaceholderText = "Enter agent email";
            txtAgentEmail.Size = new Size(228, 34);
            txtAgentEmail.TabIndex = 4;
            // 
            // lblAgentPhone
            // 
            lblAgentPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgentPhone.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentPhone.Location = new Point(23, 160);
            lblAgentPhone.Name = "lblAgentPhone";
            lblAgentPhone.Size = new Size(137, 40);
            lblAgentPhone.TabIndex = 5;
            lblAgentPhone.Text = "Phone:";
            // 
            // txtAgentPhone
            // 
            txtAgentPhone.BorderStyle = BorderStyle.FixedSingle;
            txtAgentPhone.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAgentPhone.Location = new Point(171, 160);
            txtAgentPhone.Margin = new Padding(3, 4, 3, 4);
            txtAgentPhone.Name = "txtAgentPhone";
            txtAgentPhone.PlaceholderText = "Enter agent phone";
            txtAgentPhone.Size = new Size(228, 34);
            txtAgentPhone.TabIndex = 6;
            // 
            // btnAddAgent
            // 
            btnAddAgent.BackColor = Color.FromArgb(123, 63, 0);
            btnAddAgent.Cursor = Cursors.Hand;
            btnAddAgent.FlatStyle = FlatStyle.Flat;
            btnAddAgent.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddAgent.ForeColor = Color.White;
            btnAddAgent.Location = new Point(23, 213);
            btnAddAgent.Margin = new Padding(3, 4, 3, 4);
            btnAddAgent.Name = "btnAddAgent";
            btnAddAgent.Size = new Size(137, 53);
            btnAddAgent.TabIndex = 7;
            btnAddAgent.Text = "Add Agent";
            btnAddAgent.UseVisualStyleBackColor = false;
            btnAddAgent.Click += btnAddAgent_Click;
            // 
            // btnEditAgent
            // 
            btnEditAgent.BackColor = Color.FromArgb(44, 62, 107);
            btnEditAgent.Cursor = Cursors.Hand;
            btnEditAgent.FlatStyle = FlatStyle.Flat;
            btnEditAgent.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditAgent.ForeColor = Color.White;
            btnEditAgent.Location = new Point(166, 213);
            btnEditAgent.Margin = new Padding(3, 4, 3, 4);
            btnEditAgent.Name = "btnEditAgent";
            btnEditAgent.Size = new Size(137, 53);
            btnEditAgent.TabIndex = 8;
            btnEditAgent.Text = "Edit";
            btnEditAgent.UseVisualStyleBackColor = false;
            btnEditAgent.Click += btnEditAgent_Click;
            // 
            // btnUpdateAgent
            // 
            btnUpdateAgent.BackColor = Color.FromArgb(76, 175, 80);
            btnUpdateAgent.Cursor = Cursors.Hand;
            btnUpdateAgent.FlatStyle = FlatStyle.Flat;
            btnUpdateAgent.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateAgent.ForeColor = Color.White;
            btnUpdateAgent.Location = new Point(309, 213);
            btnUpdateAgent.Margin = new Padding(3, 4, 3, 4);
            btnUpdateAgent.Name = "btnUpdateAgent";
            btnUpdateAgent.Size = new Size(137, 53);
            btnUpdateAgent.TabIndex = 9;
            btnUpdateAgent.Text = "Update";
            btnUpdateAgent.UseVisualStyleBackColor = false;
            btnUpdateAgent.Click += btnUpdateAgent_Click;
            // 
            // btnDeleteAgent
            // 
            btnDeleteAgent.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteAgent.Cursor = Cursors.Hand;
            btnDeleteAgent.FlatStyle = FlatStyle.Flat;
            btnDeleteAgent.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteAgent.ForeColor = Color.White;
            btnDeleteAgent.Location = new Point(452, 213);
            btnDeleteAgent.Margin = new Padding(3, 4, 3, 4);
            btnDeleteAgent.Name = "btnDeleteAgent";
            btnDeleteAgent.Size = new Size(137, 53);
            btnDeleteAgent.TabIndex = 10;
            btnDeleteAgent.Text = "Delete";
            btnDeleteAgent.UseVisualStyleBackColor = false;
            btnDeleteAgent.Click += btnDeleteAgent_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Transparent;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(123, 63, 0);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.FromArgb(123, 63, 0);
            btnClear.Location = new Point(183, 213);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(137, 53);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // panelAgentList
            // 
            panelAgentList.BackColor = Color.FromArgb(255, 255, 255);
            panelAgentList.Controls.Add(label3);
            panelAgentList.Controls.Add(lblAgentList);
            panelAgentList.Controls.Add(panelAgentForm);
            panelAgentList.Controls.Add(dataGridViewAgents);
            panelAgentList.Dock = DockStyle.Fill;
            panelAgentList.Location = new Point(46, 53);
            panelAgentList.Margin = new Padding(3, 4, 3, 4);
            panelAgentList.Name = "panelAgentList";
            panelAgentList.Size = new Size(1108, 594);
            panelAgentList.TabIndex = 1;
            // 
            // lblAgentList
            // 
            lblAgentList.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgentList.ForeColor = Color.FromArgb(123, 63, 0);
            lblAgentList.Location = new Point(23, 13);
            lblAgentList.Name = "lblAgentList";
            lblAgentList.Size = new Size(229, 40);
            lblAgentList.TabIndex = 0;
            lblAgentList.Text = "Agent List";
            // 
            // dataGridViewAgents
            // 
            dataGridViewAgents.AllowUserToOrderColumns = true;
            dataGridViewAgents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewAgents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAgents.BackgroundColor = Color.FromArgb(255, 255, 255);
            dataGridViewAgents.BorderStyle = BorderStyle.None;
            dataGridViewAgents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAgents.Location = new Point(3, 419);
            dataGridViewAgents.Margin = new Padding(3, 4, 3, 4);
            dataGridViewAgents.Name = "dataGridViewAgents";
            dataGridViewAgents.RowHeadersWidth = 51;
            dataGridViewAgents.RowTemplate.Height = 25;
            dataGridViewAgents.Size = new Size(1102, 171);
            dataGridViewAgents.TabIndex = 1;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(255, 255, 255);
            panelContent.Controls.Add(panelActions);
            panelContent.Location = new Point(46, 105);
            panelContent.Margin = new Padding(3, 4, 3, 4);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1090, 495);
            panelContent.TabIndex = 2;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.FromArgb(250, 247, 240);
            panelActions.Controls.Add(btnRefresh);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 442);
            panelActions.Margin = new Padding(3, 4, 3, 4);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1090, 53);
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
            // label3
            // 
            label3.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(123, 63, 0);
            label3.Location = new Point(6, 367);
            label3.Name = "label3";
            label3.Size = new Size(366, 48);
            label3.TabIndex = 2;
            label3.Text = "Agent List";
            // 
            // Form26
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form26";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agent Management - PropTrack Admin";
            Load += Form26_Load;
            panelMain.ResumeLayout(false);
            panelNavigation.ResumeLayout(false);
            panelAgentForm.ResumeLayout(false);
            panelAgentForm.PerformLayout();
            panelAgentList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewAgents).EndInit();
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
        private Panel panelAgentForm;
        private Label lblTitle;
        private Label lblAgentName;
        private TextBox txtAgentName;
        private Label lblAgentEmail;
        private TextBox txtAgentEmail;
        private Label lblAgentPhone;
        private TextBox txtAgentPhone;
        private Button btnAddAgent;
        private Button btnEditAgent;
        private Button btnUpdateAgent;
        private Button btnDeleteAgent;
        private Button btnClear;
        private Panel panelAgentList;
        private Label lblAgentList;
        private DataGridView dataGridViewAgents;
        private Panel panelActions;
        private Button btnRefresh;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
