using OliveBranchBakes.Branches.RainbowCity.Models;

namespace OliveBranchBakes.Branches.RainbowCity.Services
{
    // Starting sample data, used the first time the app runs or when a data file is missing.
    // 16 regular menu items in 8 categories + the seasonal item (Pecan pie) = 17 items,
    // 3 customer accounts, and 8 sample orders across 4 pickup dates.
    // The seven common baseline items from the Phase 3 testing page are kept exactly.
    public static class SeedData
    {
        // Demo passwords for the three sample accounts (testing only - listed in Docs/SeedData.md).
        public const string MariaPassword = "Bakes2026a";
        public const string JamesPassword = "Pies4days9";
        public const string GracePassword = "Scones2026";

        public static List<BakeryProduct> CreateMenuItems()
        {
            var items = new List<BakeryProduct>
            {
                // Breads
                Item(1, "Sourdough loaf", ProductCategory.Breads, 7.50m, "1 loaf",
                    "Naturally leavened, crackly crust.", "Wheat"),
                Item(2, "Honey wheat sandwich loaf", ProductCategory.Breads, 6.75m, "1 loaf",
                    "Soft whole-wheat loaf sweetened with local honey.", "Wheat, milk"),
                Item(3, "Cinnamon raisin bread", ProductCategory.Breads, 8.00m, "1 loaf",
                    "Swirled with cinnamon sugar and plump raisins.", "Wheat, milk, eggs"),

                // Cookies
                Item(4, "Chocolate chip cookie", ProductCategory.Cookies, 2.25m, "1 cookie",
                    "Brown-butter dough with semisweet chips.", "Wheat, milk, eggs, soy"),
                Item(5, "Oatmeal raisin cookie", ProductCategory.Cookies, 2.25m, "1 cookie",
                    "Chewy oats, raisins, and a little cinnamon.", "Wheat, milk, eggs"),
                Item(6, "Snickerdoodle", ProductCategory.Cookies, 2.00m, "1 cookie",
                    "Rolled in cinnamon sugar.", "Wheat, milk, eggs"),

                // Muffins
                Item(7, "Blueberry muffin", ProductCategory.Muffins, 3.00m, "1 muffin",
                    "Bursting with blueberries, crumb topping.", "Wheat, milk, eggs"),
                Item(8, "Banana nut muffin", ProductCategory.Muffins, 3.25m, "1 muffin",
                    "Ripe bananas and toasted walnuts.", "Wheat, milk, eggs, tree nuts"),

                // Brownies (kept from Phase 2)
                Item(9, "Fudge brownie", ProductCategory.Brownies, 3.00m, "1 brownie",
                    "Dense, fudgy, cut from the corner or the middle.", "Wheat, milk, eggs"),

                // Pastries
                Item(10, "Cinnamon roll", ProductCategory.Pastries, 3.75m, "1 roll",
                    "Soft roll with cream cheese icing.", "Wheat, milk, eggs"),
                Item(11, "Butter croissant", ProductCategory.Pastries, 3.50m, "1 croissant",
                    "Flaky, laminated with real butter.", "Wheat, milk, eggs"),

                // Pies
                Item(12, "Apple pie 9 inch", ProductCategory.Pies, 22.00m, "Serves 8",
                    "Spiced apples in an all-butter lattice crust.", "Wheat, milk"),
                Item(13, "Pumpkin pie 9 inch", ProductCategory.Pies, 18.00m, "Serves 8",
                    "Classic spiced custard pie.", "Wheat, milk, eggs"),

                // Cakes
                Item(15, "Custom decorated cake", ProductCategory.Cakes, 45.00m, "8 inch, serves 12",
                    "Your message piped on top (40 characters max). Needs 72 hours' notice; 25% deposit due when you order.",
                    "Wheat, milk, eggs, soy"),
                Item(16, "Lemon pound cake", ProductCategory.Cakes, 28.00m, "1 loaf cake",
                    "Bright lemon glaze. A Phase 2 favorite.", "Wheat, milk, eggs"),

                // Extras
                Item(17, "Honey butter jar", ProductCategory.Extras, 5.00m, "8 oz jar",
                    "Whipped butter with local honey.", "Milk")
            };

            // Variant Card seasonal item: Pecan pie 9 inch, $24.00, Nov 1 to Dec 31.
            BakeryProduct pecanPie = Item(14, "Pecan pie 9 inch", ProductCategory.Pies, 24.00m, "Serves 8",
                "Seasonal holiday pie with toasted Alabama pecans.", "Wheat, milk, eggs, tree nuts (pecans)");
            pecanPie.SetSeason(11, 1, 12, 31);
            items.Add(pecanPie);

            items.Single(p => p.ProductId == 15).IsCustomCake = true;

            return items.OrderBy(p => p.ProductId).ToList();
        }

        public static List<AccountCustomer> CreateCustomers()
        {
            return new List<AccountCustomer>
            {
                Account(1, "Maria", "Lopez", "(334) 555-0142", "maria.lopez@example.com", MariaPassword,
                    new DateTime(2026, 10, 12, 18, 5, 0)),
                Account(2, "James", "Carter", "(334) 555-0178", "jcarter@example.com", JamesPassword,
                    new DateTime(2026, 10, 20, 9, 40, 0)),
                Account(3, "Grace", "Kim", "(205) 555-0115", "grace.kim@example.com", GracePassword,
                    new DateTime(2026, 10, 30, 21, 15, 0))
            };
        }

        public static List<Order> CreateOrders()
        {
            List<BakeryProduct> menu = CreateMenuItems();
            List<AccountCustomer> accounts = CreateCustomers();

            BakeryProduct P(int id) => menu.Single(p => p.ProductId == id);
            Customer Contact(AccountCustomer a) => new Customer(a.FirstName, a.LastName, a.Phone, a.Email);

            var orders = new List<Order>();

            // Pickup date 1: Fri Nov 20, 2026
            orders.Add(MakeOrder(1001, "OBB-261028-001", Contact(accounts[0]), 1,
                new DateTime(2026, 10, 28, 10, 15, 0), new DateTime(2026, 11, 20, 10, 0, 0),
                OrderStatus.Received,
                new OrderItem(P(1), 1),
                new OrderItem(P(4), 13)));

            orders.Add(MakeOrder(1002, "OBB-261028-002", new Customer("Tom", "Reed", "(334) 555-0190", ""), null,
                new DateTime(2026, 10, 28, 14, 30, 0), new DateTime(2026, 11, 20, 15, 0, 0),
                OrderStatus.Cancelled,
                new OrderItem(P(12), 1),
                new OrderItem(P(10), 6)));

            // Pickup date 2: Tue Nov 24, 2026
            orders.Add(MakeOrder(1003, "OBB-261030-001", Contact(accounts[1]), 2,
                new DateTime(2026, 10, 30, 9, 0, 0), new DateTime(2026, 11, 24, 11, 0, 0),
                OrderStatus.Received,
                new OrderItem(P(15), 1) { CakeMessage = "Happy 10th Birthday, Ava!" },
                new OrderItem(P(7), 12)));

            orders.Add(MakeOrder(1004, "OBB-261102-001", Contact(accounts[2]), 3,
                new DateTime(2026, 11, 2, 8, 45, 0), new DateTime(2026, 11, 24, 16, 0, 0),
                OrderStatus.Received,
                new OrderItem(P(14), 2),
                new OrderItem(P(17), 1),
                new OrderItem(P(1), 1)));

            orders.Add(MakeOrder(1005, "OBB-261102-002", new Customer("Lena", "Brooks", "(334) 555-0133", "lena.b@example.com"), null,
                new DateTime(2026, 11, 2, 12, 0, 0), new DateTime(2026, 11, 24, 9, 30, 0),
                OrderStatus.Received,
                new OrderItem(P(4), 26)));

            // Pickup date 3: Sat Nov 28, 2026 (Thanksgiving, Nov 26, is closed)
            orders.Add(MakeOrder(1006, "OBB-261102-003", Contact(accounts[0]), 1,
                new DateTime(2026, 11, 2, 13, 20, 0), new DateTime(2026, 11, 28, 10, 30, 0),
                OrderStatus.Received,
                new OrderItem(P(13), 2),
                new OrderItem(P(14), 1)));

            orders.Add(MakeOrder(1008, "OBB-261102-005", Contact(accounts[1]), 2,
                new DateTime(2026, 11, 2, 16, 40, 0), new DateTime(2026, 11, 28, 8, 0, 0),
                OrderStatus.Received,
                new OrderItem(P(7), 13),
                new OrderItem(P(2), 1)));

            // Pickup date 4: Tue Dec 1, 2026
            orders.Add(MakeOrder(1007, "OBB-261102-004", new Customer("Sam", "Patel", "(256) 555-0161", ""), null,
                new DateTime(2026, 11, 2, 15, 5, 0), new DateTime(2026, 12, 1, 12, 0, 0),
                OrderStatus.Received,
                new OrderItem(P(15), 1) { CakeMessage = "Congratulations, Dr. Patel!" },
                new OrderItem(P(16), 1)));

            return orders.OrderBy(o => o.OrderId).ToList();
        }

        private static BakeryProduct Item(int id, string name, ProductCategory category, decimal price,
            string servingSize, string description, string allergens)
        {
            return new BakeryProduct(id, name, category, price, servingSize)
            {
                Description = description,
                Allergens = allergens
            };
        }

        private static AccountCustomer Account(int id, string first, string last, string phone, string email,
            string password, DateTime createdOn)
        {
            var (hash, salt) = PasswordHasher.HashPassword(password);
            return new AccountCustomer(id, first, last, phone, email)
            {
                PasswordHash = hash,
                PasswordSalt = salt,
                CreatedOn = createdOn
            };
        }

        private static Order MakeOrder(int id, string confirmation, Customer customer, int? accountId,
            DateTime placed, DateTime pickup, OrderStatus status, params OrderItem[] lines)
        {
            var order = new Order(id, customer)
            {
                ConfirmationNumber = confirmation,
                AccountId = accountId,
                OrderDate = placed,
                RequestedDate = pickup,
                Status = status,
                Source = OrderSource.Other
            };
            order.Items.AddRange(lines);

            // 3C: sample orders get their totals saved the same way real orders do.
            new PricingService(new BakerySettings()).SaveTotalsOn(order);
            return order;
        }
    }
}
