using System.ComponentModel;
using OliveBranchBakes.Branches.RainbowCity.Models;
using OliveBranchBakes.Branches.RainbowCity.Services;

namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    // Shows a signed-in customer's past and upcoming orders (read-only).
    // The orders come from AccountService; customers can see the status but not change it.
    [DesignerCategory("Code")]
    public class OrderHistoryForm : Form
    {
        private readonly AccountCustomer account;
        private readonly AccountService accountService;

        private Label lblSummary;
        private DataGridView grid;

        public OrderHistoryForm(AccountCustomer account)
        {
            this.account = account ?? throw new ArgumentNullException(nameof(account));
            accountService = new AccountService();
            BuildLayout();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ShowOrders();
        }

        private void BuildLayout()
        {
            Text = "Olive Branch Bakes - My Orders";
            Font = new Font("Segoe UI", 12F);
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1100, 560);
            MinimumSize = new Size(800, 400);

            var lblTitle = new Label
            {
                Text = $"My Orders - {account.FullName}",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                Location = new Point(20, 12),
                AutoSize = true
            };

            lblSummary = new Label
            {
                Location = new Point(22, 58),
                Size = new Size(1056, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            grid = new DataGridView
            {
                Location = new Point(20, 95),
                Size = new Size(1060, 380),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = SystemColors.Window
            };
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            var btnClose = new Button
            {
                Text = "&Close",
                Location = new Point(920, 490),
                Size = new Size(160, 55),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                UseVisualStyleBackColor = true
            };
            btnClose.Click += (s, e) => Close();
            CancelButton = btnClose;

            Controls.AddRange(new Control[] { lblTitle, lblSummary, grid, btnClose });
        }

        private void ShowOrders()
        {
            List<Order> orders = accountService.GetOrderHistory(account.AccountId);

            grid.DataSource = orders
                .Select(o => new
                {
                    Confirmation = o.ConfirmationNumber,
                    Pickup = o.RequestedDate.ToString("ddd M/d/yyyy h:mm tt"),
                    o.Status,
                    Items = string.Join(", ", o.Items.Select(i => $"{i.Quantity} x {i.ProductName}")),
                    Total = o.SavedTotal.ToString("C"),
                    BalanceAtPickup = o.SavedBalanceDue.ToString("C")
                })
                .ToList();

            lblSummary.Text = orders.Count == 0
                ? "You have no orders yet."
                : $"{orders.Count} order(s), newest pickup first. The bakery updates the status as your order is baked.";
        }
    }
}
