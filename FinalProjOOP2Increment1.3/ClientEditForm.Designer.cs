namespace FinalProjOOP2Increment1._3
{
    partial class ClientEditForm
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
            lblClientId = new Label();
            txtClientId = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblBudgetRange = new Label();
            txtBudgetRange = new TextBox();
            lblClientType = new Label();
            cmbClientType = new ComboBox();
            panelActions = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            panelMain.SuspendLayout();
            panelNavigation.SuspendLayout();
            panelContent.SuspendLayout();
            panelClientForm.SuspendLayout();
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
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(40);
            panelMain.Size = new Size(1200, 700);
            panelMain.TabIndex = 0;
            panelMain.Paint += panelMain_Paint;
            // 
            // panelNavigation
            // 
            panelNavigation.BackColor = Color.White;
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
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(139, 69, 19);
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
            lblDashboard.Location = new Point(331, 40);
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
            lblPropertyManagement.Location = new Point(503, 40);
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
            lblAgentManagement.Location = new Point(686, 40);
            lblAgentManagement.Name = "lblAgentManagement";
            lblAgentManagement.Size = new Size(137, 27);
            lblAgentManagement.TabIndex = 4;
            lblAgentManagement.Text = "Agent Mgmt";
            lblAgentManagement.Click += lblAgentManagement_Click;
            // 
            // lblClientManagement
            // 
            lblClientManagement.Cursor = Cursors.Hand;
            lblClientManagement.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClientManagement.ForeColor = Color.FromArgb(139, 69, 19);
            lblClientManagement.Location = new Point(836, 40);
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
            lblReports.Location = new Point(986, 40);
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
            lblUserManagement.Location = new Point(1076, 40);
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
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.SaddleBrown;
            lblTitle.Location = new Point(0, 37);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Edit Client";
            // 
            // panelClientForm
            // 
            panelClientForm.BackColor = Color.White;
            panelClientForm.Controls.Add(lblClientId);
            panelClientForm.Controls.Add(txtClientId);
            panelClientForm.Controls.Add(lblFullName);
            panelClientForm.Controls.Add(txtFullName);
            panelClientForm.Controls.Add(lblBudgetRange);
            panelClientForm.Controls.Add(txtBudgetRange);
            panelClientForm.Controls.Add(lblClientType);
            panelClientForm.Controls.Add(cmbClientType);
            panelClientForm.Controls.Add(panelActions);
            panelClientForm.Dock = DockStyle.Fill;
            panelClientForm.Location = new Point(0, 0);
            panelClientForm.Name = "panelClientForm";
            panelClientForm.Size = new Size(1120, 620);
            panelClientForm.TabIndex = 1;
            // 
            // lblClientId
            // 
            lblClientId.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClientId.ForeColor = Color.FromArgb(50, 50, 50);
            lblClientId.Location = new Point(50, 30);
            lblClientId.Name = "lblClientId";
            lblClientId.Size = new Size(120, 25);
            lblClientId.TabIndex = 0;
            lblClientId.Text = "Client ID:";
            // 
            // txtClientId
            // 
            txtClientId.Enabled = false;
            txtClientId.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClientId.Location = new Point(200, 25);
            txtClientId.Name = "txtClientId";
            txtClientId.ReadOnly = true;
            txtClientId.Size = new Size(100, 34);
            txtClientId.TabIndex = 1;
            // 
            // lblFullName
            // 
            lblFullName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.FromArgb(50, 50, 50);
            lblFullName.Location = new Point(50, 80);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(120, 25);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name:";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullName.Location = new Point(200, 75);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(400, 34);
            txtFullName.TabIndex = 3;
            // 
            // lblBudgetRange
            // 
            lblBudgetRange.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBudgetRange.ForeColor = Color.FromArgb(50, 50, 50);
            lblBudgetRange.Location = new Point(50, 130);
            lblBudgetRange.Name = "lblBudgetRange";
            lblBudgetRange.Size = new Size(120, 25);
            lblBudgetRange.TabIndex = 4;
            lblBudgetRange.Text = "Budget Range:";
            // 
            // txtBudgetRange
            // 
            txtBudgetRange.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBudgetRange.Location = new Point(200, 125);
            txtBudgetRange.Name = "txtBudgetRange";
            txtBudgetRange.Size = new Size(400, 34);
            txtBudgetRange.TabIndex = 5;
            // 
            // lblClientType
            // 
            lblClientType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClientType.ForeColor = Color.FromArgb(50, 50, 50);
            lblClientType.Location = new Point(50, 190);
            lblClientType.Name = "lblClientType";
            lblClientType.Size = new Size(120, 25);
            lblClientType.TabIndex = 8;
            lblClientType.Text = "Client Type:";
            lblClientType.Click += lblClientType_Click;
            // 
            // cmbClientType
            // 
            cmbClientType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClientType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbClientType.FormattingEnabled = true;
            cmbClientType.Items.AddRange(new object[] { "Buyer", "Renter" });
            cmbClientType.Location = new Point(200, 179);
            cmbClientType.Name = "cmbClientType";
            cmbClientType.Size = new Size(250, 36);
            cmbClientType.TabIndex = 9;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.Transparent;
            panelActions.Controls.Add(btnSave);
            panelActions.Controls.Add(btnCancel);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 540);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1120, 80);
            panelActions.TabIndex = 10;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 20);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 40);
            btnSave.TabIndex = 0;
            btnSave.Text = "Update Client";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(220, 53, 69);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(190, 20);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 40);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // ClientEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 240, 230);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ClientEditForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PropTrack - Edit Client";
            panelMain.ResumeLayout(false);
            panelNavigation.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelClientForm.ResumeLayout(false);
            panelClientForm.PerformLayout();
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
        private Label lblClientId;
        private TextBox txtClientId;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblBudgetRange;
        private TextBox txtBudgetRange;
        private Label lblClientType;
        private ComboBox cmbClientType;
        private Panel panelActions;
        private Button btnSave;
        private Button btnCancel;
    }
}
