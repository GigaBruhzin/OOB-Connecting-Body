namespace OliveBranchBakes
{
    partial class frmAdminConsole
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdminConsole));
            pnlHeader = new Panel();
            lblLogo = new Label();
            lblTeamName = new Label();
            lblSubtitle = new Label();
            btnLogOut = new Button();
            lblChooseBranch = new Label();
            btnExit = new Button();
            pnlDaphne = new Panel();
            brh1 = new PictureBox();
            lblDaphne = new Label();
            lblDaphneNumber = new Label();
            btnDaphne = new Button();
            pnlRainbowCity = new Panel();
            brh2 = new PictureBox();
            lblRainbowCity = new Label();
            lblRainbowCityNumber = new Label();
            btnRainbowCity = new Button();
            pnlAlexanderCity = new Panel();
            brh3 = new PictureBox();
            lblAlexanderCity = new Label();
            lblAlexanderCityNumber = new Label();
            btnAlexanderCity = new Button();
            pnlHeader.SuspendLayout();
            pnlDaphne.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)brh1).BeginInit();
            pnlRainbowCity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)brh2).BeginInit();
            pnlAlexanderCity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)brh3).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(74, 93, 78);
            pnlHeader.Controls.Add(lblLogo);
            pnlHeader.Controls.Add(lblTeamName);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(btnLogOut);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(900, 90);
            pnlHeader.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BackColor = Color.Transparent;
            lblLogo.Font = new Font("Georgia", 14F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(251, 248, 243);
            lblLogo.Location = new Point(40, 32);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(54, 23);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "OBB";
            // 
            // lblTeamName
            // 
            lblTeamName.AutoSize = true;
            lblTeamName.BackColor = Color.Transparent;
            lblTeamName.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblTeamName.ForeColor = Color.FromArgb(251, 248, 243);
            lblTeamName.Location = new Point(110, 12);
            lblTeamName.Name = "lblTeamName";
            lblTeamName.Size = new Size(357, 35);
            lblTeamName.TabIndex = 0;
            lblTeamName.Text = "Short, Sweet & Simple";
            lblTeamName.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 10.5F);
            lblSubtitle.ForeColor = Color.FromArgb(251, 248, 243);
            lblSubtitle.Location = new Point(116, 56);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(271, 19);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "Olive Branch Bakes  ·  Small-Town Alabama";
            lblSubtitle.UseMnemonic = false;
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.FromArgb(158, 42, 43);
            btnLogOut.Cursor = Cursors.Hand;
            btnLogOut.FlatAppearance.BorderSize = 0;
            btnLogOut.FlatStyle = FlatStyle.Flat;
            btnLogOut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogOut.ForeColor = Color.FromArgb(251, 248, 243);
            btnLogOut.Location = new Point(770, 27);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(100, 36);
            btnLogOut.TabIndex = 1;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // lblChooseBranch
            // 
            lblChooseBranch.BackColor = Color.Transparent;
            lblChooseBranch.Font = new Font("Georgia", 16F);
            lblChooseBranch.ForeColor = Color.FromArgb(43, 38, 35);
            lblChooseBranch.Location = new Point(0, 110);
            lblChooseBranch.Name = "lblChooseBranch";
            lblChooseBranch.Size = new Size(900, 36);
            lblChooseBranch.TabIndex = 0;
            lblChooseBranch.Text = "Choose a branch";
            lblChooseBranch.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(158, 42, 43);
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnExit.ForeColor = Color.FromArgb(251, 248, 243);
            btnExit.Location = new Point(760, 470);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 40);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // pnlDaphne
            // 
            pnlDaphne.BackColor = Color.FromArgb(242, 236, 225);
            pnlDaphne.Controls.Add(brh1);
            pnlDaphne.Controls.Add(lblDaphne);
            pnlDaphne.Controls.Add(lblDaphneNumber);
            pnlDaphne.Controls.Add(btnDaphne);
            pnlDaphne.Location = new Point(60, 160);
            pnlDaphne.Name = "pnlDaphne";
            pnlDaphne.Size = new Size(240, 205);
            pnlDaphne.TabIndex = 2;
            pnlDaphne.Paint += BranchCard_Paint;
            // 
            // brh1
            // 
            brh1.Image = (Image)resources.GetObject("brh1.Image");
            brh1.Location = new Point(70, 14);
            brh1.Name = "brh1";
            brh1.Size = new Size(100, 80);
            brh1.SizeMode = PictureBoxSizeMode.Zoom;
            brh1.TabIndex = 0;
            brh1.TabStop = false;
            // 
            // lblDaphne
            // 
            lblDaphne.BackColor = Color.Transparent;
            lblDaphne.Font = new Font("Georgia", 14F, FontStyle.Bold);
            lblDaphne.ForeColor = Color.FromArgb(43, 38, 35);
            lblDaphne.Location = new Point(0, 98);
            lblDaphne.Name = "lblDaphne";
            lblDaphne.Size = new Size(240, 28);
            lblDaphne.TabIndex = 0;
            lblDaphne.Text = "Daphne";
            lblDaphne.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDaphneNumber
            // 
            lblDaphneNumber.BackColor = Color.Transparent;
            lblDaphneNumber.Font = new Font("Segoe UI", 10F);
            lblDaphneNumber.ForeColor = Color.FromArgb(43, 38, 35);
            lblDaphneNumber.Location = new Point(0, 126);
            lblDaphneNumber.Name = "lblDaphneNumber";
            lblDaphneNumber.Size = new Size(240, 22);
            lblDaphneNumber.TabIndex = 0;
            lblDaphneNumber.Text = "Branch 1";
            lblDaphneNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDaphne
            // 
            btnDaphne.BackColor = Color.FromArgb(74, 93, 78);
            btnDaphne.Cursor = Cursors.Hand;
            btnDaphne.FlatAppearance.BorderSize = 0;
            btnDaphne.FlatStyle = FlatStyle.Flat;
            btnDaphne.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDaphne.ForeColor = Color.FromArgb(251, 248, 243);
            btnDaphne.Location = new Point(30, 154);
            btnDaphne.Name = "btnDaphne";
            btnDaphne.Size = new Size(180, 36);
            btnDaphne.TabIndex = 0;
            btnDaphne.Text = "Open Daphne";
            btnDaphne.UseVisualStyleBackColor = false;
            btnDaphne.Click += btnDaphne_Click;
            // 
            // pnlRainbowCity
            // 
            pnlRainbowCity.BackColor = Color.FromArgb(242, 236, 225);
            pnlRainbowCity.Controls.Add(brh2);
            pnlRainbowCity.Controls.Add(lblRainbowCity);
            pnlRainbowCity.Controls.Add(lblRainbowCityNumber);
            pnlRainbowCity.Controls.Add(btnRainbowCity);
            pnlRainbowCity.Location = new Point(330, 160);
            pnlRainbowCity.Name = "pnlRainbowCity";
            pnlRainbowCity.Size = new Size(240, 205);
            pnlRainbowCity.TabIndex = 3;
            pnlRainbowCity.Paint += BranchCard_Paint;
            // 
            // brh2
            // 
            brh2.Image = (Image)resources.GetObject("brh2.Image");
            brh2.Location = new Point(70, 14);
            brh2.Name = "brh2";
            brh2.Size = new Size(100, 80);
            brh2.SizeMode = PictureBoxSizeMode.Zoom;
            brh2.TabIndex = 0;
            brh2.TabStop = false;
            // 
            // lblRainbowCity
            // 
            lblRainbowCity.BackColor = Color.Transparent;
            lblRainbowCity.Font = new Font("Georgia", 14F, FontStyle.Bold);
            lblRainbowCity.ForeColor = Color.FromArgb(43, 38, 35);
            lblRainbowCity.Location = new Point(0, 98);
            lblRainbowCity.Name = "lblRainbowCity";
            lblRainbowCity.Size = new Size(240, 28);
            lblRainbowCity.TabIndex = 0;
            lblRainbowCity.Text = "Rainbow City";
            lblRainbowCity.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRainbowCityNumber
            // 
            lblRainbowCityNumber.BackColor = Color.Transparent;
            lblRainbowCityNumber.Font = new Font("Segoe UI", 10F);
            lblRainbowCityNumber.ForeColor = Color.FromArgb(43, 38, 35);
            lblRainbowCityNumber.Location = new Point(0, 126);
            lblRainbowCityNumber.Name = "lblRainbowCityNumber";
            lblRainbowCityNumber.Size = new Size(240, 22);
            lblRainbowCityNumber.TabIndex = 0;
            lblRainbowCityNumber.Text = "Branch 2";
            lblRainbowCityNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnRainbowCity
            // 
            btnRainbowCity.BackColor = Color.FromArgb(74, 93, 78);
            btnRainbowCity.Cursor = Cursors.Hand;
            btnRainbowCity.FlatAppearance.BorderSize = 0;
            btnRainbowCity.FlatStyle = FlatStyle.Flat;
            btnRainbowCity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRainbowCity.ForeColor = Color.FromArgb(251, 248, 243);
            btnRainbowCity.Location = new Point(30, 154);
            btnRainbowCity.Name = "btnRainbowCity";
            btnRainbowCity.Size = new Size(180, 36);
            btnRainbowCity.TabIndex = 0;
            btnRainbowCity.Text = "Open Rainbow City";
            btnRainbowCity.UseVisualStyleBackColor = false;
            btnRainbowCity.Click += btnRainbowCity_Click;
            // 
            // pnlAlexanderCity
            // 
            pnlAlexanderCity.BackColor = Color.FromArgb(242, 236, 225);
            pnlAlexanderCity.Controls.Add(brh3);
            pnlAlexanderCity.Controls.Add(lblAlexanderCity);
            pnlAlexanderCity.Controls.Add(lblAlexanderCityNumber);
            pnlAlexanderCity.Controls.Add(btnAlexanderCity);
            pnlAlexanderCity.Location = new Point(600, 160);
            pnlAlexanderCity.Name = "pnlAlexanderCity";
            pnlAlexanderCity.Size = new Size(240, 205);
            pnlAlexanderCity.TabIndex = 4;
            pnlAlexanderCity.Paint += BranchCard_Paint;
            // 
            // brh3
            // 
            brh3.Image = (Image)resources.GetObject("brh3.Image");
            brh3.Location = new Point(70, 14);
            brh3.Name = "brh3";
            brh3.Size = new Size(100, 80);
            brh3.SizeMode = PictureBoxSizeMode.Zoom;
            brh3.TabIndex = 0;
            brh3.TabStop = false;
            brh3.Click += brh3_Click;
            // 
            // lblAlexanderCity
            // 
            lblAlexanderCity.BackColor = Color.Transparent;
            lblAlexanderCity.Font = new Font("Georgia", 14F, FontStyle.Bold);
            lblAlexanderCity.ForeColor = Color.FromArgb(43, 38, 35);
            lblAlexanderCity.Location = new Point(0, 98);
            lblAlexanderCity.Name = "lblAlexanderCity";
            lblAlexanderCity.Size = new Size(240, 28);
            lblAlexanderCity.TabIndex = 0;
            lblAlexanderCity.Text = "Alexander City";
            lblAlexanderCity.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAlexanderCityNumber
            // 
            lblAlexanderCityNumber.BackColor = Color.Transparent;
            lblAlexanderCityNumber.Font = new Font("Segoe UI", 10F);
            lblAlexanderCityNumber.ForeColor = Color.FromArgb(43, 38, 35);
            lblAlexanderCityNumber.Location = new Point(0, 126);
            lblAlexanderCityNumber.Name = "lblAlexanderCityNumber";
            lblAlexanderCityNumber.Size = new Size(240, 22);
            lblAlexanderCityNumber.TabIndex = 0;
            lblAlexanderCityNumber.Text = "Branch 3";
            lblAlexanderCityNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAlexanderCity
            // 
            btnAlexanderCity.BackColor = Color.FromArgb(74, 93, 78);
            btnAlexanderCity.Cursor = Cursors.Hand;
            btnAlexanderCity.FlatAppearance.BorderSize = 0;
            btnAlexanderCity.FlatStyle = FlatStyle.Flat;
            btnAlexanderCity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAlexanderCity.ForeColor = Color.FromArgb(251, 248, 243);
            btnAlexanderCity.Location = new Point(30, 154);
            btnAlexanderCity.Name = "btnAlexanderCity";
            btnAlexanderCity.Size = new Size(180, 36);
            btnAlexanderCity.TabIndex = 0;
            btnAlexanderCity.Text = "Open Alexander City";
            btnAlexanderCity.UseVisualStyleBackColor = false;
            btnAlexanderCity.Click += btnAlexanderCity_Click;
            // 
            // frmAdminConsole
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(251, 248, 243);
            ClientSize = new Size(900, 530);
            Controls.Add(btnExit);
            Controls.Add(pnlAlexanderCity);
            Controls.Add(pnlRainbowCity);
            Controls.Add(pnlDaphne);
            Controls.Add(lblChooseBranch);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(43, 38, 35);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmAdminConsole";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Short, Sweet & Simple – Admin Console";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDaphne.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)brh1).EndInit();
            pnlRainbowCity.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)brh2).EndInit();
            pnlAlexanderCity.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)brh3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblLogo;
        private Label lblTeamName;
        private Label lblSubtitle;
        private Button btnLogOut;
        private Label lblChooseBranch;
        private Button btnExit;
        private Panel pnlDaphne;
        private PictureBox brh1;
        private Label lblDaphne;
        private Label lblDaphneNumber;
        private Button btnDaphne;
        private Panel pnlRainbowCity;
        private PictureBox brh2;
        private Label lblRainbowCity;
        private Label lblRainbowCityNumber;
        private Button btnRainbowCity;
        private Panel pnlAlexanderCity;
        private PictureBox brh3;
        private Label lblAlexanderCity;
        private Label lblAlexanderCityNumber;
        private Button btnAlexanderCity;
    }
}
