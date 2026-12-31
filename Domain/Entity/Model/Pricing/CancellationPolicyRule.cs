using Domain.Entity.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Pricing
{
    public class CancellationPolicyRule : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CancellationPolicyId { get; set; }

        public int HoursBeforeCheckIn { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal RefundPercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FixedPenalty { get; set; }

        public int RulePriority { get; set; }

        [ForeignKey(nameof(CancellationPolicyId))]
        public CancellationPolicy? CancellationPolicy { get; set; }
    }
}
