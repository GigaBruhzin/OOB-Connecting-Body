namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    partial class AdminLoginForm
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
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblDemo = new Label();
            btnLogIn = new Button();
            btnBack = new Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(560, 70);
            pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(500, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Baker Login";
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(40, 105);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(87, 21);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username:";
            //
            // txtUsername
            //
            txtUsername.Location = new Point(160, 102);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(350, 29);
            txtUsername.TabIndex = 2;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(40, 155);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(82, 21);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password:";
            //
            // txtPassword
            //
            txtPassword.Location = new Point(160, 152);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(350, 29);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            //
            // lblDemo
            //
            lblDemo.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblDemo.Location = new Point(160, 190);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(350, 25);
            lblDemo.TabIndex = 5;
            lblDemo.Text = "Demo login only - do not use a real password.";
            //
            // btnLogIn
            //
            btnLogIn.Location = new Point(330, 240);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(180, 55);
            btnLogIn.TabIndex = 6;
            btnLogIn.Text = "&Log In";
            btnLogIn.UseVisualStyleBackColor = true;
            btnLogIn.Click += btnLogIn_Click;
            //
            // btnBack
            //
            btnBack.Location = new Point(160, 240);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(160, 55);
            btnBack.TabIndex = 7;
            btnBack.Text = "&Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            //
            // AdminLoginForm
            //
            AcceptButton = btnLogIn;
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBack;
            ClientSize = new Size(560, 330);
            Controls.Add(btnBack);
            Controls.Add(btnLogIn);
            Controls.Add(lblDemo);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AdminLoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes - Baker Login";
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblDemo;
        private Button btnLogIn;
        private Button btnBack;
    }
}
