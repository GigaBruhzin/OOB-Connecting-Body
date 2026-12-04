namespace OliveBranchBakes.Branches.RainbowCity.Models
{
    // The customer's cart before the order is placed.
    // Rules: adding an item that is already in the cart raises its quantity instead of
    // adding a second line, and every quantity must be a whole number from 1 to the limit.
    public class ShoppingCart
    {
        private readonly List<OrderItem> lines = new List<OrderItem>();

        public ShoppingCart(int maxQuantityPerItem)
        {
            if (maxQuantityPerItem < 1)
            {
                throw new ArgumentException("The quantity limit must be at least 1.");
            }
            MaxQuantityPerItem = maxQuantityPerItem;
        }

        public int MaxQuantityPerItem { get; }

        // Raised every time the cart changes, so the form can redraw the list and subtotal.
        public event EventHandler Changed;

        public IReadOnlyList<OrderItem> Lines => lines.AsReadOnly();

        public bool IsEmpty => lines.Count == 0;

        public int ItemCount => lines.Sum(l => l.Quantity);

        // Unrounded; rounded only when displayed.
        public decimal Subtotal => lines.Sum(l => l.LineTotal);

        public void Add(BakeryProduct product, int quantity)
        {
            if (product == null)
            {
                throw new ArgumentException("Please choose an item from the menu first.");
            }
            CheckQuantity(quantity);

            OrderItem existing = FindLine(product.ProductId);
            if (existing != null)
            {
                int newQuantity = existing.Quantity + quantity;
                if (newQuantity > MaxQuantityPerItem)
                {
                    throw new ArgumentException(
                        $"You already have {existing.Quantity} {product.Name} in your cart. " +
                        $"The most you can order of one item is {MaxQuantityPerItem}.");
                }
                existing.Quantity = newQuantity;
            }
            else
            {
                lines.Add(new OrderItem(product, quantity));
            }

            OnChanged();
        }

        public void ChangeQuantity(int productId, int newQuantity)
        {
            OrderItem line = FindLine(productId)
                ?? throw new ArgumentException("Please choose a line in your cart first.");
            CheckQuantity(newQuantity);
            line.Quantity = newQuantity;
            OnChanged();
        }

        public void Remove(int productId)
        {
            OrderItem line = FindLine(productId)
                ?? throw new ArgumentException("Please choose a line in your cart first.");
            lines.Remove(line);
            OnChanged();
        }

        public void Clear()
        {
            lines.Clear();
            OnChanged();
        }

        public void CheckNotEmpty()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Your cart is empty. Add at least one item before you review your order.");
            }
        }

        public OrderItem FindLine(int productId)
        {
            return lines.FirstOrDefault(l => l.ProductId == productId);
        }

        private void CheckQuantity(int quantity)
        {
            if (quantity < 1 || quantity > MaxQuantityPerItem)
            {
                throw new ArgumentException($"Quantity must be a whole number from 1 to {MaxQuantityPerItem}.");
            }
        }

        private void OnChanged()
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
