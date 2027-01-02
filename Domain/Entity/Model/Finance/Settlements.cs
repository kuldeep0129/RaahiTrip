using Domain.Common.ConstrantEnums;
using Domain.Entity.Common;
using Domain.Entity.Model.Vendor;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Finance
{
    public class Settlements : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int VendorId { get; set; }

        [Required]
        [MaxLength(40)]
        public string SettlementNumber { get; set; } = string.Empty;

        [Column(TypeName = "date")]
        public DateTime SettlementPeriodStart { get; set; }

        [Column(TypeName = "date")]
        public DateTime SettlementPeriodEnd { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrossAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CommissionAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RefundAdjustment { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal OtherAdjustment { get; set; } = 0;

        [MaxLength(100)]
        public string? PayoutReference { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetPayable { get; set; }

        [Required]
        public string SettlementStatus { get; set; }

        public DateTime? PaidAt { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(VendorId))]
        public Vendors? Vendor { get; set; }

        public ICollection<SettlementItems> SettlementItems { get; set; }
            = new List<SettlementItems>();
    }
}
