namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    partial class WelcomeForm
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
            lblTagline = new Label();
            lblTitle = new Label();
            picLogo = new PictureBox();
            lblWelcome = new Label();
            btnStartOrder = new Button();
            btnMyAccount = new Button();
            btnBakerLogin = new Button();
            btnAbout = new Button();
            btnExit = new Button();
            lblHelp = new Label();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblTagline);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1024, 110);
            pnlHeader.TabIndex = 0;
            //
            // lblTagline
            //
            lblTagline.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            lblTagline.Location = new Point(0, 68);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(1024, 30);
            lblTagline.TabIndex = 1;
            lblTagline.Text = "Homemade cookies, brownies, cakes, and seasonal treats";
            lblTagline.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1024, 56);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Olive Branch Bakes";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // picLogo
            //
            picLogo.Location = new Point(437, 125);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(150, 150);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            //
            // lblWelcome
            //
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.Location = new Point(0, 285);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(1024, 40);
            lblWelcome.TabIndex = 2;
            lblWelcome.Text = "Welcome! What would you like to do today?";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnStartOrder
            //
            btnStartOrder.Location = new Point(312, 340);
            btnStartOrder.Name = "btnStartOrder";
            btnStartOrder.Size = new Size(400, 60);
            btnStartOrder.TabIndex = 0;
            btnStartOrder.Text = "&Start an Order";
            btnStartOrder.UseVisualStyleBackColor = true;
            btnStartOrder.Click += btnStartOrder_Click;
            //
            // btnMyAccount
            //
            btnMyAccount.Location = new Point(312, 415);
            btnMyAccount.Name = "btnMyAccount";
            btnMyAccount.Size = new Size(400, 60);
            btnMyAccount.TabIndex = 1;
            btnMyAccount.Text = "&My Account (optional)";
            btnMyAccount.UseVisualStyleBackColor = true;
            btnMyAccount.Click += btnMyAccount_Click;
            //
            // btnBakerLogin
            //
            btnBakerLogin.Location = new Point(312, 500);
            btnBakerLogin.Name = "btnBakerLogin";
            btnBakerLogin.Size = new Size(195, 50);
            btnBakerLogin.TabIndex = 2;
            btnBakerLogin.Text = "&Baker Login";
            btnBakerLogin.UseVisualStyleBackColor = true;
            btnBakerLogin.Click += btnBakerLogin_Click;
            //
            // btnAbout
            //
            btnAbout.Location = new Point(517, 500);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(195, 50);
            btnAbout.TabIndex = 3;
            btnAbout.Text = "&About Project";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            //
            // btnExit
            //
            btnExit.Location = new Point(887, 620);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(110, 50);
            btnExit.TabIndex = 4;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            //
            // lblHelp
            //
            lblHelp.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            lblHelp.Location = new Point(0, 570);
            lblHelp.Name = "lblHelp";
            lblHelp.Size = new Size(1024, 30);
            lblHelp.TabIndex = 5;
            lblHelp.Text = "Need help placing an order? Message Olive Branch Bakes directly and I’ll help you.";
            lblHelp.TextAlign = ContentAlignment.MiddleCenter;
            //
            // WelcomeForm
            //
            AcceptButton = btnStartOrder;
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnExit;
            ClientSize = new Size(1024, 690);
            Controls.Add(lblHelp);
            Controls.Add(btnExit);
            Controls.Add(btnAbout);
            Controls.Add(btnBakerLogin);
            Controls.Add(btnMyAccount);
            Controls.Add(btnStartOrder);
            Controls.Add(lblWelcome);
            Controls.Add(picLogo);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "WelcomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes - Welcome";
            Load += WelcomeForm_Load;
            pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTagline;
        private Label lblTitle;
        private PictureBox picLogo;
        private Label lblWelcome;
        private Button btnStartOrder;
        private Button btnMyAccount;
        private Button btnBakerLogin;
        private Button btnAbout;
        private Button btnExit;
        private Label lblHelp;
    }
}
