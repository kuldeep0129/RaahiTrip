using Domain.Entity.Common;
using Domain.Entity.Model.Booking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Finance
{
    public class SettlementItems : BaseDbModel
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public int SettlementId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrossAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CommissionAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetAmount { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(SettlementId))]
        public Settlements? Settlement { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Bookings? Booking { get; set; }
    }
}
