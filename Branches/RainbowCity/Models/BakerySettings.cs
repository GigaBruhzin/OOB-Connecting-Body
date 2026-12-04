namespace OliveBranchBakes.Branches.RainbowCity.Models
{
    // Tax and operations settings live in data (settings.json), not in code or forms,
    // so the owner can change a number without a new build.
    public class BakerySettings
    {
        public decimal TaxRate { get; set; } = 0.085m;

        // General rule: pickup at least 24 hours after ordering, at most 30 days ahead.
        public int StandardLeadTimeHours { get; set; } = 24;

        public int MaxDaysAhead { get; set; } = 30;

        // Variant O4 - custom decorated cakes.
        public int CustomCakeLeadTimeHours { get; set; } = 72;

        public int CustomCakeMessageMaxLength { get; set; } = 40;

        public decimal CustomCakeDepositRate { get; set; } = 0.25m;

        // Variant P1 - baker's dozen: every 13th cookie or muffin of one item is free.
        public int BakersDozenSize { get; set; } = 13;

        public List<ProductCategory> BakersDozenCategories { get; set; } =
            new List<ProductCategory> { ProductCategory.Cookies, ProductCategory.Muffins };

        // Largest quantity of one item on one order (no O5 limit in this variant).
        public int MaxQuantityPerItem { get; set; } = 99;

        // Closed days. Thanksgiving moves every year, so it is a flag, not a date.
        public bool ClosedOnThanksgiving { get; set; } = true;

        // Fixed closed dates as "MM-dd".
        public List<string> ClosedDates { get; set; } = new List<string> { "12-25" };
    }
}
