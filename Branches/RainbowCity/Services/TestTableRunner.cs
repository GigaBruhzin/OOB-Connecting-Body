using System.Globalization;
using OliveBranchBakes.Branches.RainbowCity.Models;

namespace OliveBranchBakes.Branches.RainbowCity.Services
{
    // One row of Docs/TestTable.md after it was run through the real services.
    public class TestResult
    {
        public string Id { get; set; } = "";
        public string Purpose { get; set; } = "";
        public string Expected { get; set; } = "";
        public string Actual { get; set; } = "";
        public bool Passed { get; set; }
        public string PassFail => Passed ? "Pass" : "FAIL";
    }

    // Runs the rows of my hand-calculated test table through OrderService, PricingService,
    // and SchedulingService, with the exact "placed" and "pickup" times from the table.
    // It only checks and prices - it never saves an order.
    public class TestTableRunner
    {
        private static readonly CultureInfo US = CultureInfo.GetCultureInfo("en-US");

        private readonly DataStore store;
        private readonly OrderService orders;

        public TestTableRunner()
            : this(AppServices.Data)
        {
        }

        public TestTableRunner(DataStore store)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            orders = new OrderService(store);
        }

        private const string Cake40 = "Happy Birthday Grandma Ruth! Love, Diego";
        private const string Cake41 = "Happy Birthday Grandma Ruth! Love, Diego!";

        public List<TestResult> RunAll()
        {
            DateTime nov9 = new DateTime(2026, 11, 9, 10, 0, 0);
            DateTime nov12 = new DateTime(2026, 11, 12, 10, 0, 0);
            DateTime nov16 = new DateTime(2026, 11, 16, 10, 0, 0);

            var results = new List<TestResult>
            {
                Allowed("T1", "Baseline cart; no item reaches 13", Guest(), nov9, nov12,
                    54.79m, 0m, 54.79m, Line(1, 2), Line(4, 6), Line(12, 1)),
                Allowed("T2", "12 cookies - just below P1", Guest(), nov9, nov12,
                    29.30m, 0m, 29.30m, Line(4, 12)),
                Allowed("T3", "13 cookies - exactly at P1", Guest(), nov9, nov12,
                    29.30m, 0m, 29.30m, Line(4, 13)),
                Allowed("T4", "26 muffins + 14 cookies - P1 more than once", Guest(), nov9, nov12,
                    109.86m, 0m, 109.86m, Line(7, 26), Line(4, 14)),
                Allowed("T5a", "13 muffins as a guest", Guest(), nov9, nov12,
                    39.06m, 0m, 39.06m, Line(7, 13)),
                Allowed("T5b", "13 muffins signed in (Maria Lopez)", Account(1, "Maria", "Lopez", "(334) 555-0142"), nov9, nov12,
                    39.06m, 0m, 39.06m, Line(7, 13)),
                Allowed("T6", "O4 at its limits: exactly 72 hours, 40-character message", Guest(), nov16,
                    new DateTime(2026, 11, 19, 10, 0, 0),
                    48.83m, 12.21m, 36.62m, Cake(Cake40)),
                Blocked("T7", "O4 one step past the limit: 71.5 hours", Guest(), nov16,
                    new DateTime(2026, 11, 19, 9, 30, 0),
                    "Custom decorated cakes need 72 hours' notice. The earliest pickup for this cart is Thu 11/19 at 10:00 AM.",
                    Cake(Cake40)),
                Blocked("T8", "Pecan pie one day before its season", Guest(), new DateTime(2026, 10, 27, 10, 0, 0),
                    new DateTime(2026, 10, 31, 10, 0, 0),
                    "Pecan pie 9 inch is available for pickups from Nov 1 to Dec 31.", Line(14, 1)),
                Blocked("T9a", "Empty cart", Guest(), nov9, nov12,
                    "Your cart is empty. Add at least one item before placing your order."),
                CartQuantity("T9b", "Quantity 0", "0"),
                CartQuantity("T9c", "Quantity \"a\"", "a"),
                Blocked("T10", "Pickup on December 25", Guest(), new DateTime(2026, 12, 20, 10, 0, 0),
                    new DateTime(2026, 12, 25, 10, 0, 0),
                    "We're closed on December 25. Please choose another pickup day.", Line(12, 1)),
                Blocked("T11", "Cake message 41 characters", Guest(), nov16,
                    new DateTime(2026, 11, 20, 10, 0, 0),
                    "Cake messages can be at most 40 characters. Yours has 41.", Cake(Cake41)),
                Blocked("T12", "Pickup on Thanksgiving (Thu 11/26/2026)", Guest(), new DateTime(2026, 11, 20, 10, 0, 0),
                    new DateTime(2026, 11, 26, 10, 0, 0),
                    "We're closed on Thanksgiving Day. Please choose another pickup day.", Line(12, 1)),
                Allowed("T13", "P1 and O4 together, signed in (James Carter)", Account(2, "James", "Carter", "(334) 555-0178"), nov16,
                    new DateTime(2026, 11, 20, 10, 0, 0),
                    78.12m, 19.53m, 58.59m, Line(4, 13), Cake("Happy Retirement, Ms. Hall!"))
            };

            return results;
        }

        private TestResult Allowed(string id, string purpose, (Customer, int?) who, DateTime placed, DateTime pickup,
            decimal total, decimal deposit, decimal balance, params OrderItem[] lines)
        {
            Order order = MakeOrder(who, pickup, lines);
            List<string> problems = orders.CheckOrder(order, placed);
            PriceQuote quote = orders.Quote(order);

            var result = new TestResult
            {
                Id = id,
                Purpose = purpose,
                Expected = $"Allowed. Total {Money(total)}, deposit {Money(deposit)}, balance {Money(balance)}"
            };

            if (problems.Count > 0)
            {
                result.Actual = "Blocked: " + string.Join(" ", problems);
                return result;
            }

            result.Actual =
                $"Allowed. Subtotal {Money(quote.RoundedSubtotal)}, discount {Money(quote.RoundedDiscount)}, " +
                $"tax {Money(quote.RoundedTax)} ({quote.Tax.ToString("0.#####", US)}), total {Money(quote.Total)} " +
                $"({quote.TotalExact.ToString("0.#####", US)}), deposit {Money(quote.DepositDue)}, balance {Money(quote.BalanceDue)}";
            result.Passed = quote.Total == total && quote.DepositDue == deposit && quote.BalanceDue == balance;
            return result;
        }

        private TestResult Blocked(string id, string purpose, (Customer, int?) who, DateTime placed, DateTime pickup,
            string expectedMessage, params OrderItem[] lines)
        {
            Order order = MakeOrder(who, pickup, lines);
            List<string> problems = orders.CheckOrder(order, placed);

            return new TestResult
            {
                Id = id,
                Purpose = purpose,
                Expected = "BLOCKED: " + expectedMessage,
                Actual = problems.Count == 0 ? "Allowed (no message)" : "BLOCKED: " + string.Join(" ", problems),
                Passed = problems.Contains(expectedMessage)
            };
        }

        // T9 b and c: the quantity is typed in, so it goes through the same check the cart uses.
        private TestResult CartQuantity(string id, string purpose, string typed)
        {
            string expected = $"Quantity must be a whole number from 1 to {store.Settings.MaxQuantityPerItem}.";
            var cart = new ShoppingCart(store.Settings.MaxQuantityPerItem);
            string actual;

            try
            {
                if (!int.TryParse(typed, out int quantity))
                {
                    throw new ArgumentException(expected);
                }
                cart.Add(store.Menu.FindById(4), quantity);
                actual = "Allowed (no message)";
            }
            catch (ArgumentException ex)
            {
                actual = "BLOCKED: " + ex.Message;
            }

            return new TestResult
            {
                Id = id,
                Purpose = purpose,
                Expected = "BLOCKED: " + expected,
                Actual = actual,
                Passed = actual == "BLOCKED: " + expected && cart.IsEmpty
            };
        }

        private Order MakeOrder((Customer Contact, int? AccountId) who, DateTime pickup, OrderItem[] lines)
        {
            var order = new Order(0, who.Contact)
            {
                AccountId = who.AccountId,
                RequestedDate = pickup
            };
            order.Items.AddRange(lines);
            return order;
        }

        private static (Customer, int?) Guest()
        {
            return (new GuestCustomer("Test", "Guest", "(334) 555-0100", ""), null);
        }

        // Uses the saved account when it exists, so signing in fills in the name and phone.
        private (Customer, int?) Account(int accountId, string first, string last, string phone)
        {
            AccountCustomer saved = store.Customers.FirstOrDefault(c => c.AccountId == accountId);
            Customer contact = saved != null
                ? new Customer(saved.FirstName, saved.LastName, saved.Phone, saved.Email)
                : new Customer(first, last, phone, "");
            return (contact, accountId);
        }

        private OrderItem Line(int productId, int quantity)
        {
            BakeryProduct product = store.Menu.FindById(productId)
                ?? throw new InvalidOperationException($"Menu item {productId} is missing from the saved menu.");
            return new OrderItem(product, quantity);
        }

        private OrderItem Cake(string message)
        {
            OrderItem line = Line(15, 1);
            line.CakeMessage = message;
            return line;
        }

        private static string Money(decimal amount)
        {
            return amount.ToString("C", US);
        }
    }
}
