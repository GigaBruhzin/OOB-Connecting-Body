using OliveBranchBakes.Branches.RainbowCity.Models;

namespace OliveBranchBakes.Branches.RainbowCity.Services.Rules
{
    // Abstract base class for pricing rules. Each variant pricing rule
    // (mine is P1 Baker's dozen) overrides Name and GetDiscount.
    public abstract class PricingRule : IPricingRule
    {
        public abstract string Name { get; }

        public abstract decimal GetDiscount(IEnumerable<OrderItem> lines, BakerySettings settings);

        public override string ToString()
        {
            return Name;
        }
    }
}
