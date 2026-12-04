namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    partial class AdminConsoleForm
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
            grpOrders = new GroupBox();
            btnUpdateStatus = new Button();
            cboStatus = new ComboBox();
            lblStatus = new Label();
            lblAllergyWarning = new Label();
            lstOrders = new ListBox();
            grpMenu = new GroupBox();
            btnMarkSoldOut = new Button();
            btnEditProduct = new Button();
            btnAddProduct = new Button();
            lstProducts = new ListBox();
            btnLogOut = new Button();
            pnlHeader.SuspendLayout();
            grpOrders.SuspendLayout();
            grpMenu.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1024, 70);
            pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(700, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Baker Console";
            //
            // grpOrders
            //
            grpOrders.Controls.Add(btnUpdateStatus);
            grpOrders.Controls.Add(cboStatus);
            grpOrders.Controls.Add(lblStatus);
            grpOrders.Controls.Add(lblAllergyWarning);
            grpOrders.Controls.Add(lstOrders);
            grpOrders.Location = new Point(20, 85);
            grpOrders.Name = "grpOrders";
            grpOrders.Size = new Size(984, 300);
            grpOrders.TabIndex = 1;
            grpOrders.TabStop = false;
            grpOrders.Text = "Order Requests (by pickup date)";
            //
            // lstOrders
            //
            lstOrders.FormattingEnabled = true;
            lstOrders.ItemHeight = 21;
            lstOrders.Items.AddRange(new object[] { "#1001   Sat 10/31  11:00 AM   Sample Customer (Guest)      Pickup     Pending", "#1002   Sat 10/31   3:00 PM   Sample Regular (Account)    Delivery   Confirmed   ! Tree nuts", "#1003   Mon 11/02   9:00 AM   Sample Café (Guest)            Pickup     Pending" });
            lstOrders.Location = new Point(15, 32);
            lstOrders.Name = "lstOrders";
            lstOrders.Size = new Size(954, 172);
            lstOrders.TabIndex = 0;
            //
            // lblAllergyWarning
            //
            lblAllergyWarning.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAllergyWarning.Location = new Point(15, 210);
            lblAllergyWarning.Name = "lblAllergyWarning";
            lblAllergyWarning.Size = new Size(954, 25);
            lblAllergyWarning.TabIndex = 1;
            lblAllergyWarning.Text = "! = the customer listed an allergy. Check the items before confirming.";
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(15, 253);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(97, 21);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "New status:";
            //
            // cboStatus
            //
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "Pending", "Confirmed", "In Progress", "Ready", "Picked Up", "Cancelled" });
            cboStatus.Location = new Point(125, 250);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(200, 29);
            cboStatus.TabIndex = 3;
            //
            // btnUpdateStatus
            //
            btnUpdateStatus.Location = new Point(340, 240);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(200, 50);
            btnUpdateStatus.TabIndex = 4;
            btnUpdateStatus.Text = "&Update Status";
            btnUpdateStatus.UseVisualStyleBackColor = true;
            //
            // grpMenu
            //
            grpMenu.Controls.Add(btnMarkSoldOut);
            grpMenu.Controls.Add(btnEditProduct);
            grpMenu.Controls.Add(btnAddProduct);
            grpMenu.Controls.Add(lstProducts);
            grpMenu.Location = new Point(20, 395);
            grpMenu.Name = "grpMenu";
            grpMenu.Size = new Size(984, 220);
            grpMenu.TabIndex = 2;
            grpMenu.TabStop = false;
            grpMenu.Text = "Weekly Menu";
            //
            // lstProducts
            //
            lstProducts.FormattingEnabled = true;
            lstProducts.ItemHeight = 21;
            lstProducts.Items.AddRange(new object[] { "Chocolate Chip Cookies     Cookies    $18.00   Available", "Fudge Brownies                Brownies   $15.00   Available", "Lemon Pound Cake            Cakes       $28.00   Available", "Pumpkin Spice Cookies     Seasonal   $20.00   Sold Out" });
            lstProducts.Location = new Point(15, 32);
            lstProducts.Name = "lstProducts";
            lstProducts.Size = new Size(700, 172);
            lstProducts.TabIndex = 0;
            //
            // btnAddProduct
            //
            btnAddProduct.Location = new Point(730, 32);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(240, 50);
            btnAddProduct.TabIndex = 1;
            btnAddProduct.Text = "&Add Product";
            btnAddProduct.UseVisualStyleBackColor = true;
            //
            // btnEditProduct
            //
            btnEditProduct.Location = new Point(730, 92);
            btnEditProduct.Name = "btnEditProduct";
            btnEditProduct.Size = new Size(240, 50);
            btnEditProduct.TabIndex = 2;
            btnEditProduct.Text = "&Edit Price";
            btnEditProduct.UseVisualStyleBackColor = true;
            //
            // btnMarkSoldOut
            //
            btnMarkSoldOut.Location = new Point(730, 152);
            btnMarkSoldOut.Name = "btnMarkSoldOut";
            btnMarkSoldOut.Size = new Size(240, 50);
            btnMarkSoldOut.TabIndex = 3;
            btnMarkSoldOut.Text = "Mark &Sold Out";
            btnMarkSoldOut.UseVisualStyleBackColor = true;
            //
            // btnLogOut
            //
            btnLogOut.Location = new Point(844, 630);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(160, 55);
            btnLogOut.TabIndex = 3;
            btnLogOut.Text = "&Log Out";
            btnLogOut.UseVisualStyleBackColor = true;
            btnLogOut.Click += btnLogOut_Click;
            //
            // AdminConsoleForm
            //
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnLogOut;
            ClientSize = new Size(1024, 705);
            Controls.Add(btnLogOut);
            Controls.Add(grpMenu);
            Controls.Add(grpOrders);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminConsoleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes - Baker Console";
            pnlHeader.ResumeLayout(false);
            grpOrders.ResumeLayout(false);
            grpOrders.PerformLayout();
            grpMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private GroupBox grpOrders;
        private Button btnUpdateStatus;
        private ComboBox cboStatus;
        private Label lblStatus;
        private Label lblAllergyWarning;
        private ListBox lstOrders;
        private GroupBox grpMenu;
        private Button btnMarkSoldOut;
        private Button btnEditProduct;
        private Button btnAddProduct;
        private ListBox lstProducts;
        private Button btnLogOut;
    }
}
