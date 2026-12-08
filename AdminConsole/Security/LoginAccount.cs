namespace OliveBranchBakes.Security
{
    public abstract class LoginAccount
    {
        private readonly string password;

        protected LoginAccount(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("A login needs a username.", nameof(username));
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("A login needs a password.", nameof(password));

            Username = username.Trim();
            this.password = password;
        }

        public string Username { get; }

        public abstract string Role { get; }

        public bool Matches(string? username, string? password)
        {
            if (username is null || password is null)
                return false;

            return string.Equals(Username, username.Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(this.password, password, StringComparison.Ordinal);
        }
    }

    public sealed class AdminAccount : LoginAccount
    {
        public AdminAccount(string username, string password)
            : base(username, password)
        {
        }

        public override string Role => "Administrator";
    }

    public sealed class BranchAccount : LoginAccount
    {
        private readonly Func<Form> createStartForm;

        public BranchAccount(string branchName, string username, string password, Func<Form> createStartForm)
            : base(username, password)
        {
            BranchName = branchName;
            this.createStartForm = createStartForm ?? throw new ArgumentNullException(nameof(createStartForm));
        }

        public string BranchName { get; }

        public override string Role => BranchName + " branch";

        public Form CreateStartForm() => createStartForm();
    }
}
