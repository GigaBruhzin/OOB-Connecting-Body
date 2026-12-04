namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    partial class CustomerOrderForm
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
            grpCustomer = new GroupBox();
            cboContact = new ComboBox();
            lblContact = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtPhone = new TextBox();
            lblPhone = new Label();
            txtLastName = new TextBox();
            lblLastName = new Label();
            txtFirstName = new TextBox();
            lblFirstName = new Label();
            grpMenu = new GroupBox();
            btnAddItem = new Button();
            nudQuantity = new NumericUpDown();
            lblQuantity = new Label();
            lblSeasonal = new Label();
            lstMenu = new ListBox();
            cboCategory = new ComboBox();
            lblCategory = new Label();
            grpOrder = new GroupBox();
            btnRemoveItem = new Button();
            lstOrderItems = new ListBox();
            grpDetails = new GroupBox();
            cboHeardAbout = new ComboBox();
            lblHeardAbout = new Label();
            txtGiftNote = new TextBox();
            lblGiftNote = new Label();
            txtInstructions = new TextBox();
            lblInstructions = new Label();
            lblAllergyStatement = new Label();
            txtAllergies = new TextBox();
            lblAllergies = new Label();
            rdoDelivery = new RadioButton();
            rdoPickup = new RadioButton();
            cboTime = new ComboBox();
            lblTime = new Label();
            dtpRequestedDate = new DateTimePicker();
            lblDate = new Label();
            lblHelp = new Label();
            btnBack = new Button();
            btnReviewOrder = new Button();
            pnlHeader.SuspendLayout();
            grpCustomer.SuspendLayout();
            grpMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            grpOrder.SuspendLayout();
            grpDetails.SuspendLayout();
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
            lblTitle.Size = new Size(600, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Place an Order";
            //
            // grpCustomer
            //
            grpCustomer.Controls.Add(cboContact);
            grpCustomer.Controls.Add(lblContact);
            grpCustomer.Controls.Add(txtEmail);
            grpCustomer.Controls.Add(lblEmail);
            grpCustomer.Controls.Add(txtPhone);
            grpCustomer.Controls.Add(lblPhone);
            grpCustomer.Controls.Add(txtLastName);
            grpCustomer.Controls.Add(lblLastName);
            grpCustomer.Controls.Add(txtFirstName);
            grpCustomer.Controls.Add(lblFirstName);
            grpCustomer.Location = new Point(20, 85);
            grpCustomer.Name = "grpCustomer";
            grpCustomer.Size = new Size(480, 235);
            grpCustomer.TabIndex = 1;
            grpCustomer.TabStop = false;
            grpCustomer.Text = "1. Your Information";
            //
            // lblFirstName
            //
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(15, 35);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(90, 21);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First name:";
            //
            // txtFirstName
            //
            txtFirstName.Location = new Point(150, 32);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(310, 29);
            txtFirstName.TabIndex = 1;
            //
            // lblLastName
            //
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(15, 75);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(88, 21);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last name:";
            //
            // txtLastName
            //
            txtLastName.Location = new Point(150, 72);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(310, 29);
            txtLastName.TabIndex = 3;
            //
            // lblPhone
            //
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(15, 115);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(57, 21);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone:";
            //
            // txtPhone
            //
            txtPhone.Location = new Point(150, 112);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "(334) 555-0123";
            txtPhone.Size = new Size(310, 29);
            txtPhone.TabIndex = 5;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(15, 155);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(51, 21);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email:";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(150, 152);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(310, 29);
            txtEmail.TabIndex = 7;
            //
            // lblContact
            //
            lblContact.AutoSize = true;
            lblContact.Location = new Point(15, 195);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(122, 21);
            lblContact.TabIndex = 8;
            lblContact.Text = "Contact me by:";
            //
            // cboContact
            //
            cboContact.DropDownStyle = ComboBoxStyle.DropDownList;
            cboContact.FormattingEnabled = true;
            cboContact.Items.AddRange(new object[] { "Phone call", "Text message", "Email", "Facebook message" });
            cboContact.Location = new Point(150, 192);
            cboContact.Name = "cboContact";
            cboContact.Size = new Size(220, 29);
            cboContact.TabIndex = 9;
            //
            // grpMenu
            //
            grpMenu.Controls.Add(btnAddItem);
            grpMenu.Controls.Add(nudQuantity);
            grpMenu.Controls.Add(lblQuantity);
            grpMenu.Controls.Add(lblSeasonal);
            grpMenu.Controls.Add(lstMenu);
            grpMenu.Controls.Add(cboCategory);
            grpMenu.Controls.Add(lblCategory);
            grpMenu.Location = new Point(20, 330);
            grpMenu.Name = "grpMenu";
            grpMenu.Size = new Size(480, 325);
            grpMenu.TabIndex = 2;
            grpMenu.TabStop = false;
            grpMenu.Text = "2. Choose Your Treats";
            //
            // lblCategory
            //
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(15, 35);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(79, 21);
            lblCategory.TabIndex = 0;
            lblCategory.Text = "Category:";
            //
            // cboCategory
            //
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FormattingEnabled = true;
            cboCategory.Items.AddRange(new object[] { "All", "Cookies", "Brownies", "Cakes", "Seasonal" });
            cboCategory.Location = new Point(150, 32);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(220, 29);
            cboCategory.TabIndex = 1;
            //
            // lstMenu
            //
            lstMenu.FormattingEnabled = true;
            lstMenu.ItemHeight = 21;
            lstMenu.Items.AddRange(new object[] { "Chocolate Chip Cookies (1 dozen)   $18.00", "Oatmeal Raisin Cookies (1 dozen)   $18.00", "Fudge Brownies (6 pieces)   $15.00", "Lemon Pound Cake (loaf)   $28.00", "Pumpkin Spice Cookies (1 dozen)   SOLD OUT" });
            lstMenu.Location = new Point(15, 72);
            lstMenu.Name = "lstMenu";
            lstMenu.Size = new Size(450, 151);
            lstMenu.TabIndex = 2;
            //
            // lblSeasonal
            //
            lblSeasonal.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            lblSeasonal.Location = new Point(15, 228);
            lblSeasonal.Name = "lblSeasonal";
            lblSeasonal.Size = new Size(450, 25);
            lblSeasonal.TabIndex = 3;
            lblSeasonal.Text = "Fall special: pumpkin treats are back for a limited time!";
            //
            // lblQuantity
            //
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(15, 273);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(73, 21);
            lblQuantity.TabIndex = 4;
            lblQuantity.Text = "Quantity:";
            //
            // nudQuantity
            //
            nudQuantity.Location = new Point(100, 270);
            nudQuantity.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(80, 29);
            nudQuantity.TabIndex = 5;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnAddItem
            //
            btnAddItem.Location = new Point(210, 260);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(255, 50);
            btnAddItem.TabIndex = 6;
            btnAddItem.Text = "&Add to Order";
            btnAddItem.UseVisualStyleBackColor = true;
            //
            // grpOrder
            //
            grpOrder.Controls.Add(btnRemoveItem);
            grpOrder.Controls.Add(lstOrderItems);
            grpOrder.Location = new Point(520, 85);
            grpOrder.Name = "grpOrder";
            grpOrder.Size = new Size(484, 200);
            grpOrder.TabIndex = 3;
            grpOrder.TabStop = false;
            grpOrder.Text = "3. Your Order";
            //
            // lstOrderItems
            //
            lstOrderItems.FormattingEnabled = true;
            lstOrderItems.ItemHeight = 21;
            lstOrderItems.Location = new Point(15, 32);
            lstOrderItems.Name = "lstOrderItems";
            lstOrderItems.Size = new Size(454, 109);
            lstOrderItems.TabIndex = 0;
            //
            // btnRemoveItem
            //
            btnRemoveItem.Location = new Point(15, 145);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(200, 45);
            btnRemoveItem.TabIndex = 1;
            btnRemoveItem.Text = "&Remove Item";
            btnRemoveItem.UseVisualStyleBackColor = true;
            //
            // grpDetails
            //
            grpDetails.Controls.Add(cboHeardAbout);
            grpDetails.Controls.Add(lblHeardAbout);
            grpDetails.Controls.Add(txtGiftNote);
            grpDetails.Controls.Add(lblGiftNote);
            grpDetails.Controls.Add(txtInstructions);
            grpDetails.Controls.Add(lblInstructions);
            grpDetails.Controls.Add(lblAllergyStatement);
            grpDetails.Controls.Add(txtAllergies);
            grpDetails.Controls.Add(lblAllergies);
            grpDetails.Controls.Add(rdoDelivery);
            grpDetails.Controls.Add(rdoPickup);
            grpDetails.Controls.Add(cboTime);
            grpDetails.Controls.Add(lblTime);
            grpDetails.Controls.Add(dtpRequestedDate);
            grpDetails.Controls.Add(lblDate);
            grpDetails.Location = new Point(520, 295);
            grpDetails.Name = "grpDetails";
            grpDetails.Size = new Size(484, 360);
            grpDetails.TabIndex = 4;
            grpDetails.TabStop = false;
            grpDetails.Text = "4. Pickup or Delivery";
            //
            // lblDate
            //
            lblDate.AutoSize = true;
            lblDate.Location = new Point(15, 35);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(45, 21);
            lblDate.TabIndex = 0;
            lblDate.Text = "Date:";
            //
            // dtpRequestedDate
            //
            dtpRequestedDate.Format = DateTimePickerFormat.Short;
            dtpRequestedDate.Location = new Point(150, 32);
            dtpRequestedDate.Name = "dtpRequestedDate";
            dtpRequestedDate.Size = new Size(200, 29);
            dtpRequestedDate.TabIndex = 1;
            //
            // lblTime
            //
            lblTime.AutoSize = true;
            lblTime.Location = new Point(15, 75);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(47, 21);
            lblTime.TabIndex = 2;
            lblTime.Text = "Time:";
            //
            // cboTime
            //
            cboTime.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTime.FormattingEnabled = true;
            cboTime.Items.AddRange(new object[] { "9:00 AM", "11:00 AM", "1:00 PM", "3:00 PM", "5:00 PM" });
            cboTime.Location = new Point(150, 72);
            cboTime.Name = "cboTime";
            cboTime.Size = new Size(200, 29);
            cboTime.TabIndex = 3;
            //
            // rdoPickup
            //
            rdoPickup.AutoSize = true;
            rdoPickup.Checked = true;
            rdoPickup.Location = new Point(150, 110);
            rdoPickup.Name = "rdoPickup";
            rdoPickup.Size = new Size(74, 25);
            rdoPickup.TabIndex = 4;
            rdoPickup.TabStop = true;
            rdoPickup.Text = "Pickup";
            rdoPickup.UseVisualStyleBackColor = true;
            //
            // rdoDelivery
            //
            rdoDelivery.AutoSize = true;
            rdoDelivery.Location = new Point(270, 110);
            rdoDelivery.Name = "rdoDelivery";
            rdoDelivery.Size = new Size(86, 25);
            rdoDelivery.TabIndex = 5;
            rdoDelivery.Text = "Delivery";
            rdoDelivery.UseVisualStyleBackColor = true;
            //
            // lblAllergies
            //
            lblAllergies.AutoSize = true;
            lblAllergies.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAllergies.Location = new Point(15, 148);
            lblAllergies.Name = "lblAllergies";
            lblAllergies.Size = new Size(90, 21);
            lblAllergies.TabIndex = 6;
            lblAllergies.Text = "Allergies: *";
            //
            // txtAllergies
            //
            txtAllergies.Location = new Point(150, 145);
            txtAllergies.Name = "txtAllergies";
            txtAllergies.PlaceholderText = "Type your allergies or None";
            txtAllergies.Size = new Size(315, 29);
            txtAllergies.TabIndex = 7;
            //
            // lblAllergyStatement
            //
            lblAllergyStatement.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblAllergyStatement.Location = new Point(15, 180);
            lblAllergyStatement.Name = "lblAllergyStatement";
            lblAllergyStatement.Size = new Size(455, 40);
            lblAllergyStatement.TabIndex = 8;
            lblAllergyStatement.Text = "Our kitchen uses wheat, eggs, dairy, and nuts. Please list every allergy so we can keep you safe.";
            //
            // lblInstructions
            //
            lblInstructions.AutoSize = true;
            lblInstructions.Location = new Point(15, 228);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new Size(110, 21);
            lblInstructions.TabIndex = 9;
            lblInstructions.Text = "Special notes:";
            //
            // txtInstructions
            //
            txtInstructions.Location = new Point(150, 225);
            txtInstructions.Name = "txtInstructions";
            txtInstructions.Size = new Size(315, 29);
            txtInstructions.TabIndex = 10;
            //
            // lblGiftNote
            //
            lblGiftNote.AutoSize = true;
            lblGiftNote.Location = new Point(15, 268);
            lblGiftNote.Name = "lblGiftNote";
            lblGiftNote.Size = new Size(132, 21);
            lblGiftNote.TabIndex = 11;
            lblGiftNote.Text = "Gift / event note:";
            //
            // txtGiftNote
            //
            txtGiftNote.Location = new Point(150, 265);
            txtGiftNote.Name = "txtGiftNote";
            txtGiftNote.PlaceholderText = "Optional";
            txtGiftNote.Size = new Size(315, 29);
            txtGiftNote.TabIndex = 12;
            //
            // lblHeardAbout
            //
            lblHeardAbout.AutoSize = true;
            lblHeardAbout.Location = new Point(15, 313);
            lblHeardAbout.Name = "lblHeardAbout";
            lblHeardAbout.Size = new Size(205, 21);
            lblHeardAbout.TabIndex = 13;
            lblHeardAbout.Text = "How did you hear about us?";
            //
            // cboHeardAbout
            //
            cboHeardAbout.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHeardAbout.FormattingEnabled = true;
            cboHeardAbout.Items.AddRange(new object[] { "Church", "Facebook", "Coworker", "Café", "Referral", "Other" });
            cboHeardAbout.Location = new Point(230, 310);
            cboHeardAbout.Name = "cboHeardAbout";
            cboHeardAbout.Size = new Size(235, 29);
            cboHeardAbout.TabIndex = 14;
            //
            // lblHelp
            //
            lblHelp.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            lblHelp.Location = new Point(20, 668);
            lblHelp.Name = "lblHelp";
            lblHelp.Size = new Size(610, 50);
            lblHelp.TabIndex = 7;
            lblHelp.Text = "Need help placing an order? Message Olive Branch Bakes directly and I’ll help you.";
            //
            // btnBack
            //
            btnBack.Location = new Point(650, 665);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(160, 55);
            btnBack.TabIndex = 6;
            btnBack.Text = "&Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            //
            // btnReviewOrder
            //
            btnReviewOrder.Location = new Point(824, 665);
            btnReviewOrder.Name = "btnReviewOrder";
            btnReviewOrder.Size = new Size(180, 55);
            btnReviewOrder.TabIndex = 5;
            btnReviewOrder.Text = "Re&view Order";
            btnReviewOrder.UseVisualStyleBackColor = true;
            btnReviewOrder.Click += btnReviewOrder_Click;
            //
            // CustomerOrderForm
            //
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBack;
            ClientSize = new Size(1024, 735);
            Controls.Add(btnReviewOrder);
            Controls.Add(btnBack);
            Controls.Add(lblHelp);
            Controls.Add(grpDetails);
            Controls.Add(grpOrder);
            Controls.Add(grpMenu);
            Controls.Add(grpCustomer);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CustomerOrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes - Place an Order";
            pnlHeader.ResumeLayout(false);
            grpCustomer.ResumeLayout(false);
            grpCustomer.PerformLayout();
            grpMenu.ResumeLayout(false);
            grpMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            grpOrder.ResumeLayout(false);
            grpDetails.ResumeLayout(false);
            grpDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private GroupBox grpCustomer;
        private ComboBox cboContact;
        private Label lblContact;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtPhone;
        private Label lblPhone;
        private TextBox txtLastName;
        private Label lblLastName;
        private TextBox txtFirstName;
        private Label lblFirstName;
        private GroupBox grpMenu;
        private Button btnAddItem;
        private NumericUpDown nudQuantity;
        private Label lblQuantity;
        private Label lblSeasonal;
        private ListBox lstMenu;
        private ComboBox cboCategory;
        private Label lblCategory;
        private GroupBox grpOrder;
        private Button btnRemoveItem;
        private ListBox lstOrderItems;
        private GroupBox grpDetails;
        private ComboBox cboHeardAbout;
        private Label lblHeardAbout;
        private TextBox txtGiftNote;
        private Label lblGiftNote;
        private TextBox txtInstructions;
        private Label lblInstructions;
        private Label lblAllergyStatement;
        private TextBox txtAllergies;
        private Label lblAllergies;
        private RadioButton rdoDelivery;
        private RadioButton rdoPickup;
        private ComboBox cboTime;
        private Label lblTime;
        private DateTimePicker dtpRequestedDate;
        private Label lblDate;
        private Label lblHelp;
        private Button btnBack;
        private Button btnReviewOrder;
    }
}
