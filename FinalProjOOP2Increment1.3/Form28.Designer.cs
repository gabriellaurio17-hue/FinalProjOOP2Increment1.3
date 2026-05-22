namespace FinalProjOOP2Increment1._3
{
    partial class Form28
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
            panelUserList = new Panel();
            lblUserList = new Label();
            dataGridViewUsers = new DataGridView();
            panelUserForm = new Panel();
            lblTitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblRole = new Label();
            cmbRole = new ComboBox();
            btnAddUser = new Button();
            btnEditUser = new Button();
            btnUpdateUser = new Button();
            btnDeleteUser = new Button();
            btnClear = new Button();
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
            panelMain.SuspendLayout();
            panelUserList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsers).BeginInit();
            panelUserForm.SuspendLayout();
            panelNavigation.SuspendLayout();
            panelContent.SuspendLayout();
            panelActions.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.Controls.Add(panelUserList);
            panelMain.Controls.Add(panelUserForm);
            panelMain.Controls.Add(panelNavigation);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Margin = new Padding(3, 4, 3, 4);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(46, 53, 46, 53);
            panelMain.Size = new Size(1200, 700);
            panelMain.TabIndex = 0;
            // 
            // panelUserList
            // 
            panelUserList.BackColor = Color.FromArgb(255, 255, 255);
            panelUserList.Controls.Add(lblUserList);
            panelUserList.Controls.Add(dataGridViewUsers);
            panelUserList.Location = new Point(46, 357);
            panelUserList.Margin = new Padding(3, 4, 3, 4);
            panelUserList.Name = "panelUserList";
            panelUserList.Size = new Size(1108, 246);
            panelUserList.TabIndex = 1;
            // 
            // lblUserList
            // 
            lblUserList.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserList.ForeColor = Color.FromArgb(123, 63, 0);
            lblUserList.Location = new Point(23, 13);
            lblUserList.Name = "lblUserList";
            lblUserList.Size = new Size(229, 40);
            lblUserList.TabIndex = 0;
            lblUserList.Text = "User List";
            // 
            // dataGridViewUsers
            // 
            dataGridViewUsers.AllowUserToOrderColumns = true;
            dataGridViewUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewUsers.BackgroundColor = Color.FromArgb(255, 255, 255);
            dataGridViewUsers.BorderStyle = BorderStyle.None;
            dataGridViewUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUsers.Location = new Point(23, 50);
            dataGridViewUsers.Margin = new Padding(3, 4, 3, 4);
            dataGridViewUsers.Name = "dataGridViewUsers";
            dataGridViewUsers.RowHeadersWidth = 51;
            dataGridViewUsers.RowTemplate.Height = 25;
            dataGridViewUsers.Size = new Size(1062, 174);
            dataGridViewUsers.TabIndex = 1;
            // 
            // panelUserForm
            // 
            panelUserForm.BackColor = Color.FromArgb(255, 255, 255);
            panelUserForm.Controls.Add(lblTitle);
            panelUserForm.Controls.Add(lblUsername);
            panelUserForm.Controls.Add(txtUsername);
            panelUserForm.Controls.Add(lblRole);
            panelUserForm.Controls.Add(cmbRole);
            panelUserForm.Controls.Add(btnAddUser);
            panelUserForm.Controls.Add(btnEditUser);
            panelUserForm.Controls.Add(btnUpdateUser);
            panelUserForm.Controls.Add(btnDeleteUser);
            panelUserForm.Controls.Add(btnClear);
            panelUserForm.Location = new Point(46, 110);
            panelUserForm.Margin = new Padding(3, 4, 3, 4);
            panelUserForm.Name = "panelUserForm";
            panelUserForm.Size = new Size(1105, 229);
            panelUserForm.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblTitle.Location = new Point(23, 37);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(366, 53);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "User Management";
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.FromArgb(44, 62, 107);
            lblUsername.Location = new Point(23, 107);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(137, 40);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(171, 107);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter username";
            txtUsername.Size = new Size(228, 34);
            txtUsername.TabIndex = 2;
            // 
            // lblRole
            // 
            lblRole.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRole.ForeColor = Color.FromArgb(44, 62, 107);
            lblRole.Location = new Point(434, 107);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(114, 40);
            lblRole.TabIndex = 3;
            lblRole.Text = "Role:";
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Admin", "Agent", "User" });
            cmbRole.Location = new Point(560, 107);
            cmbRole.Margin = new Padding(3, 4, 3, 4);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(171, 36);
            cmbRole.TabIndex = 4;
            // 
            // btnAddUser
            // 
            btnAddUser.BackColor = Color.FromArgb(123, 63, 0);
            btnAddUser.Cursor = Cursors.Hand;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(23, 160);
            btnAddUser.Margin = new Padding(3, 4, 3, 4);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(137, 53);
            btnAddUser.TabIndex = 5;
            btnAddUser.Text = "Add User";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // btnEditUser
            // 
            btnEditUser.BackColor = Color.FromArgb(44, 62, 107);
            btnEditUser.Cursor = Cursors.Hand;
            btnEditUser.FlatStyle = FlatStyle.Flat;
            btnEditUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditUser.ForeColor = Color.White;
            btnEditUser.Location = new Point(166, 160);
            btnEditUser.Margin = new Padding(3, 4, 3, 4);
            btnEditUser.Name = "btnEditUser";
            btnEditUser.Size = new Size(137, 53);
            btnEditUser.TabIndex = 7;
            btnEditUser.Text = "Edit";
            btnEditUser.UseVisualStyleBackColor = false;
            btnEditUser.Click += btnEditUser_Click;
            // 
            // btnUpdateUser
            // 
            btnUpdateUser.BackColor = Color.FromArgb(76, 175, 80);
            btnUpdateUser.Cursor = Cursors.Hand;
            btnUpdateUser.FlatStyle = FlatStyle.Flat;
            btnUpdateUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateUser.ForeColor = Color.White;
            btnUpdateUser.Location = new Point(309, 160);
            btnUpdateUser.Margin = new Padding(3, 4, 3, 4);
            btnUpdateUser.Name = "btnUpdateUser";
            btnUpdateUser.Size = new Size(137, 53);
            btnUpdateUser.TabIndex = 8;
            btnUpdateUser.Text = "Update";
            btnUpdateUser.UseVisualStyleBackColor = false;
            btnUpdateUser.Click += btnUpdateUser_Click;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteUser.Cursor = Cursors.Hand;
            btnDeleteUser.FlatStyle = FlatStyle.Flat;
            btnDeleteUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteUser.ForeColor = Color.White;
            btnDeleteUser.Location = new Point(452, 160);
            btnDeleteUser.Margin = new Padding(3, 4, 3, 4);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(137, 53);
            btnDeleteUser.TabIndex = 9;
            btnDeleteUser.Text = "Delete";
            btnDeleteUser.UseVisualStyleBackColor = false;
            btnDeleteUser.Click += btnDeleteUser_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(250, 247, 240);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(123, 63, 0);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.FromArgb(123, 63, 0);
            btnClear.Location = new Point(994, 26);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(91, 40);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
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
            label2.Location = new Point(937, 40);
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
            label1.Location = new Point(618, 40);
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
            lblPropertyManagement.Location = new Point(367, 40);
            lblPropertyManagement.Name = "lblPropertyManagement";
            lblPropertyManagement.Size = new Size(131, 27);
            lblPropertyManagement.TabIndex = 3;
            lblPropertyManagement.Text = "Property Mgmt";
            lblPropertyManagement.Click += lblPropertyManagement_Click;
            // 
            // lblAgentManagement
            // 
            lblAgentManagement.Cursor = Cursors.Hand;
            lblAgentManagement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgentManagement.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentManagement.Location = new Point(504, 40);
            lblAgentManagement.Name = "lblAgentManagement";
            lblAgentManagement.Size = new Size(108, 27);
            lblAgentManagement.TabIndex = 4;
            lblAgentManagement.Text = "Agent Mgmt";
            lblAgentManagement.Click += lblAgentManagement_Click;
            // 
            // lblReports
            // 
            lblReports.Cursor = Cursors.Hand;
            lblReports.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReports.ForeColor = Color.FromArgb(44, 62, 107);
            lblReports.Location = new Point(736, 40);
            lblReports.Name = "lblReports";
            lblReports.Size = new Size(80, 27);
            lblReports.TabIndex = 5;
            lblReports.Text = "Reports";
            lblReports.Click += lblReports_Click;
            // 
            // lblUserManagement
            // 
            lblUserManagement.BackColor = Color.FromArgb(250, 247, 240);
            lblUserManagement.Cursor = Cursors.Hand;
            lblUserManagement.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserManagement.ForeColor = Color.FromArgb(123, 63, 0);
            lblUserManagement.Location = new Point(822, 40);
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
            lblExit.Location = new Point(1069, 40);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(46, 27);
            lblExit.TabIndex = 7;
            lblExit.Text = "Exit";
            lblExit.Click += lblExit_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.White;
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
            panelActions.BackColor = Color.FromArgb(245, 240, 230);
            panelActions.Controls.Add(btnRefresh);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 541);
            panelActions.Margin = new Padding(3, 4, 3, 4);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1108, 53);
            panelActions.TabIndex = 2;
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
            // Form28
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form28";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User Management - PropTrack Admin";
            Load += Form28_Load;
            panelMain.ResumeLayout(false);
            panelUserList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsers).EndInit();
            panelUserForm.ResumeLayout(false);
            panelUserForm.PerformLayout();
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
        private Panel panelUserForm;
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblRole;
        private ComboBox cmbRole;
        private Button btnAddUser;
        private Button btnEditUser;
        private Button btnUpdateUser;
        private Button btnDeleteUser;
        private Button btnClear;
        private Panel panelUserList;
        private Label lblUserList;
        private DataGridView dataGridViewUsers;
        private Panel panelActions;
        private Button btnRefresh;
        private Label label1;
        private Label label2;
    }
}
