using Domain.Common.ConstrantEnums;
using Domain.Entity.Common;
using Domain.Entity.Model.Booking;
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
    public class VendorLedger : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int VendorId { get; set; }

        public int? BookingId { get; set; }

        [Required]
        public string EntryType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DebitAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CreditAmount { get; set; }

        [Required]
        [MaxLength(50)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime EntryDate { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(VendorId))]
        public Vendors? Vendor { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Bookings? Booking { get; set; }
        public int? SettlementId { get; set; }

        [ForeignKey(nameof(SettlementId))]
        public Settlements? Settlement { get; set; }
    }
}
