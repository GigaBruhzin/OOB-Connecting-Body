using System.Text.Json.Serialization;

namespace OliveBranchBakes.Branches.RainbowCity.Models
{
    public class BakeryProduct
    {
        private string name = "";
        private decimal price;
        private int? seasonStartMonth;
        private int? seasonStartDay;
        private int? seasonEndMonth;
        private int? seasonEndDay;

        public BakeryProduct()
        {
        }

        public BakeryProduct(int productId, string name, ProductCategory category, decimal price, string servingSize)
        {
            ProductId = productId;
            Name = name;
            Category = category;
            Price = price;
            ServingSize = servingSize;
        }

        public int ProductId { get; set; }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Every menu item needs a name.");
                }
                name = value.Trim();
            }
        }

        public ProductCategory Category { get; set; }

        public string Description { get; set; } = "";

        // decimal, never float or double: money must add up to the exact cent.
        public decimal Price
        {
            get { return price; }
            set
            {
                if (value <= 0m)
                {
                    throw new ArgumentException("A menu item's price must be more than $0.00.");
                }
                price = value;
            }
        }

        public string ServingSize { get; set; } = "";

        public string Allergens { get; set; } = "";

        public Availability Availability { get; set; } = Availability.Available;

        public string ImagePath { get; set; } = "";

        // Variant O4: custom decorated cakes need 72 hours, a short message, and a deposit.
        public bool IsCustomCake { get; set; }

        // Season dates are stored as month/day so they repeat every year.
        // All four are null for year-round items.
        public int? SeasonStartMonth
        {
            get { return seasonStartMonth; }
            set { seasonStartMonth = CheckMonth(value); }
        }

        public int? SeasonStartDay
        {
            get { return seasonStartDay; }
            set { seasonStartDay = CheckDay(value); }
        }

        public int? SeasonEndMonth
        {
            get { return seasonEndMonth; }
            set { seasonEndMonth = CheckMonth(value); }
        }

        public int? SeasonEndDay
        {
            get { return seasonEndDay; }
            set { seasonEndDay = CheckDay(value); }
        }

        [JsonIgnore]
        public bool IsSeasonal =>
            SeasonStartMonth.HasValue && SeasonStartDay.HasValue &&
            SeasonEndMonth.HasValue && SeasonEndDay.HasValue;

        public void SetSeason(int startMonth, int startDay, int endMonth, int endDay)
        {
            SeasonStartMonth = startMonth;
            SeasonStartDay = startDay;
            SeasonEndMonth = endMonth;
            SeasonEndDay = endDay;
        }

        // True when the date falls inside the season (both ends included).
        // Handles seasons that cross the new year, such as Nov 15 to Jan 5.
        public bool IsInSeason(DateTime date)
        {
            if (!IsSeasonal)
            {
                return true;
            }

            int day = date.Month * 100 + date.Day;
            int start = SeasonStartMonth.Value * 100 + SeasonStartDay.Value;
            int end = SeasonEndMonth.Value * 100 + SeasonEndDay.Value;

            if (start <= end)
            {
                return day >= start && day <= end;
            }

            // Season wraps past December 31.
            return day >= start || day <= end;
        }

        [JsonIgnore]
        public string SeasonText =>
            IsSeasonal
                ? $"{MonthName(SeasonStartMonth.Value)} {SeasonStartDay} to {MonthName(SeasonEndMonth.Value)} {SeasonEndDay}"
                : "Year-round";

        public override string ToString()
        {
            return $"{Name} ({Category})  {Price:C}";
        }

        private static string MonthName(int month)
        {
            return new DateTime(2000, month, 1).ToString("MMM");
        }

        private static int? CheckMonth(int? value)
        {
            if (value.HasValue && (value < 1 || value > 12))
            {
                throw new ArgumentException("A season month must be from 1 to 12.");
            }
            return value;
        }

        private static int? CheckDay(int? value)
        {
            if (value.HasValue && (value < 1 || value > 31))
            {
                throw new ArgumentException("A season day must be from 1 to 31.");
            }
            return value;
        }
    }
}
