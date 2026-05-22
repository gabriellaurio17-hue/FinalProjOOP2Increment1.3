namespace FinalProjOOP2Increment1._3
{
    partial class Form22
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
            panelInquiryForm = new Panel();
            lblClientName = new Label();
            txtClientName = new TextBox();
            lblClientContact = new Label();
            txtClientContact = new TextBox();
            lblProperty = new Label();
            cmbProperty = new ComboBox();
            lblInquiryType = new Label();
            cmbInquiryType = new ComboBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            lblDate = new Label();
            dtpInquiryDate = new DateTimePicker();
            btnRecordInquiry = new Button();
            btnClear = new Button();
            panelInquiryList = new Panel();
            lblInquiryHistory = new Label();
            dataGridViewInquiries = new DataGridView();
            panelActions = new Panel();
            btnRefresh = new Button();
            lblTitle = new Label();
            panelMain.SuspendLayout();
            panelNavigation.SuspendLayout();
            panelContent.SuspendLayout();
            panelInquiryForm.SuspendLayout();
            panelInquiryList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInquiries).BeginInit();
            panelActions.SuspendLayout();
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
            label1.TabIndex = 8;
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
            lblDashboard.Cursor = Cursors.Hand;
            lblDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDashboard.ForeColor = Color.FromArgb(44, 62, 107);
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
            lblInquiries.BackColor = Color.FromArgb(245, 240, 230);
            lblInquiries.Cursor = Cursors.Hand;
            lblInquiries.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInquiries.ForeColor = Color.SaddleBrown;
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
            lblExit.Location = new Point(1050, 29);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(70, 20);
            lblExit.TabIndex = 6;
            lblExit.Text = "Exit";
            lblExit.Click += lblExit_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.Transparent;
            panelContent.Controls.Add(panelInquiryForm);
            panelContent.Controls.Add(panelInquiryList);
            panelContent.Controls.Add(panelActions);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(40, 40);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1120, 620);
            panelContent.TabIndex = 2;
            // 
            // panelInquiryForm
            // 
            panelInquiryForm.BackColor = Color.White;
            panelInquiryForm.Controls.Add(lblClientName);
            panelInquiryForm.Controls.Add(txtClientName);
            panelInquiryForm.Controls.Add(lblClientContact);
            panelInquiryForm.Controls.Add(txtClientContact);
            panelInquiryForm.Controls.Add(lblProperty);
            panelInquiryForm.Controls.Add(cmbProperty);
            panelInquiryForm.Controls.Add(lblInquiryType);
            panelInquiryForm.Controls.Add(cmbInquiryType);
            panelInquiryForm.Controls.Add(lblNotes);
            panelInquiryForm.Controls.Add(txtNotes);
            panelInquiryForm.Controls.Add(lblDate);
            panelInquiryForm.Controls.Add(dtpInquiryDate);
            panelInquiryForm.Controls.Add(btnRecordInquiry);
            panelInquiryForm.Controls.Add(btnClear);
            panelInquiryForm.Location = new Point(0, 30);
            panelInquiryForm.Name = "panelInquiryForm";
            panelInquiryForm.Padding = new Padding(30);
            panelInquiryForm.Size = new Size(1120, 237);
            panelInquiryForm.TabIndex = 0;
            // 
            // lblClientName
            // 
            lblClientName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClientName.ForeColor = Color.FromArgb(44, 62, 107);
            lblClientName.Location = new Point(30, 20);
            lblClientName.Name = "lblClientName";
            lblClientName.Size = new Size(120, 25);
            lblClientName.TabIndex = 0;
            lblClientName.Text = "Client Name:";
            // 
            // txtClientName
            // 
            txtClientName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClientName.Location = new Point(160, 20);
            txtClientName.Name = "txtClientName";
            txtClientName.Size = new Size(200, 34);
            txtClientName.TabIndex = 1;
            // 
            // lblClientContact
            // 
            lblClientContact.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClientContact.ForeColor = Color.FromArgb(44, 62, 107);
            lblClientContact.Location = new Point(380, 20);
            lblClientContact.Name = "lblClientContact";
            lblClientContact.Size = new Size(120, 25);
            lblClientContact.TabIndex = 2;
            lblClientContact.Text = "Contact No:";
            // 
            // txtClientContact
            // 
            txtClientContact.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClientContact.Location = new Point(510, 20);
            txtClientContact.Name = "txtClientContact";
            txtClientContact.Size = new Size(200, 34);
            txtClientContact.TabIndex = 3;
            // 
            // lblProperty
            // 
            lblProperty.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProperty.ForeColor = Color.FromArgb(44, 62, 107);
            lblProperty.Location = new Point(30, 70);
            lblProperty.Name = "lblProperty";
            lblProperty.Size = new Size(120, 25);
            lblProperty.TabIndex = 4;
            lblProperty.Text = "Property:";
            // 
            // cmbProperty
            // 
            cmbProperty.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProperty.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbProperty.FormattingEnabled = true;
            cmbProperty.Location = new Point(160, 70);
            cmbProperty.Name = "cmbProperty";
            cmbProperty.Size = new Size(300, 36);
            cmbProperty.TabIndex = 5;
            // 
            // lblInquiryType
            // 
            lblInquiryType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInquiryType.ForeColor = Color.FromArgb(44, 62, 107);
            lblInquiryType.Location = new Point(480, 70);
            lblInquiryType.Name = "lblInquiryType";
            lblInquiryType.Size = new Size(120, 25);
            lblInquiryType.TabIndex = 6;
            lblInquiryType.Text = "Inquiry Type:";
            // 
            // cmbInquiryType
            // 
            cmbInquiryType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInquiryType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbInquiryType.FormattingEnabled = true;
            cmbInquiryType.Items.AddRange(new object[] { "General Inquiry", "Site Visit", "Price Negotiation", "Document Request" });
            cmbInquiryType.Location = new Point(620, 70);
            cmbInquiryType.Name = "cmbInquiryType";
            cmbInquiryType.Size = new Size(200, 36);
            cmbInquiryType.TabIndex = 7;
            // 
            // lblNotes
            // 
            lblNotes.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNotes.ForeColor = Color.FromArgb(44, 62, 107);
            lblNotes.Location = new Point(30, 120);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(120, 25);
            lblNotes.TabIndex = 8;
            lblNotes.Text = "Notes:";
            // 
            // txtNotes
            // 
            txtNotes.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNotes.Location = new Point(160, 120);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(660, 60);
            txtNotes.TabIndex = 9;
            // 
            // lblDate
            // 
            lblDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.ForeColor = Color.FromArgb(44, 62, 107);
            lblDate.Location = new Point(840, 120);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(80, 25);
            lblDate.TabIndex = 10;
            lblDate.Text = "Date:";
            // 
            // dtpInquiryDate
            // 
            dtpInquiryDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpInquiryDate.Format = DateTimePickerFormat.Short;
            dtpInquiryDate.Location = new Point(930, 120);
            dtpInquiryDate.Name = "dtpInquiryDate";
            dtpInquiryDate.Size = new Size(150, 34);
            dtpInquiryDate.TabIndex = 11;
            // 
            // btnRecordInquiry
            // 
            btnRecordInquiry.BackColor = Color.FromArgb(123, 63, 0);
            btnRecordInquiry.Cursor = Cursors.Hand;
            btnRecordInquiry.FlatStyle = FlatStyle.Flat;
            btnRecordInquiry.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRecordInquiry.ForeColor = Color.White;
            btnRecordInquiry.Location = new Point(720, 190);
            btnRecordInquiry.Name = "btnRecordInquiry";
            btnRecordInquiry.Size = new Size(150, 40);
            btnRecordInquiry.TabIndex = 12;
            btnRecordInquiry.Text = "Record Inquiry";
            btnRecordInquiry.UseVisualStyleBackColor = false;
            btnRecordInquiry.Click += btnRecordInquiry_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(44, 62, 107);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(890, 190);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 40);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // panelInquiryList
            // 
            panelInquiryList.BackColor = Color.Transparent;
            panelInquiryList.Controls.Add(lblInquiryHistory);
            panelInquiryList.Controls.Add(dataGridViewInquiries);
            panelInquiryList.Location = new Point(0, 260);
            panelInquiryList.Name = "panelInquiryList";
            panelInquiryList.Size = new Size(1120, 320);
            panelInquiryList.TabIndex = 1;
            // 
            // lblInquiryHistory
            // 
            lblInquiryHistory.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInquiryHistory.ForeColor = Color.FromArgb(123, 63, 0);
            lblInquiryHistory.Location = new Point(0, 10);
            lblInquiryHistory.Name = "lblInquiryHistory";
            lblInquiryHistory.Size = new Size(300, 37);
            lblInquiryHistory.TabIndex = 0;
            lblInquiryHistory.Text = "Inquiry History";
            // 
            // dataGridViewInquiries
            // 
            dataGridViewInquiries.AllowUserToAddRows = false;
            dataGridViewInquiries.AllowUserToDeleteRows = false;
            dataGridViewInquiries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewInquiries.BackgroundColor = Color.FromArgb(255, 255, 255);
            dataGridViewInquiries.BorderStyle = BorderStyle.None;
            dataGridViewInquiries.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewInquiries.ColumnHeadersHeight = 40;
            dataGridViewInquiries.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewInquiries.Location = new Point(0, 50);
            dataGridViewInquiries.Name = "dataGridViewInquiries";
            dataGridViewInquiries.ReadOnly = true;
            dataGridViewInquiries.RowHeadersVisible = false;
            dataGridViewInquiries.RowHeadersWidth = 51;
            dataGridViewInquiries.RowTemplate.Height = 35;
            dataGridViewInquiries.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewInquiries.Size = new Size(1120, 250);
            dataGridViewInquiries.TabIndex = 1;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.FromArgb(255, 255, 255);
            panelActions.Controls.Add(btnRefresh);
            panelActions.Controls.Add(btnEditInquiry);
            panelActions.Controls.Add(btnDeleteInquiry);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 580);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1120, 40);
            panelActions.TabIndex = 2;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(123, 63, 0);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(970, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(150, 40);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnEditInquiry
            // 
            this.btnEditInquiry = new Button();
            btnEditInquiry.BackColor = Color.FromArgb(44, 62, 107);
            btnEditInquiry.Cursor = Cursors.Hand;
            btnEditInquiry.FlatStyle = FlatStyle.Flat;
            btnEditInquiry.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditInquiry.ForeColor = Color.White;
            btnEditInquiry.Location = new Point(810, 0);
            btnEditInquiry.Name = "btnEditInquiry";
            btnEditInquiry.Size = new Size(150, 40);
            btnEditInquiry.TabIndex = 1;
            btnEditInquiry.Text = "Edit";
            btnEditInquiry.UseVisualStyleBackColor = false;
            btnEditInquiry.Click += btnEditInquiry_Click;
            // 
            // btnDeleteInquiry
            // 
            this.btnDeleteInquiry = new Button();
            btnDeleteInquiry.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteInquiry.Cursor = Cursors.Hand;
            btnDeleteInquiry.FlatStyle = FlatStyle.Flat;
            btnDeleteInquiry.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteInquiry.ForeColor = Color.White;
            btnDeleteInquiry.Location = new Point(650, 0);
            btnDeleteInquiry.Name = "btnDeleteInquiry";
            btnDeleteInquiry.Size = new Size(150, 40);
            btnDeleteInquiry.TabIndex = 2;
            btnDeleteInquiry.Text = "Delete";
            btnDeleteInquiry.UseVisualStyleBackColor = false;
            btnDeleteInquiry.Click += btnDeleteInquiry_Click;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 23);
            lblTitle.TabIndex = 0;
            // 
            // Form22
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form22";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PropTrack - Inquiry System";
            panelMain.ResumeLayout(false);
            panelNavigation.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelInquiryForm.ResumeLayout(false);
            panelInquiryForm.PerformLayout();
            panelInquiryList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInquiries).EndInit();
            panelActions.ResumeLayout(false);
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
        private Label lblTitle;
        private Panel panelInquiryForm;
        private Label lblClientName;
        private TextBox txtClientName;
        private Label lblClientContact;
        private TextBox txtClientContact;
        private Label lblProperty;
        private ComboBox cmbProperty;
        private Label lblInquiryType;
        private ComboBox cmbInquiryType;
        private Label lblNotes;
        private TextBox txtNotes;
        private Label lblDate;
        private DateTimePicker dtpInquiryDate;
        private Button btnRecordInquiry;
        private Button btnEditInquiry;
        private Button btnDeleteInquiry;
        private Button btnClear;
        private Panel panelInquiryList;
        private Label lblInquiryHistory;
        private DataGridView dataGridViewInquiries;
        private Panel panelActions;
        private Button btnRefresh;
        private Label label1;
    }
}
