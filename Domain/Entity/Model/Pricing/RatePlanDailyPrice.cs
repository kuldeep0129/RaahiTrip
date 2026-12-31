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
    public class RatePlanDailyPrice : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RatePlanId { get; set; }

        [Column(TypeName = "date")]
        public DateTime PriceDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BasePrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraAdultPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraChildPrice { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxPercentage { get; set; }

        public bool IsClosed { get; set; } = false;

        public short MinimumStay { get; set; } = 1;

        [ForeignKey(nameof(RatePlanId))]
        public RatePlan? RatePlan { get; set; }
    }
}
