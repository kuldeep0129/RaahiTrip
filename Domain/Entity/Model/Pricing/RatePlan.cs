using Domain.Entity.Common;
using Domain.Entity.Model.Inventory;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Pricing
{
    public class RatePlan : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public long RoomTypeId { get; set; }

        [Required]
        [MaxLength(150)]
        public string RatePlanName { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string MealPlan { get; set; } = string.Empty;

        public bool Refundable { get; set; }

        public int? CancellationPolicyId { get; set; }

        public short MinimumNights { get; set; } = 1;

        public short? MaximumNights { get; set; }

        [ForeignKey(nameof(RoomTypeId))]
        public RoomType? RoomType { get; set; }

        [ForeignKey(nameof(CancellationPolicyId))]
        public CancellationPolicy? CancellationPolicy { get; set; }

        public ICollection<RatePlanDailyPrice> DailyPrices { get; set; }
            = new List<RatePlanDailyPrice>();
    }
}
