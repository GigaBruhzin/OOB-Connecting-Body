namespace global_admin_pannel
{
    partial class ADMIN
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ADMIN));
            brh2 = new PictureBox();
            brh3 = new PictureBox();
            lblGlbAdmin = new Label();
            brh1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)brh2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)brh3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)brh1).BeginInit();
            SuspendLayout();
            // 
            // brh2
            // 
            brh2.Location = new Point(287, 118);
            brh2.Name = "brh2";
            brh2.Size = new Size(100, 117);
            brh2.TabIndex = 1;
            brh2.TabStop = false;
            brh2.Click += brh2_Click;
            // 
            // brh3
            // 
            brh3.Location = new Point(482, 118);
            brh3.Name = "brh3";
            brh3.Size = new Size(100, 117);
            brh3.TabIndex = 2;
            brh3.TabStop = false;
            brh3.Click += brh3_Click;
            // 
            // lblGlbAdmin
            // 
            lblGlbAdmin.AutoSize = true;
            lblGlbAdmin.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGlbAdmin.ForeColor = Color.DarkOliveGreen;
            lblGlbAdmin.Location = new Point(206, 9);
            lblGlbAdmin.Name = "lblGlbAdmin";
            lblGlbAdmin.Size = new Size(275, 29);
            lblGlbAdmin.TabIndex = 3;
            lblGlbAdmin.Text = "Global Admin Pannel";
            // 
            // brh1
            // 
            brh1.Image = (Image)resources.GetObject("brh1.Image");
            brh1.Location = new Point(100, 118);
            brh1.Name = "brh1";
            brh1.Size = new Size(100, 120);
            brh1.TabIndex = 8;
            brh1.TabStop = false;
            brh1.Click += brh1_Click_1;
            // 
            // ADMIN
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(254, 242, 177);
            ClientSize = new Size(679, 360);
            Controls.Add(brh1);
            Controls.Add(lblGlbAdmin);
            Controls.Add(brh3);
            Controls.Add(brh2);
            MaximizeBox = false;
            Name = "ADMIN";
            ShowIcon = false;
            Text = "ADMIN";
            ((System.ComponentModel.ISupportInitialize)brh2).EndInit();
            ((System.ComponentModel.ISupportInitialize)brh3).EndInit();
            ((System.ComponentModel.ISupportInitialize)brh1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox brh2;
        private PictureBox brh3;
        private Label lblGlbAdmin;
        private PictureBox brh1;
    }
}
