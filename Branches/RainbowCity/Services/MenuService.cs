using OliveBranchBakes.Branches.RainbowCity.Models;

namespace OliveBranchBakes.Branches.RainbowCity.Services
{
    // Decides which menu items a customer can see and order.
    // Hides items that are sold out, not available, or out of season for the pickup date.
    public class MenuService
    {
        private readonly DataStore store;

        public MenuService()
            : this(AppServices.Data)
        {
        }

        public MenuService(DataStore store)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
        }

        // Categories that have at least one item on the menu, in enum order.
        public List<ProductCategory> GetCategories()
        {
            return store.Menu
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        // Items the customer can order for this pickup date.
        // category == null means "All".
        public List<BakeryProduct> GetOrderableItems(ProductCategory? category, DateTime pickupDate)
        {
            return store.Menu
                .Where(p => IsOrderable(p, pickupDate))
                .Where(p => category == null || p.Category == category.Value)
                .OrderBy(p => p.Category)
                .ThenBy(p => p.Name)
                .ToList();
        }

        public bool IsOrderable(BakeryProduct product, DateTime pickupDate)
        {
            return product.Availability == Availability.Available && product.IsInSeason(pickupDate);
        }

        // Seasonal items that are hidden for this pickup date, so the form can explain why.
        public List<BakeryProduct> GetHiddenSeasonalItems(DateTime pickupDate)
        {
            return store.Menu
                .Where(p => p.IsSeasonal && p.Availability == Availability.Available && !p.IsInSeason(pickupDate))
                .ToList();
        }

        public string GetSeasonMessage(BakeryProduct product)
        {
            return $"{product.Name} is available for pickups from {product.SeasonText}.";
        }

        // Cart lines that can no longer be ordered for a new pickup date.
        public List<OrderItem> FindLinesNotOrderable(ShoppingCart cart, DateTime pickupDate)
        {
            return cart.Lines
                .Where(line =>
                {
                    BakeryProduct product = store.Menu.FindById(line.ProductId);
                    return product == null || !IsOrderable(product, pickupDate);
                })
                .ToList();
        }
    }
}
