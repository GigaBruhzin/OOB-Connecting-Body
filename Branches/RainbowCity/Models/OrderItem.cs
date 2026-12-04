using System.Text.Json.Serialization;

namespace OliveBranchBakes.Branches.RainbowCity.Models
{
    // One line in a cart or order. The product's price is COPIED in when the line
    // is created, so a later menu price change never alters a past order.
    public class OrderItem
    {
        private int quantity;
        private decimal unitPrice;
        private string cakeMessage = "";

        public OrderItem()
        {
        }

        public OrderItem(BakeryProduct product, int quantity)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product));
            }

            ProductId = product.ProductId;
            ProductName = product.Name;
            Category = product.Category;
            UnitPrice = product.Price;
            IsCustomCake = product.IsCustomCake;
            Quantity = quantity;
        }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = "";

        public ProductCategory Category { get; set; }

        public bool IsCustomCake { get; set; }

        public decimal UnitPrice
        {
            get { return unitPrice; }
            set
            {
                if (value <= 0m)
                {
                    throw new ArgumentException("A line's unit price must be more than $0.00.");
                }
                unitPrice = value;
            }
        }

        // Upper limit is checked by the cart/order service using BakerySettings.
        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value < 1)
                {
                    throw new ArgumentException("Quantity must be a whole number of at least 1.");
                }
                quantity = value;
            }
        }

        // Only used for custom decorated cakes. The 40-character limit comes
        // from settings and is enforced by SchedulingService/OrderService.
        public string CakeMessage
        {
            get { return cakeMessage; }
            set { cakeMessage = (value ?? "").Trim(); }
        }

        // Unrounded. Rounding happens only when displaying or saving totals.
        [JsonIgnore]
        public decimal LineTotal => UnitPrice * Quantity;

        public override string ToString()
        {
            string text = $"{Quantity} x {ProductName} @ {UnitPrice:C} = {LineTotal:C}";
            return CakeMessage.Length > 0 ? $"{text}  \"{CakeMessage}\"" : text;
        }
    }
}
