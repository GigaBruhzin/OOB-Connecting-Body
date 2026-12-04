using System.ComponentModel;
using System.Diagnostics;
using OliveBranchBakes.Branches.RainbowCity.Models;
using OliveBranchBakes.Branches.RainbowCity.Services;

namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    // Checkpoint 3A evidence screen: shows the data the DataStore loaded from disk,
    // lets you edit a product's allergens/description, save, close the app,
    // reopen it, and see the change came back.
    // This form only displays data and calls DataStore; it holds no business rules.
    [DesignerCategory("Code")]
    public class DataCheckForm : Form
    {
        private readonly DataStore store;

        private Label lblTitle;
        private Label lblStatus;
        private TabControl tabs;
        private DataGridView gridMenu;
        private DataGridView gridAccounts;
        private DataGridView gridOrders;
        private Button btnSave;
        private Button btnReload;
        private Button btnOpenFolder;
        private Button btnTestTable;
        private Button btnClose;

        public DataCheckForm()
            : this(AppServices.Data)
        {
        }

        public DataCheckForm(DataStore store)
        {
            this.store = store;
            BuildLayout();
        }

        // Bind after the form is created so the grids generate their columns reliably.
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ShowData();
        }

        private void BuildLayout()
        {
            Text = "Olive Branch Bakes - Saved Data Check";
            Font = new Font("Segoe UI", 12F);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1100, 700);
            MinimumSize = new Size(900, 560);

            lblTitle = new Label
            {
                Text = "Saved Data Check",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                Location = new Point(20, 12),
                AutoSize = true
            };

            lblStatus = new Label
            {
                Location = new Point(22, 58),
                Size = new Size(1056, 78),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            gridMenu = MakeGrid();
            gridAccounts = MakeGrid();
            gridOrders = MakeGrid();

            // Only text fields that cannot break a business rule are editable here.
            gridMenu.ReadOnly = false;
            gridMenu.DataError += Grid_DataError;

            tabs = new TabControl
            {
                Location = new Point(20, 140),
                Size = new Size(1060, 470),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                TabIndex = 0
            };
            tabs.TabPages.Add(MakePage("Menu", gridMenu));
            tabs.TabPages.Add(MakePage("Customer Accounts", gridAccounts));
            tabs.TabPages.Add(MakePage("Orders", gridOrders));

            btnSave = MakeButton("&Save Changes", 1, 20);
            btnReload = MakeButton("&Reload from Disk", 2, 220);
            btnOpenFolder = MakeButton("&Open Data Folder", 3, 420);
            btnTestTable = MakeButton("Run &Test Table", 5, 620);
            btnClose = MakeButton("&Close", 4, 920);
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            btnSave.Click += btnSave_Click;
            btnReload.Click += btnReload_Click;
            btnOpenFolder.Click += btnOpenFolder_Click;
            btnTestTable.Click += (s, e) =>
            {
                using (var testForm = new TestTableForm())
                {
                    testForm.ShowDialog(this);
                }
            };
            btnClose.Click += (s, e) => Close();

            CancelButton = btnClose;

            Controls.AddRange(new Control[] { lblTitle, lblStatus, tabs, btnSave, btnReload, btnOpenFolder, btnTestTable, btnClose });
        }

        private void ShowData()
        {
            // Menu: bind straight to the product objects so edits change the real data.
            gridMenu.DataSource = new BindingList<BakeryProduct>(store.Menu.ToList());
            SetMenuColumns();

            gridAccounts.DataSource = store.Customers
                .Select(c => new
                {
                    c.AccountId,
                    Name = c.FullName,
                    c.Email,
                    Phone = c.PhoneDisplay,
                    StoredPasswordHash = Shorten(c.PasswordHash),
                    Salt = Shorten(c.PasswordSalt),
                    OrdersOnFile = store.Orders.Count(o => o.AccountId == c.AccountId)
                })
                .ToList();

            gridOrders.DataSource = store.Orders
                .Select(o => new
                {
                    Confirmation = o.ConfirmationNumber,
                    Customer = o.Customer == null ? "" : o.Customer.FullName,
                    Type = o.IsGuestOrder ? "Guest" : "Account",
                    Placed = o.OrderDate.ToString("ddd M/d h:mm tt"),
                    Pickup = o.RequestedDate.ToString("ddd M/d h:mm tt"),
                    o.Status,
                    Items = string.Join("; ", o.Items.Select(i => $"{i.Quantity} x {i.ProductName}")),
                    Subtotal = o.Subtotal.ToString("C"),
                    Total = o.SavedTotal.ToString("C"),
                    Deposit = o.SavedDepositDue.ToString("C"),
                    Balance = o.SavedBalanceDue.ToString("C")
                })
                .ToList();

            string notes = store.LoadMessages.Count == 0
                ? "All four data files loaded normally."
                : string.Join(" ", store.LoadMessages);

            lblStatus.Text =
                $"Loaded {store.Menu.Count} menu items, {store.Customers.Count} accounts, and {store.Orders.Count} orders " +
                $"at {store.LastLoaded:h:mm:ss tt}. " +
                (store.LastSaved.HasValue ? $"Last saved {store.LastSaved:h:mm:ss tt}. " : "") +
                notes + Environment.NewLine +
                $"Data folder: {store.DataFolder}";
        }

        private void SetMenuColumns()
        {
            string[] editable = { nameof(BakeryProduct.Allergens), nameof(BakeryProduct.Description) };
            string[] hidden = { nameof(BakeryProduct.ImagePath), nameof(BakeryProduct.SeasonStartMonth),
                nameof(BakeryProduct.SeasonStartDay), nameof(BakeryProduct.SeasonEndMonth),
                nameof(BakeryProduct.SeasonEndDay), nameof(BakeryProduct.IsSeasonal) };

            foreach (DataGridViewColumn column in gridMenu.Columns)
            {
                column.ReadOnly = !editable.Contains(column.DataPropertyName);
                column.Visible = !hidden.Contains(column.DataPropertyName);
                if (!column.ReadOnly)
                {
                    column.HeaderText = column.DataPropertyName + " (edit)";
                }
            }

            DataGridViewColumn price = gridMenu.Columns[nameof(BakeryProduct.Price)];
            if (price != null)
            {
                price.DefaultCellStyle.Format = "C";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            gridMenu.EndEdit();
            try
            {
                store.Save();
                ShowData();
                MessageBox.Show("Your changes were saved. Close the app and open it again to see them reload.",
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("The data could not be saved. Please check that the data folder is not open in another program.\n\n" +
                    ex.Message, "Save Problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            try
            {
                store.Load();
                ShowData();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("The saved data could not be read.\n\n" + ex.Message,
                    "Reload Problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(store.DataFolder);
            Process.Start(new ProcessStartInfo { FileName = store.DataFolder, UseShellExecute = true });
        }

        private void Grid_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            string message = e.Exception?.InnerException?.Message ?? e.Exception?.Message ?? "That value is not allowed.";
            MessageBox.Show(message, "Please check that value", MessageBoxButtons.OK, MessageBoxIcon.Information);
            e.ThrowException = false;
        }

        private static DataGridView MakeGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.CellSelect,
                RowTemplate = { Height = 36 },   // taller rows for touch use
                BackgroundColor = SystemColors.Window
            };
        }

        private static TabPage MakePage(string title, Control content)
        {
            var page = new TabPage(title) { Padding = new Padding(6) };
            page.Controls.Add(content);
            return page;
        }

        private Button MakeButton(string text, int tabIndex, int x)
        {
            return new Button
            {
                Text = text,
                TabIndex = tabIndex,
                Location = new Point(x, 625),
                Size = new Size(180, 55),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                UseVisualStyleBackColor = true
            };
        }

        private static string Shorten(string value)
        {
            return string.IsNullOrEmpty(value) || value.Length <= 12 ? value : value.Substring(0, 12) + "...";
        }
    }
}
