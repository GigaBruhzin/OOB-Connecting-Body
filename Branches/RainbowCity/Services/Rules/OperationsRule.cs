using OliveBranchBakes.Branches.RainbowCity.Models;

namespace OliveBranchBakes.Branches.RainbowCity.Services.Rules
{
    // Abstract base class for operations rules (lead time, cart checks, deposits).
    // My variant rule is O4 Custom cakes (CustomCakeRule). SchedulingService and
    // PricingService loop over a list of OperationsRule objects and call these methods,
    // so each rule decides for itself what it needs.
    public abstract class OperationsRule
    {
        public abstract string Name { get; }

        // Does this rule care about this cart?
        public abstract bool AppliesTo(IEnumerable<OrderItem> lines);

        // Hours of notice this rule needs before pickup.
        public abstract int GetLeadTimeHours(BakerySettings settings);

        // The first sentence of the "too soon" message, for example
        // "Custom decorated cakes need 72 hours' notice."
        public virtual string GetLeadTimeMessage(BakerySettings settings)
        {
            return $"{Name} needs {GetLeadTimeHours(settings)} hours' notice.";
        }

        // Problems with the cart lines, in plain words. An empty list means OK.
        public virtual List<string> CheckLines(IEnumerable<OrderItem> lines, BakerySettings settings)
        {
            return new List<string>();
        }

        // Part of the total paid when ordering (0.25 = 25%). 0 means everything is paid at pickup.
        public virtual decimal GetDepositRate(BakerySettings settings)
        {
            return 0m;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
