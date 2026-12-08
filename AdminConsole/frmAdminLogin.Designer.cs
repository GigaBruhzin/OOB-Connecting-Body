namespace OliveBranchBakes
{
    partial class frmAdminLogin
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
            txtAdUser = new TextBox();
            txtAdPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // txtAdUser
            // 
            txtAdUser.Location = new Point(307, 182);
            txtAdUser.Name = "txtAdUser";
            txtAdUser.Size = new Size(190, 23);
            txtAdUser.TabIndex = 0;
            // 
            // txtAdPass
            // 
            txtAdPass.Location = new Point(307, 236);
            txtAdPass.Name = "txtAdPass";
            txtAdPass.PasswordChar = '*';
            txtAdPass.Size = new Size(190, 23);
            txtAdPass.TabIndex = 1;
            txtAdPass.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(307, 295);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(190, 23);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Log In";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += this.btnLogin_Click;
            // 
            // frmAdminLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogin);
            Controls.Add(txtAdPass);
            Controls.Add(txtAdUser);
            Name = "frmAdminLogin";
            Text = "Form1";
            Load += this.frmAdminLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAdUser;
        private TextBox txtAdPass;
        private Button btnLogin;
    }
}