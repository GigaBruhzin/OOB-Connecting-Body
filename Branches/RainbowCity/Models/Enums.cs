namespace OliveBranchBakes.Branches.RainbowCity.Models
{
    // Phase 3: categories now match the common baseline items
    // (Breads, Cookies, Muffins, Pastries, Pies, Cakes, Extras).
    // Brownies is kept from Phase 2. "Seasonal" was removed as a category:
    // a seasonal item now keeps its real category (Pecan pie is a Pie) and
    // its season dates live on the product itself. See Docs/ChangeLog.md.
    public enum ProductCategory
    {
        Breads,
        Cookies,
        Muffins,
        Brownies,
        Pastries,
        Pies,
        Cakes,
        Extras
    }

    public enum Availability
    {
        Available,
        SoldOut,
        NotAvailable
    }

    public enum ContactMethod
    {
        Phone,
        Text,
        Email,
        Facebook
    }

    public enum FulfillmentType
    {
        Pickup,
        Delivery
    }

    public enum OrderSource
    {
        Church,
        Facebook,
        Coworker,
        Cafe,
        Referral,
        Other
    }

    // Phase 3 requires exactly these five statuses. Every new order is saved as Received.
    public enum OrderStatus
    {
        Received,
        Baking,
        Ready,
        PickedUp,
        Cancelled
    }
}
