namespace OliveBranchBakes.Branches.Daphne
{
    /// <summary>
    /// Entry point the team admin console uses to open the Daphne branch.
    /// Returns the branch's start screen with the branch name in the title bar.
    /// </summary>
    public static class DaphneBranch
    {
        public static Form CreateStartForm()
        {
            Login start = new Login();
            start.Text = "Olive Branch Bakes – Daphne";
            return start;
        }
    }
}
