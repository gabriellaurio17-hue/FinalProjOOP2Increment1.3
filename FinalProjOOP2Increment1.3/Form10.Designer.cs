namespace FinalProjOOP2Increment1._3
{
    partial class Form10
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
            panelLogin = new Panel();
            button1 = new Button();
            lblLoginLogo = new Label();
            lblSignInText = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblLoginAs = new Label();
            btnAdmin = new Button();
            btnRegister = new Button();
            btnForgotPassword = new Button();
            panelLogin.SuspendLayout();
            SuspendLayout();
            // 
            // panelLogin
            // 
            panelLogin.BackColor = Color.FromArgb(255, 255, 255);
            panelLogin.Controls.Add(button1);
            panelLogin.Controls.Add(lblLoginLogo);
            panelLogin.Controls.Add(lblSignInText);
            panelLogin.Controls.Add(lblUsername);
            panelLogin.Controls.Add(txtUsername);
            panelLogin.Controls.Add(lblPassword);
            panelLogin.Controls.Add(txtPassword);
            panelLogin.Controls.Add(lblLoginAs);
            panelLogin.Controls.Add(btnAdmin);
            panelLogin.Controls.Add(btnRegister);
            panelLogin.Controls.Add(btnForgotPassword);
            panelLogin.Location = new Point(391, 126);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(400, 400);
            panelLogin.TabIndex = 3;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(250, 247, 240);
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(142, 336);
            button1.Name = "button1";
            button1.Size = new Size(120, 40);
            button1.TabIndex = 12;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lblLoginLogo
            // 
            lblLoginLogo.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoginLogo.ForeColor = Color.FromArgb(123, 63, 0);
            lblLoginLogo.Location = new Point(100, 17);
            lblLoginLogo.Name = "lblLoginLogo";
            lblLoginLogo.Size = new Size(184, 50);
            lblLoginLogo.TabIndex = 0;
            lblLoginLogo.Text = "PropTrack";
            lblLoginLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSignInText
            // 
            lblSignInText.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSignInText.Location = new Point(66, 67);
            lblSignInText.Name = "lblSignInText";
            lblSignInText.Size = new Size(260, 29);
            lblSignInText.TabIndex = 1;
            lblSignInText.Text = "Sign in to manage your listings";
            lblSignInText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.FromArgb(44, 62, 107);
            lblUsername.Location = new Point(50, 120);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(100, 20);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(245, 240, 230);
            txtUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(50, 140);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(300, 30);
            txtUsername.TabIndex = 3;
            txtUsername.Text = "Enter your username";
            // 
            // lblPassword
            // 
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(44, 62, 107);
            lblPassword.Location = new Point(50, 180);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(100, 20);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(245, 240, 230);
            txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(50, 200);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(300, 30);
            txtPassword.TabIndex = 5;
            txtPassword.Text = "Enter your password";
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblLoginAs
            // 
            lblLoginAs.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLoginAs.Location = new Point(50, 250);
            lblLoginAs.Name = "lblLoginAs";
            lblLoginAs.Size = new Size(80, 20);
            lblLoginAs.TabIndex = 6;
            lblLoginAs.Text = "Login As:";
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = Color.White;
            btnAdmin.Cursor = Cursors.Hand;
            btnAdmin.FlatAppearance.BorderColor = Color.FromArgb(30, 58, 138);
            btnAdmin.FlatAppearance.BorderSize = 2;
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdmin.ForeColor = Color.SaddleBrown;
            btnAdmin.Location = new Point(50, 280);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(120, 40);
            btnAdmin.TabIndex = 7;
            btnAdmin.Text = "User";
            btnAdmin.UseVisualStyleBackColor = false;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(44, 62, 107);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(230, 280);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(120, 40);
            btnRegister.TabIndex = 10;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnForgotPassword
            // 
            btnForgotPassword.BackColor = Color.FromArgb(250, 247, 240);
            btnForgotPassword.Cursor = Cursors.Hand;
            btnForgotPassword.FlatStyle = FlatStyle.Flat;
            btnForgotPassword.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnForgotPassword.ForeColor = Color.FromArgb(44, 62, 107);
            btnForgotPassword.Location = new Point(336, 3);
            btnForgotPassword.Name = "btnForgotPassword";
            btnForgotPassword.Size = new Size(61, 34);
            btnForgotPassword.TabIndex = 13;
            btnForgotPassword.Text = "Forgot Password?";
            btnForgotPassword.UseVisualStyleBackColor = false;
            btnForgotPassword.Click += btnForgotPassword_Click;
            // 
            // Form10
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(1200, 700);
            Controls.Add(panelLogin);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form10";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form10";
            Load += Form10_Load;
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLogin;
        private Label lblLoginLogo;
        private Label lblSignInText;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblLoginAs;
        private Button btnAdmin;
        private Button btnRegister;
        private Button button1;
        private Button btnForgotPassword;
    }
}