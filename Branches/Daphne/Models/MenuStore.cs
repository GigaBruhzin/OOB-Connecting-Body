using OliveBranchBakes.Branches.Daphne.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.Json;

namespace OliveBranchBakes.Branches.Daphne.Models
{
    internal class MenuStore
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
        private static BindingList<FullMenu>? _items;

        /// <summary>products.txt, next to the executable.</summary>
        public static string FilePath { get; } = Path.Combine(AppContext.BaseDirectory, "products.txt");

        /// <summary>Set when products.txt existed but could not be read; null otherwise.</summary>
        public static string? LoadError { get; private set; }

        /// <summary>The menu. Loaded from products.txt the first time it is requested.</summary>
        public static BindingList<FullMenu> Items => _items ??= Load();

        public static void Save()
        {
            File.WriteAllText(FilePath, JsonSerializer.Serialize(Items.ToList(), JsonOptions));
        }

        /// <summary>Throws away the in-memory menu and reads products.txt again.</summary>
        public static void Reload()
        {
            _items = Load();
        }

        private static BindingList<FullMenu> Load()
        {
            LoadError = null;

            if (File.Exists(FilePath))
            {
                try
                {
                    var loaded = JsonSerializer.Deserialize<List<FullMenu>>(File.ReadAllText(FilePath));
                    if (loaded != null) return new BindingList<FullMenu>(loaded);
                }
                catch (Exception ex) when (ex is JsonException || ex is IOException || ex is UnauthorizedAccessException)
                {
                    LoadError = ex.Message;
                }
            }

            return new BindingList<FullMenu>(Defaults());
        }

        // Used the first time the app runs, before products.txt exists.
        private static List<FullMenu> Defaults() => new()
        {
            new FullMenu { FoodName = "Sourdough loaf",        FoodType = "Breads",   AllergyTags = "Gluten",            Price = 7.50 },
            new FullMenu { FoodName = "Chocolate chip cookie", FoodType = "Cookies",  AllergyTags = "Gluten;Dairy;Eggs", Price = 2.25 },
            new FullMenu { FoodName = "Blueberry muffin",      FoodType = "Muffins",  AllergyTags = "Gluten;Dairy;Eggs", Price = 3.00 },
            new FullMenu { FoodName = "Cinnamon roll",         FoodType = "Pastries", AllergyTags = "Gluten;Dairy;Eggs", Price = 3.75 },
            new FullMenu { FoodName = "Apple pie 9 inch",      FoodType = "Pies",     AllergyTags = "Gluten;Dairy",      Price = 22.00 },
            new FullMenu { FoodName = "Custom decorated cake", FoodType = "Cakes",    AllergyTags = "Gluten;Dairy;Eggs", Price = 45.00 },
            new FullMenu { FoodName = "Honey butter jar",      FoodType = "Extras",   AllergyTags = "Dairy",             Price = 5.00 },
        };

    }
}
