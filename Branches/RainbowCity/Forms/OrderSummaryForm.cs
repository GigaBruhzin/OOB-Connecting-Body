using OliveBranchBakes.Branches.RainbowCity.Models;
using OliveBranchBakes.Branches.RainbowCity.Services;

namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    // Shows the order and its price before it is placed. The math comes from
    // PricingService (through OrderService); Place Order saves it and shows the confirmation.
    public partial class OrderSummaryForm : Form
    {
        private readonly Order order;
        private readonly OrderService orderService;

        // Used by the Visual Studio designer.
        public OrderSummaryForm()
        {
            InitializeComponent();
        }

        public OrderSummaryForm(Order order, OrderService orderService)
            : this()
        {
            this.order = order ?? throw new ArgumentNullException(nameof(order));
            this.orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            ShowSummary();
        }

        private void ShowSummary()
        {
            PriceQuote quote = orderService.Quote(order);
            Customer customer = order.Customer;

            lblCustomerName.Text = customer.FullName;
            lblContactInfo.Text = $"{customer.PhoneDisplay}  •  Contact by {ContactText(customer.PreferredContact)}";
            lblCustomerType.Text = order.IsGuestOrder ? "Ordering as: Guest" : "Ordering as: Signed in";

            lstSummary.Items.Clear();
            foreach (OrderItem line in order.Items)
            {
                lstSummary.Items.Add($"{line.Quantity} x {line.ProductName} @ {line.UnitPrice:C} = {PriceQuote.RoundMoney(line.LineTotal):C}");
                if (line.CakeMessage.Length > 0)
                {
                    lstSummary.Items.Add($"      Cake message: \"{line.CakeMessage}\"");
                }
            }

            lstSummary.Items.Add("");
            lstSummary.Items.Add($"Subtotal: {quote.RoundedSubtotal:C}");
            if (quote.Discount > 0m)
            {
                lstSummary.Items.Add($"Baker's dozen discount: -{quote.RoundedDiscount:C}");
            }
            lstSummary.Items.Add($"Tax ({quote.TaxRate * 100:0.##}%): {quote.RoundedTax:C}");
            lstSummary.Items.Add($"Total: {quote.Total:C}");
            if (quote.NeedsDeposit)
            {
                lstSummary.Items.Add($"Deposit due now ({quote.DepositRate * 100:0.##}%): {quote.DepositDue:C}");
                lstSummary.Items.Add($"Balance due at pickup: {quote.BalanceDue:C}");
            }

            lblTotal.Text = quote.NeedsDeposit
                ? $"Total {quote.Total:C}  •  Due now {quote.DepositDue:C}"
                : $"Total: {quote.Total:C}  (paid at pickup)";

            lblPickup.Text = $"{order.Fulfillment}  •  {order.RequestedDate:dddd M/d} at {order.RequestedDate:h:mm tt}";
            lblAllergies.Text = $"Allergies: {order.AllergyNotes}";

            var notes = new List<string>();
            if (order.SpecialInstructions.Length > 0)
            {
                notes.Add("Notes: " + order.SpecialInstructions);
            }
            if (order.GiftNote.Length > 0)
            {
                notes.Add("Gift / event note: " + order.GiftNote);
            }
            lblNotes.Text = notes.Count > 0 ? string.Join(Environment.NewLine, notes) : "Notes: None";

            lblStatus.Text = "Status: not placed yet";
            lblConfirmNote.Text = quote.NeedsDeposit
                ? $"Your order has a custom cake, so {quote.DepositDue:C} is due now and {quote.BalanceDue:C} is paid at pickup."
                : "Press Place Order to save your order and get your confirmation number.";

            btnSubmit.Text = "&Place Order";
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (order == null)
            {
                return;
            }

            try
            {
                // OrderService checks every rule again (time has passed since the review),
                // then saves the order with status Received and an OBB-YYMMDD-### number.
                Order placed = orderService.PlaceOrder(order, DateTime.Now);
                lblStatus.Text = $"Status: {placed.Status}";

                string payment = placed.SavedDepositDue > 0m
                    ? $"Deposit due now: {placed.SavedDepositDue:C}{Environment.NewLine}Balance due at pickup: {placed.SavedBalanceDue:C}"
                    : "You will pay at pickup.";

                MessageBox.Show(
                    $"Thank you, {placed.Customer.FirstName}! Your order is confirmed." + Environment.NewLine + Environment.NewLine +
                    $"Confirmation number: {placed.ConfirmationNumber}" + Environment.NewLine +
                    $"Pickup: {placed.RequestedDate:dddd M/d} at {placed.RequestedDate:h:mm tt}" + Environment.NewLine +
                    $"Total: {placed.SavedTotal:C}" + Environment.NewLine +
                    payment + Environment.NewLine +
                    $"Status: {placed.Status}",
                    "Order Confirmed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("We could not place your order:" + Environment.NewLine + Environment.NewLine + ex.Message,
                    "Please Check Your Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Your order could not be saved, so it was not placed. Please try again." +
                    Environment.NewLine + Environment.NewLine + ex.Message,
                    "Save Problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditOrder_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private static string ContactText(ContactMethod method)
        {
            switch (method)
            {
                case ContactMethod.Text: return "text message";
                case ContactMethod.Email: return "email";
                case ContactMethod.Facebook: return "Facebook message";
                default: return "phone call";
            }
        }
    }
}
