namespace OliveBranchBakes
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Phase 1 starts at the admin console. Phase 2 changes this to the admin login (frmLogin).
            Application.Run(new frmAdminConsole());
        }
    }
}
