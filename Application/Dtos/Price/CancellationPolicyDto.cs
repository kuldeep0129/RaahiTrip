using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Price
{
    public class CancellationPolicyRuleDto
    {
        public int HoursBeforeCheckIn { get; set; }
        public decimal RefundPercentage { get; set; }
        public decimal FixedPenalty { get; set; }
        public int RulePriority { get; set; }
    }

    public class CreateCancellationPolicyRuleDto : CancellationPolicyRuleDto
    {
        public int CancellationPolicyId { get; set; }
    }

    public class CancellationPolicyRuleResponseDto : CreateCancellationPolicyRuleDto
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
    }

    public class SaveCancellationPolicyDto
    {
        public string PolicyName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string PolicyType { get; set; } = string.Empty;
        public List<CancellationPolicyRuleDto> Rules { get; set; } = new();   // optional
    }

    public class CancellationPolicyResponseDto
    {
        public int Id { get; set; }
        public string PolicyName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string PolicyType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public List<CancellationPolicyRuleResponseDto> Rules { get; set; } = new();
    }
}
