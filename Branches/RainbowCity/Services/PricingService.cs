using OliveBranchBakes.Branches.RainbowCity.Models;
using OliveBranchBakes.Branches.RainbowCity.Services.Rules;

namespace OliveBranchBakes.Branches.RainbowCity.Services
{
    // Works out the price of a cart, following the steps in Docs/TestTable.md:
    // 1. subtotal  2. P1 Baker's dozen discount  3. fees ($0)  4. tax 8.5%  5. O4 deposit and balance.
    // The forms never do this math themselves.
    public class PricingService
    {
        private readonly BakerySettings settings;
        private readonly List<IPricingRule> pricingRules;
        private readonly List<OperationsRule> operationsRules;

        public PricingService()
            : this(AppServices.Data.Settings)
        {
        }

        public PricingService(BakerySettings settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));

            // My Variant Card rules. Both lists hold base types, so the service
            // calls the overridden methods without knowing the exact rule class.
            pricingRules = new List<IPricingRule> { new BakersDozenRule() };
            operationsRules = new List<OperationsRule> { new CustomCakeRule() };
        }

        public PriceQuote Calculate(IEnumerable<OrderItem> lines)
        {
            List<OrderItem> items = (lines ?? Enumerable.Empty<OrderItem>()).ToList();

            var quote = new PriceQuote
            {
                Subtotal = items.Sum(i => i.LineTotal),
                Fees = 0m,                      // my rules have no fees
                TaxRate = settings.TaxRate
            };

            foreach (IPricingRule rule in pricingRules)
            {
                decimal amount = rule.GetDiscount(items, settings);
                if (amount > 0m)
                {
                    quote.Discount += amount;
                    quote.DiscountName = quote.DiscountName.Length == 0 ? rule.Name : quote.DiscountName + ", " + rule.Name;
                }
            }

            // A discount can never make the subtotal negative.
            if (quote.Discount > quote.Subtotal)
            {
                quote.Discount = quote.Subtotal;
            }

            // If more than one rule asks for a deposit, use the biggest one.
            quote.DepositRate = operationsRules
                .Where(r => r.AppliesTo(items))
                .Select(r => r.GetDepositRate(settings))
                .DefaultIfEmpty(0m)
                .Max();

            return quote;
        }

        // Copies the rounded totals onto the order so they are saved with it.
        // A later price or tax change will not change a past order.
        public PriceQuote SaveTotalsOn(Order order)
        {
            if (order == null)
            {
                throw new ArgumentNullException(nameof(order));
            }

            PriceQuote quote = Calculate(order.Items);
            order.SavedSubtotal = quote.RoundedSubtotal;
            order.SavedDiscount = quote.RoundedDiscount;
            order.SavedFees = quote.RoundedFees;
            order.SavedTax = quote.RoundedTax;
            order.SavedTotal = quote.Total;
            order.SavedDepositDue = quote.DepositDue;
            order.SavedBalanceDue = quote.BalanceDue;
            return quote;
        }
    }
}
