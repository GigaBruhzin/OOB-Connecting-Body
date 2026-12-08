namespace OliveBranchBakes
{
    partial class frmBranchLogin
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
            lblHeading = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblError = new Label();
            btnLogIn = new Button();
            btnCancel = new Button();
            SuspendLayout();
            //
            // lblHeading
            //
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Georgia", 15F, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(74, 93, 78);
            lblHeading.Location = new Point(32, 22);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(175, 24);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Branch Log In";
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.ForeColor = Color.FromArgb(43, 38, 35);
            lblUsername.Location = new Point(32, 64);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(116, 19);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Branch &username";
            //
            // txtUsername
            //
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(32, 86);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(336, 27);
            txtUsername.TabIndex = 2;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.ForeColor = Color.FromArgb(43, 38, 35);
            lblPassword.Location = new Point(32, 122);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(112, 19);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Branch &password";
            //
            // txtPassword
            //
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(32, 144);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(336, 27);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            //
            // lblError
            //
            lblError.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblError.ForeColor = Color.FromArgb(158, 42, 43);
            lblError.Location = new Point(32, 178);
            lblError.Name = "lblError";
            lblError.Size = new Size(336, 22);
            lblError.TabIndex = 5;
            //
            // btnLogIn
            //
            btnLogIn.BackColor = Color.FromArgb(74, 93, 78);
            btnLogIn.Cursor = Cursors.Hand;
            btnLogIn.FlatAppearance.BorderSize = 0;
            btnLogIn.FlatStyle = FlatStyle.Flat;
            btnLogIn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogIn.ForeColor = Color.FromArgb(251, 248, 243);
            btnLogIn.Location = new Point(32, 208);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(200, 38);
            btnLogIn.TabIndex = 6;
            btnLogIn.Text = "&Log In";
            btnLogIn.UseVisualStyleBackColor = false;
            btnLogIn.Click += btnLogIn_Click;
            //
            // btnCancel
            //
            btnCancel.BackColor = Color.FromArgb(158, 42, 43);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(251, 248, 243);
            btnCancel.Location = new Point(244, 208);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(124, 38);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            //
            // frmBranchLogin
            //
            AcceptButton = btnLogIn;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 236, 225);
            CancelButton = btnCancel;
            ClientSize = new Size(400, 272);
            Controls.Add(btnCancel);
            Controls.Add(btnLogIn);
            Controls.Add(lblError);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblHeading);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmBranchLogin";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Branch Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblError;
        private Button btnLogIn;
        private Button btnCancel;
    }
}
