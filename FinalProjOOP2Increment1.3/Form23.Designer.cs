namespace FinalProjOOP2Increment1._3
{
    partial class Form23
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
            lblHome = new Label();
            lblDashboard = new Label();
            lblProperties = new Label();
            lblInquiries = new Label();
            lblTransactions = new Label();
            lblExit = new Label();
            panelContent = new Panel();
            panelTransactionForm = new Panel();
            lblClientName = new Label();
            txtClientName = new TextBox();
            lblClientContact = new Label();
            txtClientContact = new TextBox();
            lblProperty = new Label();
            cmbProperty = new ComboBox();
            lblTransactionType = new Label();
            cmbTransactionType = new ComboBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblTerms = new Label();
            txtTerms = new TextBox();
            lblDate = new Label();
            dtpTransactionDate = new DateTimePicker();
            btnProcessTransaction = new Button();
            btnClear = new Button();
            panelTransactionList = new Panel();
            lblTransactionHistory = new Label();
            dataGridViewTransactions = new DataGridView();
            panelActions = new Panel();
            btnRefresh = new Button();
            lblTitle = new Label();
            label1 = new Label();
            panelMain.SuspendLayout();
            panelNavigation.SuspendLayout();
            panelContent.SuspendLayout();
            panelTransactionForm.SuspendLayout();
            panelTransactionList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTransactions).BeginInit();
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
            lblTransactions.BackColor = Color.FromArgb(245, 240, 230);
            lblTransactions.Cursor = Cursors.Hand;
            lblTransactions.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTransactions.ForeColor = Color.FromArgb(123, 63, 0);
            lblTransactions.Location = new Point(700, 30);
            lblTransactions.Name = "lblTransactions";
            lblTransactions.Size = new Size(120, 20);
            lblTransactions.TabIndex = 5;
            lblTransactions.Text = "Transactions";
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
            panelContent.Controls.Add(panelTransactionForm);
            panelContent.Controls.Add(panelTransactionList);
            panelContent.Controls.Add(panelActions);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(40, 40);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1120, 620);
            panelContent.TabIndex = 2;
            // 
            // panelTransactionForm
            // 
            panelTransactionForm.BackColor = Color.FromArgb(255, 255, 255);
            panelTransactionForm.Controls.Add(lblClientName);
            panelTransactionForm.Controls.Add(txtClientName);
            panelTransactionForm.Controls.Add(lblClientContact);
            panelTransactionForm.Controls.Add(txtClientContact);
            panelTransactionForm.Controls.Add(lblProperty);
            panelTransactionForm.Controls.Add(cmbProperty);
            panelTransactionForm.Controls.Add(lblTransactionType);
            panelTransactionForm.Controls.Add(cmbTransactionType);
            panelTransactionForm.Controls.Add(lblPrice);
            panelTransactionForm.Controls.Add(txtPrice);
            panelTransactionForm.Controls.Add(lblTerms);
            panelTransactionForm.Controls.Add(txtTerms);
            panelTransactionForm.Controls.Add(lblDate);
            panelTransactionForm.Controls.Add(dtpTransactionDate);
            panelTransactionForm.Controls.Add(btnProcessTransaction);
            panelTransactionForm.Controls.Add(btnClear);
            panelTransactionForm.Location = new Point(0, 30);
            panelTransactionForm.Name = "panelTransactionForm";
            panelTransactionForm.Padding = new Padding(30);
            panelTransactionForm.Size = new Size(1120, 237);
            panelTransactionForm.TabIndex = 0;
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
            cmbProperty.SelectedIndexChanged += cmbProperty_SelectedIndexChanged;
            // 
            // lblTransactionType
            // 
            lblTransactionType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTransactionType.ForeColor = Color.FromArgb(44, 62, 107);
            lblTransactionType.Location = new Point(480, 70);
            lblTransactionType.Name = "lblTransactionType";
            lblTransactionType.Size = new Size(140, 25);
            lblTransactionType.TabIndex = 6;
            lblTransactionType.Text = "Transaction Type:";
            // 
            // cmbTransactionType
            // 
            cmbTransactionType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTransactionType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTransactionType.FormattingEnabled = true;
            cmbTransactionType.Items.AddRange(new object[] { "Sale", "Rental" });
            cmbTransactionType.Location = new Point(640, 70);
            cmbTransactionType.Name = "cmbTransactionType";
            cmbTransactionType.Size = new Size(150, 36);
            cmbTransactionType.TabIndex = 7;
            // 
            // lblPrice
            // 
            lblPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrice.ForeColor = Color.FromArgb(44, 62, 107);
            lblPrice.Location = new Point(30, 120);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(120, 25);
            lblPrice.TabIndex = 8;
            lblPrice.Text = "Price (PHP):";
            // 
            // txtPrice
            // 
            txtPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrice.Location = new Point(160, 120);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(200, 34);
            txtPrice.TabIndex = 9;
            // 
            // lblTerms
            // 
            lblTerms.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTerms.ForeColor = Color.FromArgb(44, 62, 107);
            lblTerms.Location = new Point(380, 120);
            lblTerms.Name = "lblTerms";
            lblTerms.Size = new Size(120, 25);
            lblTerms.TabIndex = 10;
            lblTerms.Text = "Terms:";
            // 
            // txtTerms
            // 
            txtTerms.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTerms.Location = new Point(510, 120);
            txtTerms.Name = "txtTerms";
            txtTerms.Size = new Size(280, 34);
            txtTerms.TabIndex = 11;
            // 
            // lblDate
            // 
            lblDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.ForeColor = Color.FromArgb(44, 62, 107);
            lblDate.Location = new Point(810, 120);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(80, 25);
            lblDate.TabIndex = 12;
            lblDate.Text = "Date:";
            // 
            // dtpTransactionDate
            // 
            dtpTransactionDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTransactionDate.Format = DateTimePickerFormat.Short;
            dtpTransactionDate.Location = new Point(900, 120);
            dtpTransactionDate.Name = "dtpTransactionDate";
            dtpTransactionDate.Size = new Size(150, 34);
            dtpTransactionDate.TabIndex = 13;
            // 
            // btnProcessTransaction
            // 
            btnProcessTransaction.BackColor = Color.FromArgb(123, 63, 0);
            btnProcessTransaction.Cursor = Cursors.Hand;
            btnProcessTransaction.FlatStyle = FlatStyle.Flat;
            btnProcessTransaction.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProcessTransaction.ForeColor = Color.White;
            btnProcessTransaction.Location = new Point(720, 190);
            btnProcessTransaction.Name = "btnProcessTransaction";
            btnProcessTransaction.Size = new Size(170, 40);
            btnProcessTransaction.TabIndex = 14;
            btnProcessTransaction.Text = "Process Transaction";
            btnProcessTransaction.UseVisualStyleBackColor = false;
            btnProcessTransaction.Click += btnProcessTransaction_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(44, 62, 107);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(900, 190);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 40);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // panelTransactionList
            // 
            panelTransactionList.BackColor = Color.Transparent;
            panelTransactionList.Controls.Add(lblTransactionHistory);
            panelTransactionList.Controls.Add(dataGridViewTransactions);
            panelTransactionList.Location = new Point(0, 260);
            panelTransactionList.Name = "panelTransactionList";
            panelTransactionList.Size = new Size(1120, 320);
            panelTransactionList.TabIndex = 1;
            // 
            // lblTransactionHistory
            // 
            lblTransactionHistory.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTransactionHistory.ForeColor = Color.FromArgb(123, 63, 0);
            lblTransactionHistory.Location = new Point(0, 10);
            lblTransactionHistory.Name = "lblTransactionHistory";
            lblTransactionHistory.Size = new Size(300, 37);
            lblTransactionHistory.TabIndex = 0;
            lblTransactionHistory.Text = "Transaction History";
            // 
            // dataGridViewTransactions
            // 
            dataGridViewTransactions.AllowUserToAddRows = false;
            dataGridViewTransactions.AllowUserToDeleteRows = false;
            dataGridViewTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewTransactions.BackgroundColor = Color.FromArgb(255, 255, 255);
            dataGridViewTransactions.BorderStyle = BorderStyle.None;
            dataGridViewTransactions.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewTransactions.ColumnHeadersHeight = 40;
            dataGridViewTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewTransactions.Location = new Point(0, 50);
            dataGridViewTransactions.Name = "dataGridViewTransactions";
            dataGridViewTransactions.ReadOnly = true;
            dataGridViewTransactions.RowHeadersVisible = false;
            dataGridViewTransactions.RowHeadersWidth = 51;
            dataGridViewTransactions.RowTemplate.Height = 35;
            dataGridViewTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTransactions.Size = new Size(1120, 250);
            dataGridViewTransactions.TabIndex = 1;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.FromArgb(255, 255, 255);
            panelActions.Controls.Add(btnRefresh);
            panelActions.Controls.Add(btnEditTransaction);
            panelActions.Controls.Add(btnDeleteTransaction);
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
            // btnEditTransaction
            // 
            this.btnEditTransaction = new Button();
            btnEditTransaction.BackColor = Color.FromArgb(44, 62, 107);
            btnEditTransaction.Cursor = Cursors.Hand;
            btnEditTransaction.FlatStyle = FlatStyle.Flat;
            btnEditTransaction.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditTransaction.ForeColor = Color.White;
            btnEditTransaction.Location = new Point(810, 0);
            btnEditTransaction.Name = "btnEditTransaction";
            btnEditTransaction.Size = new Size(150, 40);
            btnEditTransaction.TabIndex = 1;
            btnEditTransaction.Text = "Edit";
            btnEditTransaction.UseVisualStyleBackColor = false;
            btnEditTransaction.Click += btnEditTransaction_Click;
            // 
            // btnDeleteTransaction
            // 
            this.btnDeleteTransaction = new Button();
            btnDeleteTransaction.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteTransaction.Cursor = Cursors.Hand;
            btnDeleteTransaction.FlatStyle = FlatStyle.Flat;
            btnDeleteTransaction.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteTransaction.ForeColor = Color.White;
            btnDeleteTransaction.Location = new Point(650, 0);
            btnDeleteTransaction.Name = "btnDeleteTransaction";
            btnDeleteTransaction.Size = new Size(150, 40);
            btnDeleteTransaction.TabIndex = 2;
            btnDeleteTransaction.Text = "Delete";
            btnDeleteTransaction.UseVisualStyleBackColor = false;
            btnDeleteTransaction.Click += btnDeleteTransaction_Click;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 23);
            lblTitle.TabIndex = 0;
            // 
            // label1
            // 
            label1.Cursor = Cursors.Hand;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(44, 62, 107);
            label1.Location = new Point(850, 30);
            label1.Name = "label1";
            label1.Size = new Size(120, 20);
            label1.TabIndex = 8;
            label1.Text = "Messages";
            label1.Click += label1_Click;
            // 
            // Form23
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form23";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PropTrack - Transaction Processing";
            panelMain.ResumeLayout(false);
            panelNavigation.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelTransactionForm.ResumeLayout(false);
            panelTransactionForm.PerformLayout();
            panelTransactionList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewTransactions).EndInit();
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
        private Panel panelTransactionForm;
        private Label lblClientName;
        private TextBox txtClientName;
        private Label lblClientContact;
        private TextBox txtClientContact;
        private Label lblProperty;
        private ComboBox cmbProperty;
        private Label lblTransactionType;
        private ComboBox cmbTransactionType;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblTerms;
        private TextBox txtTerms;
        private Label lblDate;
        private DateTimePicker dtpTransactionDate;
        private Button btnProcessTransaction;
        private Button btnEditTransaction;
        private Button btnDeleteTransaction;
        private Button btnClear;
        private Panel panelTransactionList;
        private Label lblTransactionHistory;
        private DataGridView dataGridViewTransactions;
        private Panel panelActions;
        private Button btnRefresh;
        private Label label1;
    }
}
