namespace FinalProjOOP2Increment1._3
{
    partial class Form7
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
            lblLogo = new Label();
            lblWelcome = new Label();
            panelPortals = new Panel();
            panelAdminPortal = new Panel();
            lblAdminTitle = new Label();
            lblAdminDesc = new Label();
            btnAdminAccess = new Button();
            panelAgentPortal = new Panel();
            lblAgentTitle = new Label();
            lblAgentDesc = new Label();
            btnAgentAccess = new Button();
            panelUserPortal = new Panel();
            lblUserTitle = new Label();
            lblUserDesc = new Label();
            btnUserAccess = new Button();
            panelFooter = new Panel();
            lblSupport = new Label();
            lblAbout = new Label();
            btnLogout = new Button();
            panelMain.SuspendLayout();
            panelHeader.SuspendLayout();
            panelPortals.SuspendLayout();
            panelAdminPortal.SuspendLayout();
            panelAgentPortal.SuspendLayout();
            panelUserPortal.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.Controls.Add(panelHeader);
            panelMain.Controls.Add(panelPortals);
            panelMain.Controls.Add(panelFooter);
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
            panelHeader.Controls.Add(lblLogo);
            panelHeader.Controls.Add(lblWelcome);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(40, 40);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1120, 120);
            panelHeader.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(123, 63, 0);
            button1.Image = Properties.Resources.icons8_exit_50;
            button1.Location = new Point(1040, 12);
            button1.Name = "button1";
            button1.Size = new Size(65, 58);
            button1.TabIndex = 1;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(123, 63, 0);
            lblLogo.Location = new Point(20, 20);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(213, 50);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "PropTrack";
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(123, 63, 0);
            lblWelcome.Location = new Point(250, 25);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(450, 40);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Choose Your Portal";
            // 
            // panelPortals
            // 
            panelPortals.BackColor = Color.FromArgb(255, 255, 255);
            panelPortals.Controls.Add(panelAdminPortal);
            panelPortals.Controls.Add(panelAgentPortal);
            panelPortals.Controls.Add(panelUserPortal);
            panelPortals.Location = new Point(40, 160);
            panelPortals.Name = "panelPortals";
            panelPortals.Size = new Size(1120, 470);
            panelPortals.TabIndex = 1;
            panelPortals.Paint += panelPortals_Paint;
            // 
            // panelAdminPortal
            // 
            panelAdminPortal.BackColor = Color.FromArgb(255, 255, 255);
            panelAdminPortal.Controls.Add(lblAdminTitle);
            panelAdminPortal.Controls.Add(lblAdminDesc);
            panelAdminPortal.Controls.Add(btnAdminAccess);
            panelAdminPortal.Cursor = Cursors.Hand;
            panelAdminPortal.Location = new Point(0, 0);
            panelAdminPortal.Name = "panelAdminPortal";
            panelAdminPortal.Size = new Size(394, 470);
            panelAdminPortal.TabIndex = 0;
            panelAdminPortal.Click += panelAdminPortal_Click;
            // 
            // lblAdminTitle
            // 
            lblAdminTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdminTitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblAdminTitle.Location = new Point(20, 20);
            lblAdminTitle.Name = "lblAdminTitle";
            lblAdminTitle.Size = new Size(200, 35);
            lblAdminTitle.TabIndex = 0;
            lblAdminTitle.Text = "👤 ADMIN PORTAL";
            // 
            // lblAdminDesc
            // 
            lblAdminDesc.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdminDesc.ForeColor = Color.FromArgb(44, 62, 107);
            lblAdminDesc.Location = new Point(20, 65);
            lblAdminDesc.Name = "lblAdminDesc";
            lblAdminDesc.Size = new Size(200, 50);
            lblAdminDesc.TabIndex = 1;
            lblAdminDesc.Text = "System Administration & Management";
            lblAdminDesc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAdminAccess
            // 
            btnAdminAccess.BackColor = Color.FromArgb(44, 62, 107);
            btnAdminAccess.Cursor = Cursors.Hand;
            btnAdminAccess.FlatStyle = FlatStyle.Flat;
            btnAdminAccess.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdminAccess.ForeColor = Color.White;
            btnAdminAccess.Location = new Point(20, 130);
            btnAdminAccess.Name = "btnAdminAccess";
            btnAdminAccess.Size = new Size(200, 50);
            btnAdminAccess.TabIndex = 2;
            btnAdminAccess.Text = "Access Admin";
            btnAdminAccess.UseVisualStyleBackColor = false;
            btnAdminAccess.Click += btnAdminAccess_Click;
            // 
            // panelAgentPortal
            // 
            panelAgentPortal.BackColor = Color.FromArgb(255, 255, 255);
            panelAgentPortal.Controls.Add(lblAgentTitle);
            panelAgentPortal.Controls.Add(lblAgentDesc);
            panelAgentPortal.Controls.Add(btnAgentAccess);
            panelAgentPortal.Cursor = Cursors.Hand;
            panelAgentPortal.Location = new Point(392, 0);
            panelAgentPortal.Name = "panelAgentPortal";
            panelAgentPortal.Size = new Size(382, 470);
            panelAgentPortal.TabIndex = 1;
            panelAgentPortal.Click += panelAgentPortal_Click;
            // 
            // lblAgentTitle
            // 
            lblAgentTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgentTitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentTitle.Location = new Point(20, 20);
            lblAgentTitle.Name = "lblAgentTitle";
            lblAgentTitle.Size = new Size(200, 35);
            lblAgentTitle.TabIndex = 0;
            lblAgentTitle.Text = "🏢 AGENT PORTAL";
            // 
            // lblAgentDesc
            // 
            lblAgentDesc.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgentDesc.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentDesc.Location = new Point(20, 65);
            lblAgentDesc.Name = "lblAgentDesc";
            lblAgentDesc.Size = new Size(200, 50);
            lblAgentDesc.TabIndex = 1;
            lblAgentDesc.Text = "Property Management & Listings";
            lblAgentDesc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAgentAccess
            // 
            btnAgentAccess.BackColor = Color.FromArgb(44, 62, 107);
            btnAgentAccess.Cursor = Cursors.Hand;
            btnAgentAccess.FlatStyle = FlatStyle.Flat;
            btnAgentAccess.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgentAccess.ForeColor = Color.White;
            btnAgentAccess.Location = new Point(20, 130);
            btnAgentAccess.Name = "btnAgentAccess";
            btnAgentAccess.Size = new Size(200, 50);
            btnAgentAccess.TabIndex = 2;
            btnAgentAccess.Text = "Access Agent";
            btnAgentAccess.UseVisualStyleBackColor = false;
            btnAgentAccess.Click += btnAgentAccess_Click;
            // 
            // panelUserPortal
            // 
            panelUserPortal.BackColor = Color.FromArgb(255, 255, 255);
            panelUserPortal.Controls.Add(lblUserTitle);
            panelUserPortal.Controls.Add(lblUserDesc);
            panelUserPortal.Controls.Add(btnUserAccess);
            panelUserPortal.Cursor = Cursors.Hand;
            panelUserPortal.Location = new Point(770, 0);
            panelUserPortal.Name = "panelUserPortal";
            panelUserPortal.Size = new Size(350, 470);
            panelUserPortal.TabIndex = 2;
            panelUserPortal.Click += panelUserPortal_Click;
            // 
            // lblUserTitle
            // 
            lblUserTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserTitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblUserTitle.Location = new Point(20, 20);
            lblUserTitle.Name = "lblUserTitle";
            lblUserTitle.Size = new Size(200, 35);
            lblUserTitle.TabIndex = 0;
            lblUserTitle.Text = "👤 USER PORTAL";
            // 
            // lblUserDesc
            // 
            lblUserDesc.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserDesc.ForeColor = Color.FromArgb(44, 62, 107);
            lblUserDesc.Location = new Point(20, 65);
            lblUserDesc.Name = "lblUserDesc";
            lblUserDesc.Size = new Size(200, 50);
            lblUserDesc.TabIndex = 1;
            lblUserDesc.Text = "Browse Properties & Search";
            lblUserDesc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnUserAccess
            // 
            btnUserAccess.BackColor = Color.FromArgb(44, 62, 107);
            btnUserAccess.Cursor = Cursors.Hand;
            btnUserAccess.FlatStyle = FlatStyle.Flat;
            btnUserAccess.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUserAccess.ForeColor = Color.White;
            btnUserAccess.Location = new Point(20, 130);
            btnUserAccess.Name = "btnUserAccess";
            btnUserAccess.Size = new Size(200, 50);
            btnUserAccess.TabIndex = 2;
            btnUserAccess.Text = "Access User";
            btnUserAccess.UseVisualStyleBackColor = false;
            btnUserAccess.Click += btnUserAccess_Click;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.Transparent;
            panelFooter.Controls.Add(lblSupport);
            panelFooter.Controls.Add(lblAbout);
            panelFooter.Controls.Add(btnLogout);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(40, 620);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(1120, 40);
            panelFooter.TabIndex = 2;
            // 
            // lblSupport
            // 
            lblSupport.Cursor = Cursors.Hand;
            lblSupport.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSupport.ForeColor = Color.SaddleBrown;
            lblSupport.Location = new Point(0, 10);
            lblSupport.Name = "lblSupport";
            lblSupport.Size = new Size(100, 20);
            lblSupport.TabIndex = 0;
            lblSupport.Text = "📞 Support";
            lblSupport.Click += lblSupport_Click;
            // 
            // lblAbout
            // 
            lblAbout.Cursor = Cursors.Hand;
            lblAbout.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAbout.ForeColor = Color.SaddleBrown;
            lblAbout.Location = new Point(120, 10);
            lblAbout.Name = "lblAbout";
            lblAbout.Size = new Size(100, 20);
            lblAbout.TabIndex = 1;
            lblAbout.Text = "ℹ️ About";
            lblAbout.Click += lblAbout_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(123, 63, 0);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(250, 10);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 25);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "🚪 Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Visible = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // Form7
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form7";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PropTrack - Navigation Hub";
            panelMain.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelPortals.ResumeLayout(false);
            panelAdminPortal.ResumeLayout(false);
            panelAgentPortal.ResumeLayout(false);
            panelUserPortal.ResumeLayout(false);
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Panel panelHeader;
        private Label lblLogo;
        private Label lblWelcome;
        private Panel panelPortals;
        private Panel panelAdminPortal;
        private Panel panelAgentPortal;
        private Panel panelUserPortal;
        private Label lblAdminTitle;
        private Label lblAdminDesc;
        private Button btnAdminAccess;
        private Label lblAgentTitle;
        private Label lblAgentDesc;
        private Button btnAgentAccess;
        private Label lblUserTitle;
        private Label lblUserDesc;
        private Button btnUserAccess;
        private Panel panelFooter;
        private Label lblSupport;
        private Label lblAbout;
        private Button btnLogout;
        private Button button1;
    }
}