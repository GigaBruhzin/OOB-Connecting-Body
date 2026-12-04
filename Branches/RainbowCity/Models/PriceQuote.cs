namespace OliveBranchBakes.Branches.RainbowCity.Models
{
    // The result of pricing a cart. Exact (unrounded) amounts are kept so the math matches
    // my test table; the Rounded... properties are what the customer sees and what is saved.
    // Rounding is always to the cent, half away from zero ($48.825 -> $48.83).
    public class PriceQuote
    {
        public decimal Subtotal { get; set; }

        public decimal Discount { get; set; }

        public string DiscountName { get; set; } = "";

        public decimal Fees { get; set; }

        public decimal TaxRate { get; set; }

        public decimal DiscountedSubtotal => Subtotal - Discount;

        public decimal Tax => (DiscountedSubtotal + Fees) * TaxRate;

        public decimal TotalExact => DiscountedSubtotal + Fees + Tax;

        public decimal Total => RoundMoney(TotalExact);

        // 0 when no deposit is needed. The deposit is a share of the rounded total,
        // and the balance is the rest, so deposit + balance always equals the total.
        public decimal DepositRate { get; set; }

        public decimal DepositDue => RoundMoney(Total * DepositRate);

        public decimal BalanceDue => Total - DepositDue;

        public bool NeedsDeposit => DepositRate > 0m;

        public decimal RoundedSubtotal => RoundMoney(Subtotal);

        public decimal RoundedDiscount => RoundMoney(Discount);

        public decimal RoundedDiscountedSubtotal => RoundMoney(DiscountedSubtotal);

        public decimal RoundedFees => RoundMoney(Fees);

        public decimal RoundedTax => RoundMoney(Tax);

        // C#'s Math.Round uses banker's rounding by default (48.825 -> 48.82),
        // so AwayFromZero is passed on purpose.
        public static decimal RoundMoney(decimal amount)
        {
            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }
    }
}
