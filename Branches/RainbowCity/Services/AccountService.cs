using OliveBranchBakes.Branches.RainbowCity.Models;

namespace OliveBranchBakes.Branches.RainbowCity.Services
{
    // Creates customer accounts and signs customers in.
    // Passwords are only stored as a salted hash (PasswordHasher); the plain password is never saved.
    public class AccountService
    {
        public const int MinPasswordLength = 8;

        private readonly DataStore store;

        public AccountService()
            : this(AppServices.Data)
        {
        }

        public AccountService(DataStore store)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
        }

        // Throws ArgumentException with a friendly message when something is wrong.
        public AccountCustomer CreateAccount(string firstName, string lastName, string phone, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Please enter your email address. You will use it (or your phone number) to sign in.");
            }

            string passwordProblem = CheckPassword(password);
            if (passwordProblem != null)
            {
                throw new ArgumentException(passwordProblem);
            }

            int nextId = store.Customers.Count == 0 ? 1 : store.Customers.Max(c => c.AccountId) + 1;

            // The Customer properties check the name, phone, and email format.
            var account = new AccountCustomer(nextId, firstName, lastName, phone, email)
            {
                CreatedOn = DateTime.Now
            };

            if (store.Customers.Any(c => c.Phone == account.Phone))
            {
                throw new ArgumentException("An account with this phone number already exists. Please sign in instead.");
            }
            if (store.Customers.Any(c => string.Equals(c.Email, account.Email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException("An account with this email address already exists. Please sign in instead.");
            }

            var (hash, salt) = PasswordHasher.HashPassword(password);
            account.PasswordHash = hash;
            account.PasswordSalt = salt;

            store.Customers.Add(account);
            try
            {
                store.Save();
            }
            catch
            {
                // Saving failed, so take the account back out; the customer can try again.
                store.Customers.Remove(account);
                throw;
            }
            return account;
        }

        // Sign in with a phone number or email address. Throws ArgumentException if it does not match.
        public AccountCustomer SignIn(string phoneOrEmail, string password)
        {
            if (string.IsNullOrWhiteSpace(phoneOrEmail) || string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Please enter your phone number or email, and your password.");
            }

            AccountCustomer account = FindAccount(phoneOrEmail.Trim());

            // Same message for "no such account" and "wrong password", so nobody can
            // use this screen to find out who has an account.
            if (account == null || !PasswordHasher.Verify(password, account.PasswordHash, account.PasswordSalt))
            {
                throw new ArgumentException("That phone number or email and password do not match an account. Please try again.");
            }

            return account;
        }

        public List<Order> GetOrderHistory(int accountId)
        {
            return store.Orders
                .Where(o => o.AccountId == accountId)
                .OrderByDescending(o => o.RequestedDate)
                .ToList();
        }

        // Returns a friendly problem message, or null when the password is OK.
        public static string CheckPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength ||
                !password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            {
                return $"Your password needs at least {MinPasswordLength} characters, with at least one letter and one number.";
            }
            return null;
        }

        private AccountCustomer FindAccount(string phoneOrEmail)
        {
            if (phoneOrEmail.Contains('@'))
            {
                return store.Customers.FirstOrDefault(c =>
                    string.Equals(c.Email, phoneOrEmail, StringComparison.OrdinalIgnoreCase));
            }

            string digits = new string(phoneOrEmail.Where(char.IsDigit).ToArray());
            if (digits.Length == 11 && digits[0] == '1')
            {
                digits = digits.Substring(1);
            }
            return store.Customers.FirstOrDefault(c => c.Phone == digits);
        }
    }
}
