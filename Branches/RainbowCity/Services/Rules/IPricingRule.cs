using OliveBranchBakes.Branches.RainbowCity.Models;

namespace OliveBranchBakes.Branches.RainbowCity.Services.Rules
{
    // Interface: anything that can take money off a cart.
    // PricingService only knows about this interface, so a new pricing rule
    // can be added later without changing PricingService.
    public interface IPricingRule
    {
        string Name { get; }

        // The amount to take off the subtotal. Unrounded.
        decimal GetDiscount(IEnumerable<OrderItem> lines, BakerySettings settings);
    }
}
