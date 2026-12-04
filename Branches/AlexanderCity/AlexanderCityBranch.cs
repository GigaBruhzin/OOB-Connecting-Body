using OliveBranchBakes.Branches.AlexanderCity.Forms;

namespace OliveBranchBakes.Branches.AlexanderCity;

/// <summary>
/// Entry point the team admin console uses to open the Alexander City branch
/// (Ruthie Smith's project). Returns the branch's start screen.
/// </summary>
public static class AlexanderCityBranch
{
    public static Form CreateStartForm()
    {
        WelcomeForm welcome = new WelcomeForm();
        welcome.UseAsBranch();
        return welcome;
    }
}
