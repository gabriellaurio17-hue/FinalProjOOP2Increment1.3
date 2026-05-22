namespace FinalProjOOP2Increment1._3
{
    partial class Form19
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
            panelWelcome = new Panel();
            lblWelcomeTitle = new Label();
            lblAgentName = new Label();
            lblAgentStats = new Label();
            panelActions = new Panel();
            panel2 = new Panel();
            lblRecentTransactionsTitle = new Label();
            transactionCard3 = new Panel();
            trans3Property = new Label();
            trans3Amount = new Label();
            trans3Date = new Label();
            transactionCard2 = new Panel();
            trans2Property = new Label();
            trans2Amount = new Label();
            trans2Date = new Label();
            transactionCard1 = new Panel();
            trans1Property = new Label();
            trans1Amount = new Label();
            trans1Date = new Label();
            panel1 = new Panel();
            lblRecentInquiriesTitle = new Label();
            inquiryCard3 = new Panel();
            inquiry3ClientID = new Label();
            inquiry3Notes = new Label();
            inquiry3Status = new Label();
            inquiryCard2 = new Panel();
            inquiry2ClientID = new Label();
            inquiry2Notes = new Label();
            inquiry2Status = new Label();
            inquiryCard1 = new Panel();
            inquiry1ClientID = new Label();
            inquiry1Notes = new Label();
            inquiry1Status = new Label();
            btnViewProperties = new Button();
            btnRecordInquiry = new Button();
            btnProcessTransaction = new Button();
            panelMain.SuspendLayout();
            panelNavigation.SuspendLayout();
            panelContent.SuspendLayout();
            panelWelcome.SuspendLayout();
            panelActions.SuspendLayout();
            panel2.SuspendLayout();
            transactionCard3.SuspendLayout();
            transactionCard2.SuspendLayout();
            transactionCard1.SuspendLayout();
            panel1.SuspendLayout();
            inquiryCard3.SuspendLayout();
            inquiryCard2.SuspendLayout();
            inquiryCard1.SuspendLayout();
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
            label1.TabIndex = 7;
            label1.Text = "Messages";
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
            // lblHome
            // 
            lblHome.Cursor = Cursors.Hand;
            lblHome.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHome.ForeColor = Color.FromArgb(44, 62, 107);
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
            lblDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboard.ForeColor = Color.FromArgb(123, 63, 0);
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
            lblInquiries.ForeColor = Color.FromArgb(44, 62, 107);
            lblInquiries.Location = new Point(580, 30);
            lblInquiries.Name = "lblInquiries";
            lblInquiries.Size = new Size(100, 20);
            lblInquiries.TabIndex = 4;
            lblInquiries.Text = "Inquiries";
            // 
            // lblTransactions
            // 
            lblTransactions.Cursor = Cursors.Hand;
            lblTransactions.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTransactions.ForeColor = Color.FromArgb(44, 62, 107);
            lblTransactions.Location = new Point(700, 30);
            lblTransactions.Name = "lblTransactions";
            lblTransactions.Size = new Size(120, 20);
            lblTransactions.TabIndex = 5;
            lblTransactions.Text = "Transactions";
            lblTransactions.Click += lblTransactions_Click;
            // 
            // lblExit
            // 
            lblExit.Cursor = Cursors.Hand;
            lblExit.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExit.ForeColor = Color.FromArgb(44, 62, 107);
            lblExit.Location = new Point(1050, 29);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(70, 20);
            lblExit.TabIndex = 6;
            lblExit.Text = "Exit";
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.Transparent;
            panelContent.Controls.Add(panelWelcome);
            panelContent.Controls.Add(panelActions);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(40, 40);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1120, 620);
            panelContent.TabIndex = 2;
            // 
            // panelWelcome
            // 
            panelWelcome.BackColor = Color.FromArgb(255, 255, 255);
            panelWelcome.Controls.Add(lblWelcomeTitle);
            panelWelcome.Controls.Add(lblAgentName);
            panelWelcome.Controls.Add(lblAgentStats);
            panelWelcome.Location = new Point(0, 30);
            panelWelcome.Name = "panelWelcome";
            panelWelcome.Padding = new Padding(30);
            panelWelcome.Size = new Size(1120, 170);
            panelWelcome.TabIndex = 0;
            // 
            // lblWelcomeTitle
            // 
            lblWelcomeTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcomeTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblWelcomeTitle.Location = new Point(30, 20);
            lblWelcomeTitle.Name = "lblWelcomeTitle";
            lblWelcomeTitle.Size = new Size(400, 60);
            lblWelcomeTitle.TabIndex = 0;
            lblWelcomeTitle.Text = "Agent Dashboard";
            // 
            // lblAgentName
            // 
            lblAgentName.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgentName.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentName.Location = new Point(30, 80);
            lblAgentName.Name = "lblAgentName";
            lblAgentName.Size = new Size(400, 40);
            lblAgentName.TabIndex = 1;
            lblAgentName.Text = "Welcome, Agent Name";
            // 
            // lblAgentStats
            // 
            lblAgentStats.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgentStats.ForeColor = Color.FromArgb(44, 62, 107);
            lblAgentStats.Location = new Point(30, 120);
            lblAgentStats.Name = "lblAgentStats";
            lblAgentStats.Size = new Size(500, 32);
            lblAgentStats.TabIndex = 2;
            lblAgentStats.Text = "Properties: 0 | Inquiries: 0 | Transactions: 0";
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.Transparent;
            panelActions.Controls.Add(panel2);
            panelActions.Controls.Add(panel1);
            panelActions.Controls.Add(btnViewProperties);
            panelActions.Controls.Add(btnRecordInquiry);
            panelActions.Controls.Add(btnProcessTransaction);
            panelActions.Location = new Point(0, 220);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1120, 400);
            panelActions.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblRecentTransactionsTitle);
            panel2.Controls.Add(transactionCard3);
            panel2.Controls.Add(transactionCard2);
            panel2.Controls.Add(transactionCard1);
            panel2.Location = new Point(436, 140);
            panel2.Name = "panel2";
            panel2.Size = new Size(394, 235);
            panel2.TabIndex = 4;
            // 
            // lblRecentTransactionsTitle
            // 
            lblRecentTransactionsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentTransactionsTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblRecentTransactionsTitle.Location = new Point(10, 5);
            lblRecentTransactionsTitle.Name = "lblRecentTransactionsTitle";
            lblRecentTransactionsTitle.Size = new Size(230, 25);
            lblRecentTransactionsTitle.TabIndex = 0;
            lblRecentTransactionsTitle.Text = "Recent Transactions";
            // 
            // transactionCard3
            // 
            transactionCard3.BackColor = Color.White;
            transactionCard3.Controls.Add(trans3Property);
            transactionCard3.Controls.Add(trans3Amount);
            transactionCard3.Controls.Add(trans3Date);
            transactionCard3.Location = new Point(250, 35);
            transactionCard3.Name = "transactionCard3";
            transactionCard3.Size = new Size(110, 60);
            transactionCard3.TabIndex = 3;
            // 
            // trans3Property
            // 
            trans3Property.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            trans3Property.ForeColor = Color.FromArgb(44, 62, 107);
            trans3Property.Location = new Point(5, 5);
            trans3Property.Name = "trans3Property";
            trans3Property.Size = new Size(100, 20);
            trans3Property.TabIndex = 0;
            trans3Property.Text = "No Data";
            // 
            // trans3Amount
            // 
            trans3Amount.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            trans3Amount.ForeColor = Color.FromArgb(128, 128, 128);
            trans3Amount.Location = new Point(5, 25);
            trans3Amount.Name = "trans3Amount";
            trans3Amount.Size = new Size(100, 15);
            trans3Amount.TabIndex = 1;
            trans3Amount.Text = "N/A";
            // 
            // trans3Date
            // 
            trans3Date.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 0);
            trans3Date.ForeColor = Color.FromArgb(128, 128, 128);
            trans3Date.Location = new Point(5, 42);
            trans3Date.Name = "trans3Date";
            trans3Date.Size = new Size(100, 15);
            trans3Date.TabIndex = 2;
            trans3Date.Text = "N/A";
            // 
            // transactionCard2
            // 
            transactionCard2.BackColor = Color.White;
            transactionCard2.Controls.Add(trans2Property);
            transactionCard2.Controls.Add(trans2Amount);
            transactionCard2.Controls.Add(trans2Date);
            transactionCard2.Location = new Point(130, 35);
            transactionCard2.Name = "transactionCard2";
            transactionCard2.Size = new Size(110, 60);
            transactionCard2.TabIndex = 2;
            // 
            // trans2Property
            // 
            trans2Property.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            trans2Property.ForeColor = Color.FromArgb(44, 62, 107);
            trans2Property.Location = new Point(5, 5);
            trans2Property.Name = "trans2Property";
            trans2Property.Size = new Size(100, 20);
            trans2Property.TabIndex = 0;
            trans2Property.Text = "No Data";
            // 
            // trans2Amount
            // 
            trans2Amount.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            trans2Amount.ForeColor = Color.FromArgb(128, 128, 128);
            trans2Amount.Location = new Point(5, 25);
            trans2Amount.Name = "trans2Amount";
            trans2Amount.Size = new Size(100, 15);
            trans2Amount.TabIndex = 1;
            trans2Amount.Text = "N/A";
            // 
            // trans2Date
            // 
            trans2Date.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 0);
            trans2Date.ForeColor = Color.FromArgb(128, 128, 128);
            trans2Date.Location = new Point(5, 42);
            trans2Date.Name = "trans2Date";
            trans2Date.Size = new Size(100, 15);
            trans2Date.TabIndex = 2;
            trans2Date.Text = "N/A";
            // 
            // transactionCard1
            // 
            transactionCard1.BackColor = Color.White;
            transactionCard1.Controls.Add(trans1Property);
            transactionCard1.Controls.Add(trans1Amount);
            transactionCard1.Controls.Add(trans1Date);
            transactionCard1.Location = new Point(10, 35);
            transactionCard1.Name = "transactionCard1";
            transactionCard1.Size = new Size(110, 60);
            transactionCard1.TabIndex = 1;
            // 
            // trans1Property
            // 
            trans1Property.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            trans1Property.ForeColor = Color.FromArgb(44, 62, 107);
            trans1Property.Location = new Point(5, 5);
            trans1Property.Name = "trans1Property";
            trans1Property.Size = new Size(100, 20);
            trans1Property.TabIndex = 0;
            trans1Property.Text = "No Data";
            // 
            // trans1Amount
            // 
            trans1Amount.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            trans1Amount.ForeColor = Color.FromArgb(128, 128, 128);
            trans1Amount.Location = new Point(5, 25);
            trans1Amount.Name = "trans1Amount";
            trans1Amount.Size = new Size(100, 15);
            trans1Amount.TabIndex = 1;
            trans1Amount.Text = "N/A";
            // 
            // trans1Date
            // 
            trans1Date.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 0);
            trans1Date.ForeColor = Color.FromArgb(128, 128, 128);
            trans1Date.Location = new Point(5, 42);
            trans1Date.Name = "trans1Date";
            trans1Date.Size = new Size(100, 15);
            trans1Date.TabIndex = 2;
            trans1Date.Text = "N/A";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblRecentInquiriesTitle);
            panel1.Controls.Add(inquiryCard3);
            panel1.Controls.Add(inquiryCard2);
            panel1.Controls.Add(inquiryCard1);
            panel1.Location = new Point(30, 140);
            panel1.Name = "panel1";
            panel1.Size = new Size(388, 235);
            panel1.TabIndex = 1;
            // 
            // lblRecentInquiriesTitle
            // 
            lblRecentInquiriesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentInquiriesTitle.ForeColor = Color.FromArgb(123, 63, 0);
            lblRecentInquiriesTitle.Location = new Point(10, 5);
            lblRecentInquiriesTitle.Name = "lblRecentInquiriesTitle";
            lblRecentInquiriesTitle.Size = new Size(200, 25);
            lblRecentInquiriesTitle.TabIndex = 0;
            lblRecentInquiriesTitle.Text = "Recent Inquiries";
            // 
            // inquiryCard3
            // 
            inquiryCard3.BackColor = Color.White;
            inquiryCard3.Controls.Add(inquiry3ClientID);
            inquiryCard3.Controls.Add(inquiry3Notes);
            inquiryCard3.Controls.Add(inquiry3Status);
            inquiryCard3.Location = new Point(250, 35);
            inquiryCard3.Name = "inquiryCard3";
            inquiryCard3.Size = new Size(110, 60);
            inquiryCard3.TabIndex = 3;
            // 
            // inquiry3ClientID
            // 
            inquiry3ClientID.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            inquiry3ClientID.ForeColor = Color.FromArgb(44, 62, 107);
            inquiry3ClientID.Location = new Point(5, 5);
            inquiry3ClientID.Name = "inquiry3ClientID";
            inquiry3ClientID.Size = new Size(100, 15);
            inquiry3ClientID.TabIndex = 0;
            inquiry3ClientID.Text = "Client: N/A";
            // 
            // inquiry3Notes
            // 
            inquiry3Notes.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 0);
            inquiry3Notes.ForeColor = Color.FromArgb(128, 128, 128);
            inquiry3Notes.Location = new Point(5, 22);
            inquiry3Notes.Name = "inquiry3Notes";
            inquiry3Notes.Size = new Size(100, 20);
            inquiry3Notes.TabIndex = 1;
            inquiry3Notes.Text = "No Data";
            // 
            // inquiry3Status
            // 
            inquiry3Status.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            inquiry3Status.ForeColor = Color.FromArgb(128, 128, 128);
            inquiry3Status.Location = new Point(5, 42);
            inquiry3Status.Name = "inquiry3Status";
            inquiry3Status.Size = new Size(100, 15);
            inquiry3Status.TabIndex = 2;
            inquiry3Status.Text = "N/A";
            // 
            // inquiryCard2
            // 
            inquiryCard2.BackColor = Color.White;
            inquiryCard2.Controls.Add(inquiry2ClientID);
            inquiryCard2.Controls.Add(inquiry2Notes);
            inquiryCard2.Controls.Add(inquiry2Status);
            inquiryCard2.Location = new Point(130, 35);
            inquiryCard2.Name = "inquiryCard2";
            inquiryCard2.Size = new Size(110, 60);
            inquiryCard2.TabIndex = 2;
            // 
            // inquiry2ClientID
            // 
            inquiry2ClientID.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            inquiry2ClientID.ForeColor = Color.FromArgb(44, 62, 107);
            inquiry2ClientID.Location = new Point(5, 5);
            inquiry2ClientID.Name = "inquiry2ClientID";
            inquiry2ClientID.Size = new Size(100, 15);
            inquiry2ClientID.TabIndex = 0;
            inquiry2ClientID.Text = "Client: N/A";
            // 
            // inquiry2Notes
            // 
            inquiry2Notes.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 0);
            inquiry2Notes.ForeColor = Color.FromArgb(128, 128, 128);
            inquiry2Notes.Location = new Point(5, 22);
            inquiry2Notes.Name = "inquiry2Notes";
            inquiry2Notes.Size = new Size(100, 20);
            inquiry2Notes.TabIndex = 1;
            inquiry2Notes.Text = "No Data";
            // 
            // inquiry2Status
            // 
            inquiry2Status.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            inquiry2Status.ForeColor = Color.FromArgb(128, 128, 128);
            inquiry2Status.Location = new Point(5, 42);
            inquiry2Status.Name = "inquiry2Status";
            inquiry2Status.Size = new Size(100, 15);
            inquiry2Status.TabIndex = 2;
            inquiry2Status.Text = "N/A";
            // 
            // inquiryCard1
            // 
            inquiryCard1.BackColor = Color.White;
            inquiryCard1.Controls.Add(inquiry1ClientID);
            inquiryCard1.Controls.Add(inquiry1Notes);
            inquiryCard1.Controls.Add(inquiry1Status);
            inquiryCard1.Location = new Point(10, 35);
            inquiryCard1.Name = "inquiryCard1";
            inquiryCard1.Size = new Size(110, 60);
            inquiryCard1.TabIndex = 1;
            // 
            // inquiry1ClientID
            // 
            inquiry1ClientID.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            inquiry1ClientID.ForeColor = Color.FromArgb(44, 62, 107);
            inquiry1ClientID.Location = new Point(5, 5);
            inquiry1ClientID.Name = "inquiry1ClientID";
            inquiry1ClientID.Size = new Size(100, 15);
            inquiry1ClientID.TabIndex = 0;
            inquiry1ClientID.Text = "Client: N/A";
            // 
            // inquiry1Notes
            // 
            inquiry1Notes.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 0);
            inquiry1Notes.ForeColor = Color.FromArgb(128, 128, 128);
            inquiry1Notes.Location = new Point(5, 22);
            inquiry1Notes.Name = "inquiry1Notes";
            inquiry1Notes.Size = new Size(100, 20);
            inquiry1Notes.TabIndex = 1;
            inquiry1Notes.Text = "No Data";
            // 
            // inquiry1Status
            // 
            inquiry1Status.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            inquiry1Status.ForeColor = Color.FromArgb(128, 128, 128);
            inquiry1Status.Location = new Point(5, 42);
            inquiry1Status.Name = "inquiry1Status";
            inquiry1Status.Size = new Size(100, 15);
            inquiry1Status.TabIndex = 2;
            inquiry1Status.Text = "N/A";
            // 
            // btnViewProperties
            // 
            btnViewProperties.BackColor = Color.FromArgb(44, 62, 107);
            btnViewProperties.Cursor = Cursors.Hand;
            btnViewProperties.FlatStyle = FlatStyle.Flat;
            btnViewProperties.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewProperties.ForeColor = Color.White;
            btnViewProperties.Location = new Point(30, 40);
            btnViewProperties.Name = "btnViewProperties";
            btnViewProperties.Size = new Size(257, 80);
            btnViewProperties.TabIndex = 1;
            btnViewProperties.Text = "View Properties";
            btnViewProperties.UseVisualStyleBackColor = false;
            btnViewProperties.Click += btnViewProperties_Click;
            // 
            // btnRecordInquiry
            // 
            btnRecordInquiry.BackColor = Color.FromArgb(108, 117, 125);
            btnRecordInquiry.Cursor = Cursors.Hand;
            btnRecordInquiry.FlatStyle = FlatStyle.Flat;
            btnRecordInquiry.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRecordInquiry.ForeColor = Color.White;
            btnRecordInquiry.Location = new Point(308, 40);
            btnRecordInquiry.Name = "btnRecordInquiry";
            btnRecordInquiry.Size = new Size(250, 80);
            btnRecordInquiry.TabIndex = 2;
            btnRecordInquiry.Text = "Record Inquiry";
            btnRecordInquiry.UseVisualStyleBackColor = false;
            btnRecordInquiry.Click += btnRecordInquiry_Click;
            // 
            // btnProcessTransaction
            // 
            btnProcessTransaction.BackColor = Color.FromArgb(123, 63, 0);
            btnProcessTransaction.Cursor = Cursors.Hand;
            btnProcessTransaction.FlatStyle = FlatStyle.Flat;
            btnProcessTransaction.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProcessTransaction.ForeColor = Color.White;
            btnProcessTransaction.Location = new Point(580, 40);
            btnProcessTransaction.Name = "btnProcessTransaction";
            btnProcessTransaction.Size = new Size(250, 80);
            btnProcessTransaction.TabIndex = 3;
            btnProcessTransaction.Text = "Process Transaction";
            btnProcessTransaction.UseVisualStyleBackColor = false;
            btnProcessTransaction.Click += btnProcessTransaction_Click;
            // 
            // Form19
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form19";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PropTrack - Agent Dashboard";
            panelMain.ResumeLayout(false);
            panelNavigation.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelWelcome.ResumeLayout(false);
            panelActions.ResumeLayout(false);
            panel2.ResumeLayout(false);
            transactionCard3.ResumeLayout(false);
            transactionCard2.ResumeLayout(false);
            transactionCard1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            inquiryCard3.ResumeLayout(false);
            inquiryCard2.ResumeLayout(false);
            inquiryCard1.ResumeLayout(false);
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
        private Panel panelWelcome;
        private Label lblWelcomeTitle;
        private Label lblAgentName;
        private Label lblAgentStats;
        private Panel panelActions;
                private Button btnViewProperties;
        private Button btnRecordInquiry;
        private Button btnProcessTransaction;
        private Label label1;
        private Panel panel2;
        private Panel panel1;
        private Label lblRecentInquiriesTitle;
        private Panel inquiryCard1;
        private Label inquiry1ClientID;
        private Label inquiry1Notes;
        private Label inquiry1Status;
        private Panel inquiryCard2;
        private Label inquiry2ClientID;
        private Label inquiry2Notes;
        private Label inquiry2Status;
        private Panel inquiryCard3;
        private Label inquiry3ClientID;
        private Label inquiry3Notes;
        private Label inquiry3Status;
        private Label lblRecentTransactionsTitle;
        private Panel transactionCard1;
        private Label trans1Property;
        private Label trans1Amount;
        private Label trans1Date;
        private Panel transactionCard2;
        private Label trans2Property;
        private Label trans2Amount;
        private Label trans2Date;
        private Panel transactionCard3;
        private Label trans3Property;
        private Label trans3Amount;
        private Label trans3Date;
    }
}
