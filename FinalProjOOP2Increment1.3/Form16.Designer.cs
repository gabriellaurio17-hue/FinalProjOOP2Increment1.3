namespace FinalProjOOP2Increment1._3
{
    partial class Form16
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
            panelCards = new Panel();
            cardMyProperties = new Panel();
            lblCard1Icon = new Label();
            lblCard1Title = new Label();
            lblCard1Subtitle = new Label();
            cardStatistics = new Panel();
            lblCard2Icon = new Label();
            lblCard2Title = new Label();
            lblCard2Subtitle = new Label();
            cardProfile = new Panel();
            lblCard3Icon = new Label();
            lblCard3Title = new Label();
            lblCard3Subtitle = new Label();
            cardMessages = new Panel();
            lblCard4Icon = new Label();
            lblCard4Title = new Label();
            lblCard4Subtitle = new Label();
            panelMain.SuspendLayout();
            panelNavigation.SuspendLayout();
            panelCards.SuspendLayout();
            cardMyProperties.SuspendLayout();
            cardStatistics.SuspendLayout();
            cardProfile.SuspendLayout();
            cardMessages.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(250, 247, 240);
            panelMain.Controls.Add(panelNavigation);
            panelMain.Controls.Add(panelCards);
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
            lblMessages.Location = new Point(660, 29);
            lblMessages.Name = "lblMessages";
            lblMessages.Size = new Size(100, 20);
            lblMessages.TabIndex = 9;
            lblMessages.Text = "Messages";
            lblMessages.Click += lblMessages_Click;
            // 
            // lblProfile
            // 
            lblProfile.BackColor = Color.White;
            lblProfile.Cursor = Cursors.Hand;
            lblProfile.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProfile.ForeColor = Color.FromArgb(44, 62, 107);
            lblProfile.Location = new Point(574, 29);
            lblProfile.Name = "lblProfile";
            lblProfile.Size = new Size(80, 20);
            lblProfile.TabIndex = 8;
            lblProfile.Text = "Profile";
            lblProfile.Click += lblProfile_Click;
            // 
            // lblStatistics
            // 
            lblStatistics.BackColor = Color.White;
            lblStatistics.Cursor = Cursors.Hand;
            lblStatistics.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatistics.ForeColor = Color.FromArgb(44, 62, 107);
            lblStatistics.Location = new Point(445, 29);
            lblStatistics.Name = "lblStatistics";
            lblStatistics.Size = new Size(114, 20);
            lblStatistics.TabIndex = 7;
            lblStatistics.Text = "My Statistics";
            lblStatistics.Click += lblStatistics_Click;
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
            // lblHome
            // 
            lblHome.Cursor = Cursors.Hand;
            lblHome.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHome.ForeColor = SystemColors.ControlText;
            lblHome.Location = new Point(200, 30);
            lblHome.Name = "lblHome";
            lblHome.Size = new Size(70, 20);
            lblHome.TabIndex = 1;
            lblHome.Text = "Home";
            // 
            // lblDashboard
            // 
            lblDashboard.BackColor = Color.FromArgb(245, 240, 230);
            lblDashboard.Cursor = Cursors.Hand;
            lblDashboard.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboard.ForeColor = Color.SaddleBrown;
            lblDashboard.Location = new Point(290, 30);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(130, 20);
            lblDashboard.TabIndex = 2;
            lblDashboard.Text = "Dashboard";
            // 
            // lblProperties
            // 
            lblProperties.Cursor = Cursors.Hand;
            lblProperties.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProperties.ForeColor = Color.FromArgb(44, 62, 107);
            lblProperties.Location = new Point(768, 29);
            lblProperties.Name = "lblProperties";
            lblProperties.Size = new Size(120, 20);
            lblProperties.TabIndex = 3;
            lblProperties.Text = "Properties";
            lblProperties.Click += lblProperties_Click;
            // 
            // lblExit
            // 
            lblExit.Cursor = Cursors.Hand;
            lblExit.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExit.Location = new Point(894, 29);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(70, 20);
            lblExit.TabIndex = 5;
            lblExit.Text = "Exit";
            lblExit.Click += lblExit_Click;
            // 
            // panelCards
            // 
            panelCards.BackColor = Color.Transparent;
            panelCards.Controls.Add(cardMyProperties);
            panelCards.Controls.Add(cardStatistics);
            panelCards.Controls.Add(cardProfile);
            panelCards.Controls.Add(cardMessages);
            panelCards.Location = new Point(30, 117);
            panelCards.Name = "panelCards";
            panelCards.Size = new Size(1120, 540);
            panelCards.TabIndex = 1;
            // 
            // cardMyProperties
            // 
            cardMyProperties.BackColor = Color.FromArgb(255, 255, 255);
            cardMyProperties.Controls.Add(lblCard1Icon);
            cardMyProperties.Controls.Add(lblCard1Title);
            cardMyProperties.Controls.Add(lblCard1Subtitle);
            cardMyProperties.Cursor = Cursors.Hand;
            cardMyProperties.Location = new Point(20, 49);
            cardMyProperties.Name = "cardMyProperties";
            cardMyProperties.Size = new Size(520, 220);
            cardMyProperties.TabIndex = 0;
            cardMyProperties.Click += cardMyProperties_Click;
            // 
            // lblCard1Icon
            // 
            lblCard1Icon.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCard1Icon.ForeColor = Color.FromArgb(30, 58, 138);
            lblCard1Icon.Location = new Point(20, 20);
            lblCard1Icon.Name = "lblCard1Icon";
            lblCard1Icon.Size = new Size(80, 80);
            lblCard1Icon.TabIndex = 0;
            lblCard1Icon.Text = "Home";
            // 
            // lblCard1Title
            // 
            lblCard1Title.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCard1Title.ForeColor = Color.FromArgb(123, 63, 0);
            lblCard1Title.Location = new Point(120, 25);
            lblCard1Title.Name = "lblCard1Title";
            lblCard1Title.Size = new Size(294, 55);
            lblCard1Title.TabIndex = 1;
            lblCard1Title.Text = "My Properties";
            // 
            // lblCard1Subtitle
            // 
            lblCard1Subtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCard1Subtitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblCard1Subtitle.Location = new Point(120, 80);
            lblCard1Subtitle.Name = "lblCard1Subtitle";
            lblCard1Subtitle.Size = new Size(350, 60);
            lblCard1Subtitle.TabIndex = 2;
            lblCard1Subtitle.Text = "View and manage your personal property listings";
            // 
            // cardStatistics
            // 
            cardStatistics.BackColor = Color.White;
            cardStatistics.Controls.Add(lblCard2Icon);
            cardStatistics.Controls.Add(lblCard2Title);
            cardStatistics.Controls.Add(lblCard2Subtitle);
            cardStatistics.Cursor = Cursors.Hand;
            cardStatistics.Location = new Point(580, 49);
            cardStatistics.Name = "cardStatistics";
            cardStatistics.Size = new Size(520, 220);
            cardStatistics.TabIndex = 1;
            cardStatistics.Click += cardStatistics_Click;
            // 
            // lblCard2Icon
            // 
            lblCard2Icon.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCard2Icon.ForeColor = Color.FromArgb(20, 184, 166);
            lblCard2Icon.Location = new Point(20, 20);
            lblCard2Icon.Name = "lblCard2Icon";
            lblCard2Icon.Size = new Size(80, 90);
            lblCard2Icon.TabIndex = 0;
            lblCard2Icon.Text = "Chart";
            // 
            // lblCard2Title
            // 
            lblCard2Title.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCard2Title.ForeColor = Color.FromArgb(20, 184, 166);
            lblCard2Title.Location = new Point(120, 40);
            lblCard2Title.Name = "lblCard2Title";
            lblCard2Title.Size = new Size(200, 35);
            lblCard2Title.TabIndex = 1;
            lblCard2Title.Text = "My Statistics";
            // 
            // lblCard2Subtitle
            // 
            lblCard2Subtitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCard2Subtitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblCard2Subtitle.Location = new Point(120, 80);
            lblCard2Subtitle.Name = "lblCard2Subtitle";
            lblCard2Subtitle.Size = new Size(350, 60);
            lblCard2Subtitle.TabIndex = 2;
            lblCard2Subtitle.Text = "View your property portfolio statistics and insights";
            // 
            // cardProfile
            // 
            cardProfile.BackColor = Color.White;
            cardProfile.Controls.Add(lblCard3Icon);
            cardProfile.Controls.Add(lblCard3Title);
            cardProfile.Controls.Add(lblCard3Subtitle);
            cardProfile.Cursor = Cursors.Hand;
            cardProfile.Location = new Point(20, 303);
            cardProfile.Name = "cardProfile";
            cardProfile.Size = new Size(520, 220);
            cardProfile.TabIndex = 2;
            cardProfile.Click += cardProfile_Click;
            // 
            // lblCard3Icon
            // 
            lblCard3Icon.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCard3Icon.ForeColor = Color.FromArgb(245, 158, 11);
            lblCard3Icon.Location = new Point(20, 20);
            lblCard3Icon.Name = "lblCard3Icon";
            lblCard3Icon.Size = new Size(80, 91);
            lblCard3Icon.TabIndex = 0;
            lblCard3Icon.Text = "User";
            // 
            // lblCard3Title
            // 
            lblCard3Title.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCard3Title.ForeColor = Color.FromArgb(245, 158, 11);
            lblCard3Title.Location = new Point(120, 40);
            lblCard3Title.Name = "lblCard3Title";
            lblCard3Title.Size = new Size(200, 50);
            lblCard3Title.TabIndex = 1;
            lblCard3Title.Text = "My Profile";
            // 
            // lblCard3Subtitle
            // 
            lblCard3Subtitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCard3Subtitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblCard3Subtitle.Location = new Point(120, 80);
            lblCard3Subtitle.Name = "lblCard3Subtitle";
            lblCard3Subtitle.Size = new Size(350, 60);
            lblCard3Subtitle.TabIndex = 2;
            lblCard3Subtitle.Text = "Manage your personal account settings and information";
            // 
            // cardMessages
            // 
            cardMessages.BackColor = Color.White;
            cardMessages.Controls.Add(lblCard4Icon);
            cardMessages.Controls.Add(lblCard4Title);
            cardMessages.Controls.Add(lblCard4Subtitle);
            cardMessages.Cursor = Cursors.Hand;
            cardMessages.Location = new Point(580, 303);
            cardMessages.Name = "cardMessages";
            cardMessages.Size = new Size(520, 220);
            cardMessages.TabIndex = 3;
            cardMessages.Click += cardMessages_Click;
            // 
            // lblCard4Icon
            // 
            lblCard4Icon.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCard4Icon.ForeColor = Color.FromArgb(139, 92, 246);
            lblCard4Icon.Location = new Point(20, 20);
            lblCard4Icon.Name = "lblCard4Icon";
            lblCard4Icon.Size = new Size(94, 99);
            lblCard4Icon.TabIndex = 0;
            lblCard4Icon.Text = "Mail";
            // 
            // lblCard4Title
            // 
            lblCard4Title.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCard4Title.ForeColor = Color.FromArgb(139, 92, 246);
            lblCard4Title.Location = new Point(120, 40);
            lblCard4Title.Name = "lblCard4Title";
            lblCard4Title.Size = new Size(200, 35);
            lblCard4Title.TabIndex = 1;
            lblCard4Title.Text = "Messages";
            // 
            // lblCard4Subtitle
            // 
            lblCard4Subtitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCard4Subtitle.ForeColor = Color.FromArgb(44, 62, 107);
            lblCard4Subtitle.Location = new Point(120, 80);
            lblCard4Subtitle.Name = "lblCard4Subtitle";
            lblCard4Subtitle.Size = new Size(350, 60);
            lblCard4Subtitle.TabIndex = 2;
            lblCard4Subtitle.Text = "View your communications and important updates";
            // 
            // Form16
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form16";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PropTrack - User Dashboard";
            panelMain.ResumeLayout(false);
            panelNavigation.ResumeLayout(false);
            panelCards.ResumeLayout(false);
            cardMyProperties.ResumeLayout(false);
            cardStatistics.ResumeLayout(false);
            cardProfile.ResumeLayout(false);
            cardMessages.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Panel panelCards;
        private Panel cardMyProperties;
        private Label lblCard1Icon;
        private Label lblCard1Title;
        private Label lblCard1Subtitle;
        private Panel cardStatistics;
        private Label lblCard2Icon;
        private Label lblCard2Title;
        private Label lblCard2Subtitle;
        private Panel cardProfile;
        private Label lblCard3Icon;
        private Label lblCard3Title;
        private Label lblCard3Subtitle;
        private Panel cardMessages;
        private Label lblCard4Icon;
        private Label lblCard4Title;
        private Label lblCard4Subtitle;
        private Panel panelNavigation;
        private Label lblLogo;
        private Label lblHome;
        private Label lblDashboard;
        private Label lblProperties;
        private Label lblExit;
        private Label lblStatistics;
        private Label lblProfile;
        private Label lblMessages;
    }
}
