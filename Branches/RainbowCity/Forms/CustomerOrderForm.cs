using System.Globalization;
using OliveBranchBakes.Branches.RainbowCity.Models;
using OliveBranchBakes.Branches.RainbowCity.Services;

namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    // Ordering form: browse categories, add items to the cart, change or remove lines,
    // and see a running subtotal. The rules live in MenuService, ShoppingCart, and (3C)
    // OrderService / SchedulingService / PricingService; this form only collects input and shows results.
    public partial class CustomerOrderForm : Form
    {
        private static readonly CultureInfo US = CultureInfo.GetCultureInfo("en-US");

        private readonly MenuService menuService;
        private readonly OrderService orderService;
        private readonly ShoppingCart cart;
        private readonly AccountCustomer account;   // null when ordering as a guest
        private readonly List<ProductCategory?> categoryChoices = new List<ProductCategory?>();

        // Added in code for 3B: large touch-friendly controls and the running subtotal.
        private Button btnMinus;
        private Button btnPlus;
        private Button btnChangeQuantity;
        private Label lblSubtotal;

        // Guest order.
        public CustomerOrderForm()
            : this(null)
        {
        }

        // Signed-in order: the account's name, phone, and email fill in automatically.
        public CustomerOrderForm(AccountCustomer account)
        {
            InitializeComponent();

            this.account = account;
            menuService = new MenuService();
            orderService = new OrderService();
            cart = new ShoppingCart(AppServices.Data.Settings.MaxQuantityPerItem);
            cart.Changed += Cart_Changed;

            AddTouchControls();
            SetUpCustomer();
            SetUpPickupDate();
            LoadCategories();
            ShowCart();
        }

        // ---------- Setup ----------

        private void AddTouchControls()
        {
            // Quantity row: [ - ] [ 1 ] [ + ]  [ Add to Order ]
            btnMinus = MakeBigButton("−", new Point(100, 262), new Size(50, 50));
            nudQuantity.Location = new Point(155, 270);
            nudQuantity.Size = new Size(60, 29);
            nudQuantity.Maximum = cart.MaxQuantityPerItem;
            nudQuantity.TextAlign = HorizontalAlignment.Center;
            btnPlus = MakeBigButton("+", new Point(220, 262), new Size(50, 50));
            btnAddItem.Location = new Point(280, 260);
            btnAddItem.Size = new Size(185, 52);

            btnMinus.Click += (s, e) => StepQuantity(-1);
            btnPlus.Click += (s, e) => StepQuantity(1);
            grpMenu.Controls.Add(btnMinus);
            grpMenu.Controls.Add(btnPlus);

            btnMinus.TabIndex = nudQuantity.TabIndex;
            btnPlus.TabIndex = nudQuantity.TabIndex + 1;
            btnAddItem.TabIndex = nudQuantity.TabIndex + 2;

            // Cart buttons: [Remove Item] [Change Quantity]
            btnChangeQuantity = MakeBigButton("&Change Quantity", new Point(225, 145), new Size(244, 45));
            btnChangeQuantity.TabIndex = btnRemoveItem.TabIndex + 1;
            btnChangeQuantity.Click += btnChangeQuantity_Click;
            grpOrder.Controls.Add(btnChangeQuantity);

            // Running subtotal in the header, always visible.
            lblSubtotal = new Label
            {
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(560, 15),
                Size = new Size(445, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            pnlHeader.Controls.Add(lblSubtotal);

            btnAddItem.Click += btnAddItem_Click;
            btnRemoveItem.Click += btnRemoveItem_Click;
            cboCategory.SelectedIndexChanged += (s, e) => LoadMenuItems();
            lstMenu.SelectedIndexChanged += (s, e) => ShowSelectedItemDetails();
            lstOrderItems.SelectedIndexChanged += lstOrderItems_SelectedIndexChanged;
            dtpRequestedDate.ValueChanged += dtpRequestedDate_ValueChanged;
        }

        private static Button MakeBigButton(string text, Point location, Size size)
        {
            return new Button
            {
                Text = text,
                Location = location,
                Size = size,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                UseVisualStyleBackColor = true
            };
        }

        private void SetUpCustomer()
        {
            if (cboContact.Items.Count > 0)
            {
                cboContact.SelectedIndex = 0;
            }

            if (account == null)
            {
                return;
            }

            lblTitle.Text = $"Order for {account.FullName} (signed in)";
            txtFirstName.Text = account.FirstName;
            txtLastName.Text = account.LastName;
            txtPhone.Text = account.PhoneDisplay;
            txtEmail.Text = account.Email;
            txtFirstName.ReadOnly = true;
            txtLastName.ReadOnly = true;
            txtPhone.ReadOnly = true;
            txtEmail.ReadOnly = true;

            // 3D: signed-in customers can see their past and upcoming orders.
            var btnMyOrders = new Button
            {
                Text = "My &Orders",
                Font = btnBack.Font,
                Location = new Point(btnBack.Left - 175, btnBack.Top),
                Size = new Size(160, btnBack.Height),
                TabIndex = btnBack.TabIndex,
                UseVisualStyleBackColor = true
            };
            btnMyOrders.Click += (s, e) =>
            {
                using (var history = new OrderHistoryForm(account))
                {
                    history.ShowDialog(this);
                }
            };
            Controls.Add(btnMyOrders);
            lblHelp.Width = btnMyOrders.Left - lblHelp.Left - 10;

            int contactIndex = (int)account.PreferredContact;
            if (contactIndex < cboContact.Items.Count)
            {
                cboContact.SelectedIndex = contactIndex;
            }
        }

        private void SetUpPickupDate()
        {
            // The calendar only stops past dates. SchedulingService checks the real rules
            // (24 or 72 hours' notice, 30 days ahead, closed days) and explains them when you review the order.
            dtpRequestedDate.MinDate = DateTime.Today;
            dtpRequestedDate.Value = DateTime.Today.AddDays(2);

            if (cboTime.SelectedIndex < 0 && cboTime.Items.Count > 0)
            {
                cboTime.SelectedIndex = 0;
            }
        }

        private void LoadCategories()
        {
            categoryChoices.Clear();
            categoryChoices.Add(null);
            categoryChoices.AddRange(menuService.GetCategories().Select(c => (ProductCategory?)c));

            cboCategory.Items.Clear();
            foreach (ProductCategory? choice in categoryChoices)
            {
                cboCategory.Items.Add(choice.HasValue ? choice.Value.ToString() : "All");
            }
            cboCategory.SelectedIndex = 0;   // triggers LoadMenuItems
        }

        // ---------- Menu ----------

        private void LoadMenuItems()
        {
            ProductCategory? category = cboCategory.SelectedIndex >= 0 ? categoryChoices[cboCategory.SelectedIndex] : null;
            DateTime pickupDate = dtpRequestedDate.Value.Date;

            lstMenu.Items.Clear();
            foreach (BakeryProduct product in menuService.GetOrderableItems(category, pickupDate))
            {
                lstMenu.Items.Add(product);
            }

            ShowSelectedItemDetails();
        }

        private void ShowSelectedItemDetails()
        {
            if (lstMenu.SelectedItem is BakeryProduct product)
            {
                string allergens = string.IsNullOrWhiteSpace(product.Allergens) ? "" : $"  Contains: {product.Allergens}.";
                lblSeasonal.Text = $"{product.ServingSize}. {product.Description}{allergens}";
                return;
            }

            // Nothing selected: explain any seasonal item hidden for this pickup date.
            List<BakeryProduct> hidden = menuService.GetHiddenSeasonalItems(dtpRequestedDate.Value.Date);
            lblSeasonal.Text = hidden.Count > 0
                ? "Not available for this date: " + string.Join(" ", hidden.Select(menuService.GetSeasonMessage))
                : "Choose an item to see its description and allergens.";
        }

        private void StepQuantity(int step)
        {
            decimal next = nudQuantity.Value + step;
            if (next >= nudQuantity.Minimum && next <= nudQuantity.Maximum)
            {
                nudQuantity.Value = next;
            }
        }

        // ---------- Cart ----------

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                BakeryProduct product = lstMenu.SelectedItem as BakeryProduct;

                // O4: a custom decorated cake needs its message before it goes in the cart.
                string cakeMessage = null;
                if (product != null && product.IsCustomCake)
                {
                    using (var dialog = new CakeMessageDialog(orderService.Scheduling,
                        AppServices.Data.Settings.CustomCakeMessageMaxLength))
                    {
                        if (dialog.ShowDialog(this) != DialogResult.OK)
                        {
                            return;
                        }
                        cakeMessage = dialog.CakeMessage;
                    }
                }

                cart.Add(product, (int)nudQuantity.Value);

                if (cakeMessage != null)
                {
                    cart.FindLine(product.ProductId).CakeMessage = cakeMessage;
                    ShowCart();
                }

                nudQuantity.Value = 1;
            }
            catch (ArgumentException ex)
            {
                ShowFriendly(ex.Message);
            }
        }

        private void btnChangeQuantity_Click(object sender, EventArgs e)
        {
            try
            {
                OrderItem line = lstOrderItems.SelectedItem as OrderItem
                    ?? throw new ArgumentException("Please choose a line in your cart first.");
                cart.ChangeQuantity(line.ProductId, (int)nudQuantity.Value);
            }
            catch (ArgumentException ex)
            {
                ShowFriendly(ex.Message);
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            try
            {
                OrderItem line = lstOrderItems.SelectedItem as OrderItem
                    ?? throw new ArgumentException("Please choose a line in your cart first.");
                cart.Remove(line.ProductId);
            }
            catch (ArgumentException ex)
            {
                ShowFriendly(ex.Message);
            }
        }

        // Picking a cart line copies its quantity into the quantity box so it can be changed.
        private void lstOrderItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstOrderItems.SelectedItem is OrderItem line)
            {
                nudQuantity.Value = Math.Min(line.Quantity, nudQuantity.Maximum);
            }
        }

        private void dtpRequestedDate_ValueChanged(object sender, EventArgs e)
        {
            LoadMenuItems();

            // If the new date makes a cart item unavailable (for example, pecan pie in January), take it out and say why.
            List<OrderItem> notOrderable = menuService.FindLinesNotOrderable(cart, dtpRequestedDate.Value.Date);
            if (notOrderable.Count > 0)
            {
                foreach (OrderItem line in notOrderable)
                {
                    cart.Remove(line.ProductId);
                }
                ShowFriendly("These items are not available for the pickup date you chose, so they were removed from your cart: " +
                    string.Join(", ", notOrderable.Select(l => l.ProductName)) + ".");
            }
        }

        private void Cart_Changed(object sender, EventArgs e)
        {
            ShowCart();
        }

        private void ShowCart()
        {
            int selectedProductId = (lstOrderItems.SelectedItem as OrderItem)?.ProductId ?? -1;

            lstOrderItems.Items.Clear();
            foreach (OrderItem line in cart.Lines)
            {
                lstOrderItems.Items.Add(line);
                if (line.ProductId == selectedProductId)
                {
                    lstOrderItems.SelectedItem = line;
                }
            }

            string items = cart.ItemCount == 1 ? "1 item" : $"{cart.ItemCount} items";
            lblSubtotal.Text = $"Subtotal: {Math.Round(cart.Subtotal, 2, MidpointRounding.AwayFromZero):C}  ({items})";
        }

        // ---------- Navigation ----------

        private void btnReviewOrder_Click(object sender, EventArgs e)
        {
            if (cart.IsEmpty)
            {
                ShowFriendly("Your cart is empty. Add at least one item before placing your order.");
                return;
            }

            Order draft;
            try
            {
                draft = BuildDraftOrder();
            }
            catch (ArgumentException ex)
            {
                ShowFriendly(ex.Message);
                return;
            }

            // Every business rule is checked by OrderService (which uses SchedulingService).
            List<string> problems = orderService.CheckOrder(draft, DateTime.Now);
            if (problems.Count > 0)
            {
                ShowFriendly("Please fix this before you review your order:" + Environment.NewLine + Environment.NewLine +
                    "- " + string.Join(Environment.NewLine + "- ", problems));
                return;
            }

            using (var summaryForm = new OrderSummaryForm(draft, orderService))
            {
                if (summaryForm.ShowDialog(this) == DialogResult.OK)
                {
                    this.Close();
                }
            }
        }

        // Collects what the customer typed into an Order that has not been placed yet.
        // The Customer class checks the name, phone, and email and throws a friendly ArgumentException.
        private Order BuildDraftOrder()
        {
            Customer contact = account != null
                ? new Customer(account.FirstName, account.LastName, account.Phone, account.Email)
                : new GuestCustomer(txtFirstName.Text, txtLastName.Text, txtPhone.Text, txtEmail.Text);

            contact.PreferredContact = cboContact.SelectedIndex >= 0
                ? (ContactMethod)cboContact.SelectedIndex
                : ContactMethod.Phone;

            if (string.IsNullOrWhiteSpace(txtAllergies.Text))
            {
                throw new ArgumentException("Please list any allergies, or type None.");
            }
            contact.Allergies = txtAllergies.Text.Trim();

            if (cboTime.SelectedItem == null)
            {
                throw new ArgumentException("Please choose a pickup time.");
            }
            TimeSpan time = DateTime.ParseExact(cboTime.SelectedItem.ToString(), "h:mm tt", US).TimeOfDay;

            var order = new Order(0, contact)
            {
                AccountId = account?.AccountId,
                RequestedDate = dtpRequestedDate.Value.Date + time,
                Fulfillment = rdoDelivery.Checked ? FulfillmentType.Delivery : FulfillmentType.Pickup,
                AllergyNotes = txtAllergies.Text.Trim(),
                SpecialInstructions = txtInstructions.Text.Trim(),
                GiftNote = txtGiftNote.Text.Trim(),
                Source = cboHeardAbout.SelectedIndex >= 0 ? (OrderSource)cboHeardAbout.SelectedIndex : OrderSource.Other
            };

            // Copies, so changing the cart later does not change this order.
            order.Items.AddRange(cart.Lines.Select(OrderService.CopyLine));
            return order;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private static void ShowFriendly(string message)
        {
            MessageBox.Show(message, "Olive Branch Bakes", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
