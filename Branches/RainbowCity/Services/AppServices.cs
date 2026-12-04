namespace OliveBranchBakes.Branches.RainbowCity.Services
{
    // One shared DataStore for the whole app, loaded once in Program.Main.
    // Forms get data from here (and, from 3B on, from the services built on it)
    // instead of each form reading files itself.
    public static class AppServices
    {
        public static DataStore Data { get; private set; } = new DataStore();

        public static void Initialize(DataStore dataStore)
        {
            Data = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
            Data.Load();
        }
    }
}
