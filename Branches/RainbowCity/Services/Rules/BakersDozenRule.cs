using OliveBranchBakes.Branches.RainbowCity.Models;

namespace OliveBranchBakes.Branches.RainbowCity.Services.Rules
{
    // Variant P1 - Baker's dozen: for each cookie or muffin item, every 13th one is free.
    // Each line is counted by itself: 7 chocolate chip + 6 oatmeal cookies do not make a free cookie.
    public class BakersDozenRule : PricingRule
    {
        public override string Name => "Baker's dozen (every 13th cookie or muffin free)";

        public override decimal GetDiscount(IEnumerable<OrderItem> lines, BakerySettings settings)
        {
            if (lines == null || settings == null || settings.BakersDozenSize < 1)
            {
                return 0m;
            }

            decimal discount = 0m;
            foreach (OrderItem line in lines)
            {
                if (settings.BakersDozenCategories.Contains(line.Category))
                {
                    // Integer division rounds down: 14 / 13 = 1 free, 26 / 13 = 2 free.
                    int freeUnits = line.Quantity / settings.BakersDozenSize;
                    discount += freeUnits * line.UnitPrice;
                }
            }
            return discount;
        }
    }
}
