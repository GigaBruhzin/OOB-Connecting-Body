using System.Text.Json.Serialization;

namespace OliveBranchBakes.Branches.RainbowCity.Models
{
    public class Order
    {
        public Order()
        {
        }

        public Order(int orderId, Customer customer)
        {
            OrderId = orderId;
            Customer = customer;
        }

        public int OrderId { get; set; }

        // OBB-YYMMDD-### (assigned by OrderService when the order is placed).
        public string ConfirmationNumber { get; set; } = "";

        // A copy of the contact details at the time of the order.
        // For signed-in customers AccountId links back to the account.
        public Customer Customer { get; set; }

        public int? AccountId { get; set; }

        [JsonIgnore]
        public bool IsGuestOrder => !AccountId.HasValue;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        // Pickup date and time.
        public DateTime RequestedDate { get; set; }

        public FulfillmentType Fulfillment { get; set; } = FulfillmentType.Pickup;

        public string AllergyNotes { get; set; } = "";

        public string SpecialInstructions { get; set; } = "";

        public string GiftNote { get; set; } = "";

        public OrderSource Source { get; set; } = OrderSource.Other;

        // Every new order starts as Received. Customers can view but not change it.
        public OrderStatus Status { get; set; } = OrderStatus.Received;

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        // Totals saved when the order is placed (rounded to the cent).
        // Filled in by PricingService in checkpoint 3C.
        public decimal SavedSubtotal { get; set; }

        public decimal SavedDiscount { get; set; }

        public decimal SavedFees { get; set; }

        public decimal SavedTax { get; set; }

        public decimal SavedTotal { get; set; }

        public decimal SavedDepositDue { get; set; }

        public decimal SavedBalanceDue { get; set; }

        // Sum of line totals, before any discount. Unrounded.
        [JsonIgnore]
        public decimal Subtotal => Items.Sum(i => i.LineTotal);

        [JsonIgnore]
        public int ItemCount => Items.Sum(i => i.Quantity);

        [JsonIgnore]
        public bool HasCustomCake => Items.Any(i => i.IsCustomCake);

        public override string ToString()
        {
            string who = Customer == null ? "(no customer)" : Customer.FullName;
            return $"{ConfirmationNumber}  {RequestedDate:ddd M/d h:mm tt}  {who}  {Status}";
        }
    }
}
