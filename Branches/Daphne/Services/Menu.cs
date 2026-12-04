using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Branches.Daphne.Services
{
    internal class Menu
    {
        // Menu items are all tagged with specific allergens (nuts, peanuts, dairy, etc)

        // Class items include pastry type, allergens, any additional custom instructions (generic) and item specific custom instructions
    }

    public class FullMenu
    {
        public string FoodName { get; set; }
        public string FoodType { get; set; }
        public string AllergyTags { get; set; }
        public double Price { get; set; }


        public IEnumerable<string> GetTags() => AllergyTags.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
    
}
