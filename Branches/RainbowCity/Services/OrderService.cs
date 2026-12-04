using System.Globalization;
using OliveBranchBakes.Branches.RainbowCity.Models;

namespace OliveBranchBakes.Branches.RainbowCity.Services
{
    // Checks, prices, and saves orders.
    //   CheckOrder  - every rule, as a list of friendly messages (empty list = OK)
    //   Quote       - the price from PricingService
    //   PlaceOrder  - checks again, gives the order an ID and an OBB-YYMMDD-### confirmation
    //                 number, saves the totals, sets the status to Received, and saves to orders.json
    public class OrderService
    {
        private readonly DataStore store;
        private readonly PricingService pricing;
        private readonly SchedulingService scheduling;
        private readonly MenuService menu;

        public OrderService()
            : this(AppServices.Data)
        {
        }

        public OrderService(DataStore store)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            pricing = new PricingService(store.Settings);
            scheduling = new SchedulingService(store.Settings);
            menu = new MenuService(store);
        }

        public PricingService Pricing => pricing;

        public SchedulingService Scheduling => scheduling;

        public PriceQuote Quote(Order order)
        {
            return pricing.Calculate(order?.Items);
        }

        public List<string> CheckOrder(Order order, DateTime placedAt)
        {
            var problems = new List<string>();

            if (order == null)
            {
                problems.Add("There is no order to check.");
                return problems;
            }

            if (order.Customer == null)
            {
                problems.Add("Please enter your name and phone number.");
            }

            if (order.Items.Count == 0)
            {
                problems.Add("Your cart is empty. Add at least one item before placing your order.");
                return problems;
            }

            foreach (OrderItem line in order.Items)
            {
                if (line.Quantity < 1 || line.Quantity > store.Settings.MaxQuantityPerItem)
                {
                    problems.Add($"Quantity must be a whole number from 1 to {store.Settings.MaxQuantityPerItem}.");
                }

                BakeryProduct product = store.Menu.FindById(line.ProductId);
                if (product == null || product.Availability != Availability.Available)
                {
                    problems.Add($"{line.ProductName} is not available right now. Please remove it from your cart.");
                }
                else if (!product.IsInSeason(order.RequestedDate))
                {
                    problems.Add(menu.GetSeasonMessage(product));
                }
            }

            problems.AddRange(scheduling.CheckPickup(order.Items, placedAt, order.RequestedDate));

            return problems.Distinct().ToList();
        }

        // Throws InvalidOperationException (with every problem listed) if the order breaks a rule.
        public Order PlaceOrder(Order order, DateTime placedAt)
        {
            List<string> problems = CheckOrder(order, placedAt);
            if (problems.Count > 0)
            {
                throw new InvalidOperationException(string.Join(Environment.NewLine, problems));
            }

            order.OrderDate = placedAt;
            order.Status = OrderStatus.Received;
            order.OrderId = store.Orders.Count == 0 ? 1001 : store.Orders.Max(o => o.OrderId) + 1;
            order.ConfirmationNumber = NextConfirmationNumber(placedAt);
            pricing.SaveTotalsOn(order);

            store.Orders.Add(order);
            try
            {
                store.Save();
            }
            catch
            {
                // Saving failed, so take the order back out; the customer can try again.
                store.Orders.Remove(order);
                throw;
            }

            return order;
        }

        // OBB-YYMMDD-### : the date the order was placed, then 001, 002, ... for that day.
        public string NextConfirmationNumber(DateTime placedAt)
        {
            string prefix = "OBB-" + placedAt.ToString("yyMMdd", CultureInfo.InvariantCulture) + "-";

            int lastNumber = store.Orders
                .Where(o => o.ConfirmationNumber != null && o.ConfirmationNumber.StartsWith(prefix))
                .Select(o => int.TryParse(o.ConfirmationNumber.Substring(prefix.Length), out int n) ? n : 0)
                .DefaultIfEmpty(0)
                .Max();

            return prefix + (lastNumber + 1).ToString("000");
        }

        // A separate copy of a cart line for the order, so later cart changes do not change the order.
        public static OrderItem CopyLine(OrderItem line)
        {
            return new OrderItem
            {
                ProductId = line.ProductId,
                ProductName = line.ProductName,
                Category = line.Category,
                IsCustomCake = line.IsCustomCake,
                UnitPrice = line.UnitPrice,
                Quantity = line.Quantity,
                CakeMessage = line.CakeMessage
            };
        }
    }
}
