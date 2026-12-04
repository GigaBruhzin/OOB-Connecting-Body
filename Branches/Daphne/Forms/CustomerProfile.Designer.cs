namespace OliveBranchBakes.Branches.Daphne.Forms
{
    partial class CustomerProfile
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerProfile));
            btnHome = new PictureBox();
            btnGoToMenu = new Button();
            txtProfileInfo = new TextBox();
            btnLogin = new Button();
            btnIDK = new Button();
            ((System.ComponentModel.ISupportInitialize)btnHome).BeginInit();
            SuspendLayout();
            // 
            // btnHome
            // 
            btnHome.Image = (Image)resources.GetObject("btnHome.Image");
            btnHome.Location = new Point(12, 12);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(100, 120);
            btnHome.TabIndex = 8;
            btnHome.TabStop = false;
            btnHome.Click += btnHome_Click;
            // 
            // btnGoToMenu
            // 
            btnGoToMenu.Location = new Point(677, 398);
            btnGoToMenu.Name = "btnGoToMenu";
            btnGoToMenu.Size = new Size(149, 85);
            btnGoToMenu.TabIndex = 10;
            btnGoToMenu.Text = "Make an Order";
            btnGoToMenu.UseVisualStyleBackColor = true;
            btnGoToMenu.Click += btnGoToMenu_Click;
            // 
            // txtProfileInfo
            // 
            txtProfileInfo.Location = new Point(137, 135);
            txtProfileInfo.Multiline = true;
            txtProfileInfo.Name = "txtProfileInfo";
            txtProfileInfo.Size = new Size(361, 244);
            txtProfileInfo.TabIndex = 11;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(677, 307);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(149, 85);
            btnLogin.TabIndex = 12;
            btnLogin.Text = "Log In";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnIDK
            // 
            btnIDK.Location = new Point(677, 216);
            btnIDK.Name = "btnIDK";
            btnIDK.Size = new Size(149, 85);
            btnIDK.TabIndex = 13;
            btnIDK.Text = "Update Preferences";
            btnIDK.UseVisualStyleBackColor = true;
            // 
            // CustomerProfile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(228, 221, 203);
            ClientSize = new Size(838, 495);
            Controls.Add(btnIDK);
            Controls.Add(btnLogin);
            Controls.Add(txtProfileInfo);
            Controls.Add(btnGoToMenu);
            Controls.Add(btnHome);
            Name = "CustomerProfile";
            Text = "CustomerProfile";
            Load += CustomerProfile_Load;
            ((System.ComponentModel.ISupportInitialize)btnHome).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox btnHome;
        private Button btnGoToMenu;
        private TextBox txtProfileInfo;
        private Button btnLogin;
        private Button btnIDK;
    }
}