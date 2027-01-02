using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Finance
{
    public class RazorpaySettings
    {
        public const string SectionName = "Razorpay";
        public string KeyId { get; set; } = string.Empty;
        public string KeySecret { get; set; } = string.Empty;       // user-secrets / env me rakho
        public string WebhookSecret { get; set; } = string.Empty;   // user-secrets / env me rakho
    }

    public class FinanceSettings
    {
        public const string SectionName = "Finance";
        public decimal DefaultCommissionPercent { get; set; } = 10m;
        public decimal CommissionGstPercent { get; set; } = 18m;
        public string SummaryTokenSecret { get; set; } = string.Empty;   // min 32 chars
        public int SummaryTokenHours { get; set; } = 72;
        public string CompanyName { get; set; } = "RaahiTrip";
        public string CompanyGstin { get; set; } = string.Empty;
    }
}
