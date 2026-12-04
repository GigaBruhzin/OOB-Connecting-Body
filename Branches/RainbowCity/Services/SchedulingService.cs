using System.Globalization;
using OliveBranchBakes.Branches.RainbowCity.Models;
using OliveBranchBakes.Branches.RainbowCity.Services.Rules;

namespace OliveBranchBakes.Branches.RainbowCity.Services
{
    // Decides whether a pickup date and time is allowed for a cart.
    //   - at least 24 hours' notice (72 hours when the cart has a custom cake - O4)
    //   - no more than 30 days ahead
    //   - closed on December 25 and Thanksgiving Day
    //   - custom cake messages of 40 characters or less (O4)
    // Every number comes from BakerySettings.
    public class SchedulingService
    {
        private static readonly CultureInfo US = CultureInfo.GetCultureInfo("en-US");

        private readonly BakerySettings settings;
        private readonly List<OperationsRule> operationsRules;

        public SchedulingService()
            : this(AppServices.Data.Settings)
        {
        }

        public SchedulingService(BakerySettings settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
            operationsRules = new List<OperationsRule> { new CustomCakeRule() };
        }

        // The notice this cart needs: the standard 24 hours, or more if a rule (O4) asks for more.
        public int GetRequiredLeadTimeHours(IEnumerable<OrderItem> lines)
        {
            return operationsRules
                .Where(r => r.AppliesTo(lines))
                .Select(r => r.GetLeadTimeHours(settings))
                .Append(settings.StandardLeadTimeHours)
                .Max();
        }

        public DateTime GetEarliestPickup(IEnumerable<OrderItem> lines, DateTime placedAt)
        {
            return placedAt.AddHours(GetRequiredLeadTimeHours(lines));
        }

        // All the problems with this pickup, in plain words. An empty list means the pickup is allowed.
        public List<string> CheckPickup(IEnumerable<OrderItem> lines, DateTime placedAt, DateTime pickup)
        {
            List<OrderItem> items = (lines ?? Enumerable.Empty<OrderItem>()).ToList();
            var problems = new List<string>();

            string closedMessage = GetClosedMessage(pickup.Date);
            if (closedMessage != null)
            {
                problems.Add(closedMessage);
            }

            DateTime earliest = GetEarliestPickup(items, placedAt);
            if (pickup < earliest)
            {
                problems.Add(GetLeadTimeMessage(items) +
                    $" The earliest pickup for this cart is {earliest.ToString("ddd M/d", US)} at {earliest.ToString("h:mm tt", US)}.");
            }

            DateTime latest = placedAt.Date.AddDays(settings.MaxDaysAhead);
            if (pickup.Date > latest)
            {
                problems.Add($"Orders can be placed at most {settings.MaxDaysAhead} days ahead. " +
                    $"Please choose a pickup on or before {latest.ToString("ddd M/d", US)}.");
            }

            foreach (OperationsRule rule in operationsRules.Where(r => r.AppliesTo(items)))
            {
                problems.AddRange(rule.CheckLines(items, settings));
            }

            return problems;
        }

        // Checks one cake message before it goes in the cart. Returns null when it is OK.
        public string CheckCakeMessage(string message)
        {
            return CustomCakeRule.CheckMessage(message, settings);
        }

        // Returns why the bakery is closed on this date, or null when it is open.
        public string GetClosedMessage(DateTime date)
        {
            if (settings.ClosedOnThanksgiving && date.Date == GetThanksgiving(date.Year))
            {
                return "We're closed on Thanksgiving Day. Please choose another pickup day.";
            }

            string monthDay = date.ToString("MM-dd", CultureInfo.InvariantCulture);
            if (settings.ClosedDates.Contains(monthDay))
            {
                return $"We're closed on {date.ToString("MMMM d", US)}. Please choose another pickup day.";
            }

            return null;
        }

        public bool IsClosed(DateTime date)
        {
            return GetClosedMessage(date) != null;
        }

        // Thanksgiving is the fourth Thursday in November.
        public static DateTime GetThanksgiving(int year)
        {
            DateTime first = new DateTime(year, 11, 1);
            int daysToThursday = ((int)DayOfWeek.Thursday - (int)first.DayOfWeek + 7) % 7;
            return first.AddDays(daysToThursday + 21);
        }

        private string GetLeadTimeMessage(List<OrderItem> items)
        {
            OperationsRule strictest = operationsRules
                .Where(r => r.AppliesTo(items) && r.GetLeadTimeHours(settings) > settings.StandardLeadTimeHours)
                .OrderByDescending(r => r.GetLeadTimeHours(settings))
                .FirstOrDefault();

            return strictest != null
                ? strictest.GetLeadTimeMessage(settings)
                : $"Orders need {settings.StandardLeadTimeHours} hours' notice.";
        }
    }
}
