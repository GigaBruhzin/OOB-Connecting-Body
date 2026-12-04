#nullable enable
namespace OliveBranchBakes.Forms
{
    partial class AdminLoginForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHeading = new Label();
            lblIntro = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnBack = new Button();
            btnGLb = new Button();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.Location = new Point(28, 22);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(650, 42);
            lblHeading.TabIndex = 0;
            lblHeading.Tag = "heading";
            lblHeading.Text = "Administrator Login";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIntro
            // 
            lblIntro.Location = new Point(32, 70);
            lblIntro.Name = "lblIntro";
            lblIntro.Size = new Size(650, 28);
            lblIntro.TabIndex = 1;
            lblIntro.Text = "Authentication is not implemented in this prototype.";
            lblIntro.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUsername
            // 
            lblUsername.Location = new Point(34, 128);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(170, 28);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            lblUsername.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(210, 124);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(400, 23);
            txtUsername.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.Location = new Point(34, 182);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(170, 28);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            lblPassword.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(210, 178);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(400, 23);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(34, 246);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(210, 48);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Sign In (Prototype)";
            btnLogin.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(34, 324);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(190, 46);
            btnBack.TabIndex = 7;
            btnBack.Text = "Back to Welcome";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // btnGLb
            // 
            btnGLb.Location = new Point(34, 389);
            btnGLb.Name = "btnGLb";
            btnGLb.Size = new Size(170, 46);
            btnGLb.TabIndex = 8;
            btnGLb.Text = "Return to Global Pannel";
            btnGLb.UseVisualStyleBackColor = true;
            btnGLb.Click += btnGLb_Click;
            // 
            // AdminLoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 520);
            Controls.Add(btnGLb);
            Controls.Add(lblHeading);
            Controls.Add(lblIntro);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(btnBack);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminLoginForm";
            Text = "AdminLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblHeading = null!;
    private System.Windows.Forms.Label lblIntro = null!;
    private System.Windows.Forms.Label lblUsername = null!;
    private System.Windows.Forms.TextBox txtUsername = null!;
    private System.Windows.Forms.Label lblPassword = null!;
    private System.Windows.Forms.TextBox txtPassword = null!;
    private System.Windows.Forms.Button btnLogin = null!;
    private System.Windows.Forms.Button btnBack = null!;
        private Button btnGLb;
    }
}
