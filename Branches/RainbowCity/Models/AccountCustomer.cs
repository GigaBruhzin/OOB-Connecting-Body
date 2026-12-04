namespace OliveBranchBakes.Branches.RainbowCity.Models
{
    public class AccountCustomer : Customer
    {
        public AccountCustomer()
        {
        }

        public AccountCustomer(int accountId, string firstName, string lastName, string phone, string email)
            : base(firstName, lastName, phone, email)
        {
            AccountId = accountId;
        }

        public int AccountId { get; set; }

        // Phase 3: the plaintext Password property was replaced.
        // Only a salted hash is ever stored (see PasswordHasher).
        public string PasswordHash { get; set; } = "";

        public string PasswordSalt { get; set; } = "";

        public string SavedPreferences { get; set; } = "";

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        // Phase 3: OrderHistory was removed from this class. Orders are saved once
        // in orders.json and point back here with Order.AccountId; OrderService
        // looks up a customer's history. This avoids saving every order twice.
    }
}
