using OliveBranchBakes.Branches.AlexanderCity.Forms;

namespace OliveBranchBakes.Branches.AlexanderCity;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new WelcomeForm());
    }
}
