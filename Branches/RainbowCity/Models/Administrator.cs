namespace OliveBranchBakes.Branches.RainbowCity.Models
{
    public class Administrator
    {
        public Administrator()
        {
        }

        public Administrator(string username, string password)
        {
            Username = username;
            Password = password;
        }

        public string Username { get; set; } = "";

        public string Password { get; set; } = "";
    }
}
