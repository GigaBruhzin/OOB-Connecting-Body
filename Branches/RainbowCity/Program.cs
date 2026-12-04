using OliveBranchBakes.Branches.RainbowCity.Forms;
using OliveBranchBakes.Branches.RainbowCity.Services;

namespace OliveBranchBakes.Branches.RainbowCity
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                AppServices.Initialize(new DataStore());
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(
                    "Olive Branch Bakes could not open its saved data, so it cannot start right now.\n\n" +
                    "Please make sure this folder is not open in another program and that you can save files to it:\n" +
                    DataStore.DefaultDataFolder + "\n\nDetails: " + ex.Message,
                    "Saved Data Problem",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Application.Run(new WelcomeForm());
        }
    }
}
