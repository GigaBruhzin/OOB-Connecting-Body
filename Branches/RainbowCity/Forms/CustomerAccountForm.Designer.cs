namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    partial class CustomerAccountForm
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            grpSignIn = new GroupBox();
            btnSignIn = new Button();
            txtSignInPassword = new TextBox();
            lblSignInPassword = new Label();
            txtSignInPhone = new TextBox();
            lblSignInPhone = new Label();
            grpCreate = new GroupBox();
            btnCreateAccount = new Button();
            txtNewPassword = new TextBox();
            lblNewPassword = new Label();
            txtNewEmail = new TextBox();
            lblNewEmail = new Label();
            txtNewPhone = new TextBox();
            lblNewPhone = new Label();
            txtNewLastName = new TextBox();
            lblNewLastName = new Label();
            txtNewFirstName = new TextBox();
            lblNewFirstName = new Label();
            lblOptional = new Label();
            btnBack = new Button();
            pnlHeader.SuspendLayout();
            grpSignIn.SuspendLayout();
            grpCreate.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1024, 70);
            pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(600, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Account";
            //
            // lblOptional
            //
            lblOptional.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            lblOptional.Location = new Point(20, 85);
            lblOptional.Name = "lblOptional";
            lblOptional.Size = new Size(984, 30);
            lblOptional.TabIndex = 1;
            lblOptional.Text = "An account is optional. It saves your information and lets you see and reorder past orders.";
            //
            // grpSignIn
            //
            grpSignIn.Controls.Add(btnSignIn);
            grpSignIn.Controls.Add(txtSignInPassword);
            grpSignIn.Controls.Add(lblSignInPassword);
            grpSignIn.Controls.Add(txtSignInPhone);
            grpSignIn.Controls.Add(lblSignInPhone);
            grpSignIn.Location = new Point(20, 125);
            grpSignIn.Name = "grpSignIn";
            grpSignIn.Size = new Size(480, 260);
            grpSignIn.TabIndex = 2;
            grpSignIn.TabStop = false;
            grpSignIn.Text = "Sign In";
            //
            // lblSignInPhone
            //
            lblSignInPhone.AutoSize = true;
            lblSignInPhone.Location = new Point(15, 40);
            lblSignInPhone.Name = "lblSignInPhone";
            lblSignInPhone.Size = new Size(119, 21);
            lblSignInPhone.TabIndex = 0;
            lblSignInPhone.Text = "Phone or email:";
            //
            // txtSignInPhone
            //
            txtSignInPhone.Location = new Point(150, 37);
            txtSignInPhone.Name = "txtSignInPhone";
            txtSignInPhone.Size = new Size(310, 29);
            txtSignInPhone.TabIndex = 1;
            //
            // lblSignInPassword
            //
            lblSignInPassword.AutoSize = true;
            lblSignInPassword.Location = new Point(15, 90);
            lblSignInPassword.Name = "lblSignInPassword";
            lblSignInPassword.Size = new Size(82, 21);
            lblSignInPassword.TabIndex = 2;
            lblSignInPassword.Text = "Password:";
            //
            // txtSignInPassword
            //
            txtSignInPassword.Location = new Point(150, 87);
            txtSignInPassword.Name = "txtSignInPassword";
            txtSignInPassword.Size = new Size(310, 29);
            txtSignInPassword.TabIndex = 3;
            txtSignInPassword.UseSystemPasswordChar = true;
            //
            // btnSignIn
            //
            btnSignIn.Location = new Point(150, 145);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(310, 55);
            btnSignIn.TabIndex = 4;
            btnSignIn.Text = "&Sign In and Order";
            btnSignIn.UseVisualStyleBackColor = true;
            btnSignIn.Click += btnSignIn_Click;
            //
            // grpCreate
            //
            grpCreate.Controls.Add(btnCreateAccount);
            grpCreate.Controls.Add(txtNewPassword);
            grpCreate.Controls.Add(lblNewPassword);
            grpCreate.Controls.Add(txtNewEmail);
            grpCreate.Controls.Add(lblNewEmail);
            grpCreate.Controls.Add(txtNewPhone);
            grpCreate.Controls.Add(lblNewPhone);
            grpCreate.Controls.Add(txtNewLastName);
            grpCreate.Controls.Add(lblNewLastName);
            grpCreate.Controls.Add(txtNewFirstName);
            grpCreate.Controls.Add(lblNewFirstName);
            grpCreate.Location = new Point(520, 125);
            grpCreate.Name = "grpCreate";
            grpCreate.Size = new Size(484, 330);
            grpCreate.TabIndex = 3;
            grpCreate.TabStop = false;
            grpCreate.Text = "Create an Account";
            //
            // lblNewFirstName
            //
            lblNewFirstName.AutoSize = true;
            lblNewFirstName.Location = new Point(15, 40);
            lblNewFirstName.Name = "lblNewFirstName";
            lblNewFirstName.Size = new Size(90, 21);
            lblNewFirstName.TabIndex = 0;
            lblNewFirstName.Text = "First name:";
            //
            // txtNewFirstName
            //
            txtNewFirstName.Location = new Point(150, 37);
            txtNewFirstName.Name = "txtNewFirstName";
            txtNewFirstName.Size = new Size(315, 29);
            txtNewFirstName.TabIndex = 1;
            //
            // lblNewLastName
            //
            lblNewLastName.AutoSize = true;
            lblNewLastName.Location = new Point(15, 80);
            lblNewLastName.Name = "lblNewLastName";
            lblNewLastName.Size = new Size(88, 21);
            lblNewLastName.TabIndex = 2;
            lblNewLastName.Text = "Last name:";
            //
            // txtNewLastName
            //
            txtNewLastName.Location = new Point(150, 77);
            txtNewLastName.Name = "txtNewLastName";
            txtNewLastName.Size = new Size(315, 29);
            txtNewLastName.TabIndex = 3;
            //
            // lblNewPhone
            //
            lblNewPhone.AutoSize = true;
            lblNewPhone.Location = new Point(15, 120);
            lblNewPhone.Name = "lblNewPhone";
            lblNewPhone.Size = new Size(57, 21);
            lblNewPhone.TabIndex = 4;
            lblNewPhone.Text = "Phone:";
            //
            // txtNewPhone
            //
            txtNewPhone.Location = new Point(150, 117);
            txtNewPhone.Name = "txtNewPhone";
            txtNewPhone.Size = new Size(315, 29);
            txtNewPhone.TabIndex = 5;
            //
            // lblNewEmail
            //
            lblNewEmail.AutoSize = true;
            lblNewEmail.Location = new Point(15, 160);
            lblNewEmail.Name = "lblNewEmail";
            lblNewEmail.Size = new Size(51, 21);
            lblNewEmail.TabIndex = 6;
            lblNewEmail.Text = "Email:";
            //
            // txtNewEmail
            //
            txtNewEmail.Location = new Point(150, 157);
            txtNewEmail.Name = "txtNewEmail";
            txtNewEmail.Size = new Size(315, 29);
            txtNewEmail.TabIndex = 7;
            //
            // lblNewPassword
            //
            lblNewPassword.AutoSize = true;
            lblNewPassword.Location = new Point(15, 200);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(82, 21);
            lblNewPassword.TabIndex = 8;
            lblNewPassword.Text = "Password:";
            //
            // txtNewPassword
            //
            txtNewPassword.Location = new Point(150, 197);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PlaceholderText = "Demo only";
            txtNewPassword.Size = new Size(315, 29);
            txtNewPassword.TabIndex = 9;
            txtNewPassword.UseSystemPasswordChar = true;
            //
            // btnCreateAccount
            //
            btnCreateAccount.Location = new Point(150, 255);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(315, 55);
            btnCreateAccount.TabIndex = 10;
            btnCreateAccount.Text = "&Create Account and Order";
            btnCreateAccount.UseVisualStyleBackColor = true;
            btnCreateAccount.Click += btnCreateAccount_Click;
            //
            // btnBack
            //
            btnBack.Location = new Point(844, 475);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(160, 55);
            btnBack.TabIndex = 4;
            btnBack.Text = "&Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            //
            // CustomerAccountForm
            //
            AcceptButton = btnSignIn;
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBack;
            ClientSize = new Size(1024, 550);
            Controls.Add(btnBack);
            Controls.Add(grpCreate);
            Controls.Add(grpSignIn);
            Controls.Add(lblOptional);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CustomerAccountForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes - My Account";
            pnlHeader.ResumeLayout(false);
            grpSignIn.ResumeLayout(false);
            grpSignIn.PerformLayout();
            grpCreate.ResumeLayout(false);
            grpCreate.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private GroupBox grpSignIn;
        private Button btnSignIn;
        private TextBox txtSignInPassword;
        private Label lblSignInPassword;
        private TextBox txtSignInPhone;
        private Label lblSignInPhone;
        private GroupBox grpCreate;
        private Button btnCreateAccount;
        private TextBox txtNewPassword;
        private Label lblNewPassword;
        private TextBox txtNewEmail;
        private Label lblNewEmail;
        private TextBox txtNewPhone;
        private Label lblNewPhone;
        private TextBox txtNewLastName;
        private Label lblNewLastName;
        private TextBox txtNewFirstName;
        private Label lblNewFirstName;
        private Label lblOptional;
        private Button btnBack;
    }
}
