namespace OliveBranchBakes.Branches.Daphne.Forms
{
    partial class AdminConsole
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminConsole));
            btnHome = new PictureBox();
            txtAdminInfo = new TextBox();
            btnCompleteAdmin = new Button();
            btnCustomer = new Button();
            btnAdd = new Button();
            txtFood = new TextBox();
            txtPrice = new TextBox();
            cmbAllergy = new ComboBox();
            lblFood = new Label();
            lblPrice = new Label();
            lblAllergy = new Label();
            dataMenu = new DataGridView();
            cmbType = new ComboBox();
            label1 = new Label();
            lblStatus = new Label();
            btnRemove = new Button();
            ((System.ComponentModel.ISupportInitialize)btnHome).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataMenu).BeginInit();
            SuspendLayout();
            // 
            // btnHome
            // 
            btnHome.Image = (Image)resources.GetObject("btnHome.Image");
            btnHome.Location = new Point(12, 12);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(100, 120);
            btnHome.TabIndex = 9;
            btnHome.TabStop = false;
            btnHome.Click += btnHome_Click;
            // 
            // txtAdminInfo
            // 
            txtAdminInfo.Location = new Point(270, 12);
            txtAdminInfo.Multiline = true;
            txtAdminInfo.Name = "txtAdminInfo";
            txtAdminInfo.ReadOnly = true;
            txtAdminInfo.Size = new Size(692, 35);
            txtAdminInfo.TabIndex = 10;
            // 
            // btnCompleteAdmin
            // 
            btnCompleteAdmin.Location = new Point(877, 467);
            btnCompleteAdmin.Name = "btnCompleteAdmin";
            btnCompleteAdmin.Size = new Size(149, 85);
            btnCompleteAdmin.TabIndex = 11;
            btnCompleteAdmin.Text = "End Admin Tree";
            btnCompleteAdmin.UseVisualStyleBackColor = true;
            btnCompleteAdmin.Click += btnCompleteAdmin_Click;
            // 
            // btnCustomer
            // 
            btnCustomer.Location = new Point(722, 467);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(149, 85);
            btnCustomer.TabIndex = 12;
            btnCustomer.Text = "View As Customer";
            btnCustomer.UseVisualStyleBackColor = true;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(567, 467);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(149, 85);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "Add Menu Item";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtFood
            // 
            txtFood.Location = new Point(82, 371);
            txtFood.Name = "txtFood";
            txtFood.Size = new Size(187, 23);
            txtFood.TabIndex = 14;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(82, 400);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(187, 23);
            txtPrice.TabIndex = 15;
            // 
            // cmbAllergy
            // 
            cmbAllergy.FormattingEnabled = true;
            cmbAllergy.Location = new Point(82, 458);
            cmbAllergy.Name = "cmbAllergy";
            cmbAllergy.Size = new Size(187, 23);
            cmbAllergy.TabIndex = 16;
            cmbAllergy.Text = "Select Allergy";
            // 
            // lblFood
            // 
            lblFood.AutoSize = true;
            lblFood.Location = new Point(10, 374);
            lblFood.Name = "lblFood";
            lblFood.Size = new Size(66, 15);
            lblFood.TabIndex = 17;
            lblFood.Text = "Item Name";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(10, 403);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(60, 15);
            lblPrice.TabIndex = 18;
            lblPrice.Text = "Item Price";
            // 
            // lblAllergy
            // 
            lblAllergy.AutoSize = true;
            lblAllergy.Location = new Point(4, 461);
            lblAllergy.Name = "lblAllergy";
            lblAllergy.Size = new Size(66, 15);
            lblAllergy.TabIndex = 19;
            lblAllergy.Text = "Allergy Tag";
            // 
            // dataMenu
            // 
            dataMenu.BackgroundColor = Color.Ivory;
            dataMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataMenu.Location = new Point(270, 53);
            dataMenu.Name = "dataMenu";
            dataMenu.Size = new Size(544, 290);
            dataMenu.TabIndex = 22;
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(82, 429);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(187, 23);
            cmbType.TabIndex = 23;
            cmbType.Text = "Select Category";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 432);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 24;
            label1.Text = "Food Type";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(476, 379);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 15);
            lblStatus.TabIndex = 25;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(412, 467);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(149, 85);
            btnRemove.TabIndex = 26;
            btnRemove.Text = "Remove Menu Item";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // AdminConsole
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(228, 221, 203);
            ClientSize = new Size(1038, 564);
            Controls.Add(btnRemove);
            Controls.Add(lblStatus);
            Controls.Add(label1);
            Controls.Add(cmbType);
            Controls.Add(dataMenu);
            Controls.Add(lblAllergy);
            Controls.Add(lblPrice);
            Controls.Add(lblFood);
            Controls.Add(cmbAllergy);
            Controls.Add(txtPrice);
            Controls.Add(txtFood);
            Controls.Add(btnAdd);
            Controls.Add(btnCustomer);
            Controls.Add(btnCompleteAdmin);
            Controls.Add(txtAdminInfo);
            Controls.Add(btnHome);
            Name = "AdminConsole";
            Text = "AdminConsole";
            Load += AdminConsole_Load;
            ((System.ComponentModel.ISupportInitialize)btnHome).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataMenu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox btnHome;
        private TextBox txtAdminInfo;
        private Button btnCompleteAdmin;
        private Button btnCustomer;
        private Button btnAdd;
        private TextBox txtFood;
        private TextBox txtPrice;
        private ComboBox cmbAllergy;
        private Label lblFood;
        private Label lblPrice;
        private Label lblAllergy;
        private DataGridView dataMenu;
        private ComboBox cmbType;
        private Label label1;
        private Label lblStatus;
        private Button btnRemove;
    }
}