using Domain.Entity.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Pricing
{
    public class CancellationPolicy : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string PolicyName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [MaxLength(30)]
        public string PolicyType { get; set; } = string.Empty;

        public ICollection<CancellationPolicyRule> Rules { get; set; }   = new List<CancellationPolicyRule>();
    }
}
