// Path: Application/Services/Pricing/CancellationRuleValidator.cs
using Application.Dtos.Price;
using System.Collections.Generic;
using System.Linq;

namespace Application.Services.Pricing
{
    internal static class CancellationRuleValidator
    {
        // Sirf active rules ki list pass karein
        public static bool IsValid(IReadOnlyCollection<CancellationPolicyRuleDto> rules)
        {
            if (rules.Count > 10) return false;

            if (rules.Any(r => r == null || r.HoursBeforeCheckIn < 0 || r.RefundPercentage is < 0 or > 100 ||
                               r.FixedPenalty < 0 || r.RulePriority < 0))
                return false;

            if (rules.Select(r => r.HoursBeforeCheckIn).Distinct().Count() != rules.Count) return false;

            // zyada pehle cancel karne par refund kam nahi ho sakta
            var sorted = rules.OrderBy(r => r.HoursBeforeCheckIn).ToList();
            return !sorted.Zip(sorted.Skip(1)).Any(x => x.Second.RefundPercentage < x.First.RefundPercentage);
        }
    }
}
