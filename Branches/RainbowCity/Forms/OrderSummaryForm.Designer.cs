namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    partial class OrderSummaryForm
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
            lblCustomerType = new Label();
            lblContactInfo = new Label();
            lblCustomerName = new Label();
            grpItems = new GroupBox();
            lblTotal = new Label();
            lstSummary = new ListBox();
            grpDetails = new GroupBox();
            lblStatus = new Label();
            lblAllergies = new Label();
            lblNotes = new Label();
            lblPickup = new Label();
            lblConfirmNote = new Label();
            btnEditOrder = new Button();
            btnSubmit = new Button();
            pnlHeader.SuspendLayout();
            grpCustomer.SuspendLayout();
            grpItems.SuspendLayout();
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
            lblTitle.Text = "Order Summary";
            //
            // grpCustomer
            //
            grpCustomer.Controls.Add(lblCustomerType);
            grpCustomer.Controls.Add(lblContactInfo);
            grpCustomer.Controls.Add(lblCustomerName);
            grpCustomer.Location = new Point(20, 85);
            grpCustomer.Name = "grpCustomer";
            grpCustomer.Size = new Size(480, 150);
            grpCustomer.TabIndex = 1;
            grpCustomer.TabStop = false;
            grpCustomer.Text = "Customer";
            //
            // lblCustomerName
            //
            lblCustomerName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCustomerName.Location = new Point(15, 32);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(450, 30);
            lblCustomerName.TabIndex = 0;
            lblCustomerName.Text = "Sample Customer";
            //
            // lblContactInfo
            //
            lblContactInfo.Location = new Point(15, 70);
            lblContactInfo.Name = "lblContactInfo";
            lblContactInfo.Size = new Size(450, 30);
            lblContactInfo.TabIndex = 1;
            lblContactInfo.Text = "(334) 555-0123  •  Contact by text message";
            //
            // lblCustomerType
            //
            lblCustomerType.Location = new Point(15, 105);
            lblCustomerType.Name = "lblCustomerType";
            lblCustomerType.Size = new Size(450, 30);
            lblCustomerType.TabIndex = 2;
            lblCustomerType.Text = "Ordering as: Guest";
            //
            // grpItems
            //
            grpItems.Controls.Add(lblTotal);
            grpItems.Controls.Add(lstSummary);
            grpItems.Location = new Point(20, 245);
            grpItems.Name = "grpItems";
            grpItems.Size = new Size(480, 300);
            grpItems.TabIndex = 2;
            grpItems.TabStop = false;
            grpItems.Text = "Items";
            //
            // lstSummary
            //
            lstSummary.FormattingEnabled = true;
            lstSummary.ItemHeight = 21;
            lstSummary.Items.AddRange(new object[] { "1  x  Chocolate Chip Cookies (1 dozen)   $18.00", "1  x  Lemon Pound Cake (loaf)   $28.00" });
            lstSummary.Location = new Point(15, 32);
            lstSummary.Name = "lstSummary";
            lstSummary.Size = new Size(450, 214);
            lstSummary.TabIndex = 0;
            //
            // lblTotal
            //
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotal.Location = new Point(15, 255);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(450, 30);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "Estimated total: $46.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            //
            // grpDetails
            //
            grpDetails.Controls.Add(lblStatus);
            grpDetails.Controls.Add(lblAllergies);
            grpDetails.Controls.Add(lblNotes);
            grpDetails.Controls.Add(lblPickup);
            grpDetails.Location = new Point(520, 85);
            grpDetails.Name = "grpDetails";
            grpDetails.Size = new Size(484, 300);
            grpDetails.TabIndex = 3;
            grpDetails.TabStop = false;
            grpDetails.Text = "Pickup or Delivery";
            //
            // lblPickup
            //
            lblPickup.Location = new Point(15, 35);
            lblPickup.Name = "lblPickup";
            lblPickup.Size = new Size(455, 30);
            lblPickup.TabIndex = 0;
            lblPickup.Text = "Pickup  •  Saturday 10/31 at 11:00 AM";
            //
            // lblAllergies
            //
            lblAllergies.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAllergies.Location = new Point(15, 80);
            lblAllergies.Name = "lblAllergies";
            lblAllergies.Size = new Size(455, 30);
            lblAllergies.TabIndex = 1;
            lblAllergies.Text = "Allergies: None";
            //
            // lblNotes
            //
            lblNotes.Location = new Point(15, 125);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(455, 90);
            lblNotes.TabIndex = 2;
            lblNotes.Text = "Notes: Happy Birthday, Grandma!";
            //
            // lblStatus
            //
            lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStatus.Location = new Point(15, 250);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(455, 30);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status: Pending";
            //
            // lblConfirmNote
            //
            lblConfirmNote.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            lblConfirmNote.Location = new Point(520, 400);
            lblConfirmNote.Name = "lblConfirmNote";
            lblConfirmNote.Size = new Size(484, 80);
            lblConfirmNote.TabIndex = 4;
            lblConfirmNote.Text = "Your order is not confirmed until Olive Branch Bakes responds with availability, total price, and pickup or delivery details.";
            //
            // btnEditOrder
            //
            btnEditOrder.Location = new Point(520, 490);
            btnEditOrder.Name = "btnEditOrder";
            btnEditOrder.Size = new Size(180, 55);
            btnEditOrder.TabIndex = 6;
            btnEditOrder.Text = "&Back to Edit";
            btnEditOrder.UseVisualStyleBackColor = true;
            btnEditOrder.Click += btnEditOrder_Click;
            //
            // btnSubmit
            //
            btnSubmit.Location = new Point(714, 490);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(290, 55);
            btnSubmit.TabIndex = 5;
            btnSubmit.Text = "&Submit Order Request";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            //
            // OrderSummaryForm
            //
            AcceptButton = btnSubmit;
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnEditOrder;
            ClientSize = new Size(1024, 570);
            Controls.Add(btnSubmit);
            Controls.Add(btnEditOrder);
            Controls.Add(lblConfirmNote);
            Controls.Add(grpDetails);
            Controls.Add(grpItems);
            Controls.Add(grpCustomer);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "OrderSummaryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes - Order Summary";
            pnlHeader.ResumeLayout(false);
            grpCustomer.ResumeLayout(false);
            grpItems.ResumeLayout(false);
            grpDetails.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private GroupBox grpCustomer;
        private Label lblCustomerType;
        private Label lblContactInfo;
        private Label lblCustomerName;
        private GroupBox grpItems;
        private Label lblTotal;
        private ListBox lstSummary;
        private GroupBox grpDetails;
        private Label lblStatus;
        private Label lblAllergies;
        private Label lblNotes;
        private Label lblPickup;
        private Label lblConfirmNote;
        private Button btnEditOrder;
        private Button btnSubmit;
    }
}
