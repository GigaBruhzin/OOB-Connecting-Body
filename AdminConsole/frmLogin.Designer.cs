namespace OliveBranchBakes
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblHeading = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblError = new Label();
            btnLogIn = new Button();
            btnExit = new Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.FromArgb(74, 93, 78);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(460, 86);
            pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(251, 248, 243);
            lblTitle.Location = new Point(24, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(255, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Olive Branch Bakes";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(251, 248, 243);
            lblSubtitle.Location = new Point(27, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(236, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Short, Sweet & Simple  ·  Admin Console";
            //
            // lblHeading
            //
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Georgia", 15F);
            lblHeading.ForeColor = Color.FromArgb(43, 38, 35);
            lblHeading.Location = new Point(40, 104);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(126, 23);
            lblHeading.TabIndex = 1;
            lblHeading.Text = "Admin Log In";
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.ForeColor = Color.FromArgb(43, 38, 35);
            lblUsername.Location = new Point(40, 144);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(71, 19);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "&Username";
            //
            // txtUsername
            //
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(40, 166);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(380, 27);
            txtUsername.TabIndex = 3;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.ForeColor = Color.FromArgb(43, 38, 35);
            lblPassword.Location = new Point(40, 204);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(67, 19);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "&Password";
            //
            // txtPassword
            //
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(40, 226);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(380, 27);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            //
            // lblError
            //
            lblError.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblError.ForeColor = Color.FromArgb(158, 42, 43);
            lblError.Location = new Point(40, 262);
            lblError.Name = "lblError";
            lblError.Size = new Size(380, 22);
            lblError.TabIndex = 6;
            //
            // btnLogIn
            //
            btnLogIn.BackColor = Color.FromArgb(74, 93, 78);
            btnLogIn.Cursor = Cursors.Hand;
            btnLogIn.FlatAppearance.BorderSize = 0;
            btnLogIn.FlatStyle = FlatStyle.Flat;
            btnLogIn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogIn.ForeColor = Color.FromArgb(251, 248, 243);
            btnLogIn.Location = new Point(40, 294);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(240, 40);
            btnLogIn.TabIndex = 7;
            btnLogIn.Text = "&Log In";
            btnLogIn.UseVisualStyleBackColor = false;
            btnLogIn.Click += btnLogIn_Click;
            //
            // btnExit
            //
            btnExit.BackColor = Color.FromArgb(158, 42, 43);
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnExit.ForeColor = Color.FromArgb(251, 248, 243);
            btnExit.Location = new Point(292, 294);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(128, 40);
            btnExit.TabIndex = 8;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            //
            // frmLogin
            //
            AcceptButton = btnLogIn;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(251, 248, 243);
            CancelButton = btnExit;
            ClientSize = new Size(460, 360);
            Controls.Add(btnExit);
            Controls.Add(btnLogIn);
            Controls.Add(lblError);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblHeading);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes – Admin Login";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblHeading;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblError;
        private Button btnLogIn;
        private Button btnExit;
    }
}
