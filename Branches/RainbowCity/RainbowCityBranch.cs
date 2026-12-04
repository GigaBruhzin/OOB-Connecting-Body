using OliveBranchBakes.Branches.RainbowCity.Forms;
using OliveBranchBakes.Branches.RainbowCity.Services;

namespace OliveBranchBakes.Branches.RainbowCity
{
    /// <summary>
    /// Entry point the team admin console uses to open the Rainbow City branch.
    /// Loads the branch's saved data once, then returns the branch's start screen.
    /// </summary>
    public static class RainbowCityBranch
    {
        private static bool dataLoaded;

        public static Form CreateStartForm()
        {
            if (!dataLoaded)
            {
                AppServices.Initialize(new DataStore());
                dataLoaded = true;
            }

            WelcomeForm welcome = new WelcomeForm();
            welcome.UseAsBranch();
            return welcome;
        }
    }
}
