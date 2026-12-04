namespace OliveBranchBakes.Branches.RainbowCity.Models
{
    public class GuestCustomer : Customer
    {
        public GuestCustomer()
        {
        }

        public GuestCustomer(string firstName, string lastName, string phone, string email)
            : base(firstName, lastName, phone, email)
        {
        }
    }
}
