using OliveBranchBakes.Branches.RainbowCity.Models;

namespace OliveBranchBakes.Branches.RainbowCity.Services.Rules
{
    // Variant O4 - Custom cakes: 72 hours' notice, a cake message of 40 characters or less,
    // and a 25% deposit when ordering. The numbers come from BakerySettings, not from this code.
    public class CustomCakeRule : OperationsRule
    {
        public override string Name => "Custom decorated cakes";

        public override bool AppliesTo(IEnumerable<OrderItem> lines)
        {
            return lines != null && lines.Any(l => l.IsCustomCake);
        }

        public override int GetLeadTimeHours(BakerySettings settings)
        {
            return settings.CustomCakeLeadTimeHours;
        }

        public override string GetLeadTimeMessage(BakerySettings settings)
        {
            return $"Custom decorated cakes need {settings.CustomCakeLeadTimeHours} hours' notice.";
        }

        public override List<string> CheckLines(IEnumerable<OrderItem> lines, BakerySettings settings)
        {
            var problems = new List<string>();
            foreach (OrderItem line in lines.Where(l => l.IsCustomCake))
            {
                string message = CheckMessage(line.CakeMessage, settings);
                if (message != null)
                {
                    problems.Add(message);
                }
            }
            return problems;
        }

        public override decimal GetDepositRate(BakerySettings settings)
        {
            return settings.CustomCakeDepositRate;
        }

        // Returns a friendly problem message, or null when the cake message is OK.
        public static string CheckMessage(string cakeMessage, BakerySettings settings)
        {
            int length = (cakeMessage ?? "").Trim().Length;
            if (length > settings.CustomCakeMessageMaxLength)
            {
                return $"Cake messages can be at most {settings.CustomCakeMessageMaxLength} characters. Yours has {length}.";
            }
            return null;
        }
    }
}
