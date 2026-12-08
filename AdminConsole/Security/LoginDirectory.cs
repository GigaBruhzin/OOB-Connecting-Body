using OliveBranchBakes.Branches.AlexanderCity;
using OliveBranchBakes.Branches.Daphne;
using OliveBranchBakes.Branches.RainbowCity;

namespace OliveBranchBakes.Security
{
    public static class LoginDirectory
    {
        public static AdminAccount Admin { get; } =
            new AdminAccount("776271@faulkner.edu", "Olive123");

        public static BranchAccount Daphne { get; } =
            new BranchAccount("Daphne", "daphne", "Daphne#1", DaphneBranch.CreateStartForm);

        public static BranchAccount RainbowCity { get; } =
            new BranchAccount("Rainbow City", "rainbowcity", "Rainbow#2", RainbowCityBranch.CreateStartForm);

        public static BranchAccount AlexanderCity { get; } =
            new BranchAccount("Alexander City", "alexandercity", "Alexander#3", AlexanderCityBranch.CreateStartForm);

        public static IReadOnlyList<BranchAccount> Branches { get; } =
            new[] { Daphne, RainbowCity, AlexanderCity };

        public static BranchAccount? FindBranch(string? username, string? password) =>
            Branches.FirstOrDefault(branch => branch.Matches(username, password));
    }
}
