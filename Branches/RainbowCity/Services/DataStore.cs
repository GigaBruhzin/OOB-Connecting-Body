using System.Text.Json;
using System.Text.Json.Serialization;
using OliveBranchBakes.Branches.RainbowCity.Models;

namespace OliveBranchBakes.Branches.RainbowCity.Services
{
    // Saves and loads menu items, customer accounts, orders, and settings as JSON files.
    // The data survives closing and reopening the app.
    //
    // Missing file  -> that collection is rebuilt from SeedData and saved.
    // Damaged file  -> it is renamed *.damaged-<time>.json (kept, never deleted),
    //                  rebuilt from SeedData, and a friendly note is recorded.
    public class DataStore
    {
        public const string MenuFile = "menu.json";
        public const string CustomersFile = "customers.json";
        public const string OrdersFile = "orders.json";
        public const string SettingsFile = "settings.json";

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public DataStore()
            : this(DefaultDataFolder)
        {
        }

        // A folder can be passed in so tests never touch the real data.
        public DataStore(string dataFolder)
        {
            if (string.IsNullOrWhiteSpace(dataFolder))
            {
                throw new ArgumentException("A data folder is required.", nameof(dataFolder));
            }
            DataFolder = dataFolder;
        }

        public static string DefaultDataFolder =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "OliveBranchBakes",
                "Data");

        public string DataFolder { get; }

        public BakeryMenu Menu { get; private set; } = new BakeryMenu();

        public List<AccountCustomer> Customers { get; private set; } = new List<AccountCustomer>();

        public List<Order> Orders { get; private set; } = new List<Order>();

        public BakerySettings Settings { get; private set; } = new BakerySettings();

        public DateTime? LastLoaded { get; private set; }

        public DateTime? LastSaved { get; private set; }

        // Plain-language notes about what happened during the last Load().
        public List<string> LoadMessages { get; } = new List<string>();

        public void Load()
        {
            LoadMessages.Clear();
            Directory.CreateDirectory(DataFolder);

            bool needsSave = false;

            List<BakeryProduct> products = LoadFile(MenuFile, SeedData.CreateMenuItems, "menu items", ref needsSave);
            Menu = new BakeryMenu(products);
            Customers = LoadFile(CustomersFile, SeedData.CreateCustomers, "customer accounts", ref needsSave);
            Orders = LoadFile(OrdersFile, SeedData.CreateOrders, "orders", ref needsSave);
            Settings = LoadFile(SettingsFile, () => new BakerySettings(), "settings", ref needsSave);

            LastLoaded = DateTime.Now;

            if (needsSave)
            {
                Save();
            }
        }

        public void Save()
        {
            Directory.CreateDirectory(DataFolder);

            WriteFile(MenuFile, Menu.ToList());
            WriteFile(CustomersFile, Customers);
            WriteFile(OrdersFile, Orders);
            WriteFile(SettingsFile, Settings);

            LastSaved = DateTime.Now;
        }

        // Throws away the current data and starts again from SeedData.
        public void ResetToSeedData()
        {
            Menu = new BakeryMenu(SeedData.CreateMenuItems());
            Customers = SeedData.CreateCustomers();
            Orders = SeedData.CreateOrders();
            Settings = new BakerySettings();
            Save();
            LoadMessages.Clear();
            LoadMessages.Add("All data was reset to the starting sample data.");
        }

        private T LoadFile<T>(string fileName, Func<T> createSeed, string label, ref bool needsSave)
        {
            string path = Path.Combine(DataFolder, fileName);

            if (!File.Exists(path))
            {
                LoadMessages.Add($"No saved {label} were found, so the starting sample {label} were created.");
                needsSave = true;
                return createSeed();
            }

            try
            {
                string json = File.ReadAllText(path);
                T data = JsonSerializer.Deserialize<T>(json, JsonOptions);
                if (data == null)
                {
                    throw new JsonException("The file was empty.");
                }
                return data;
            }
            catch (Exception ex) when (ex is JsonException || ex is ArgumentException || ex is NotSupportedException)
            {
                // Keep the damaged file so nothing is lost, then start fresh from seed data.
                string backup = Path.Combine(
                    DataFolder,
                    $"{Path.GetFileNameWithoutExtension(fileName)}.damaged-{DateTime.Now:yyyyMMdd-HHmmss}.json");
                File.Move(path, backup, true);

                LoadMessages.Add(
                    $"The saved {label} could not be read, so the starting sample {label} were restored. " +
                    $"The old file was kept as {Path.GetFileName(backup)}.");
                needsSave = true;
                return createSeed();
            }
        }

        // Write to a temporary file first, then swap it in, so a crash mid-save
        // cannot leave a half-written data file behind.
        private void WriteFile<T>(string fileName, T data)
        {
            string path = Path.Combine(DataFolder, fileName);
            string tempPath = path + ".tmp";

            string json = JsonSerializer.Serialize(data, JsonOptions);
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, path, true);
        }
    }
}
