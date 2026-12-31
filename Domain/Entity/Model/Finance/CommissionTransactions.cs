using Domain.Common.ConstrantEnums;
using Domain.Entity.Common;
using Domain.Entity.Idnetity;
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
    public class CommissionTransactions : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string VendorId { get; set; }
        

        [Required]
        public int BookingId { get; set; }

        [Required]
        public string CommissionType { get; set; }

        [Column(TypeName = "decimal(10,4)")]
        public decimal CommissionRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CommissionAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(VendorId))]
        public ApplicationUser? Vendor { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Bookings? Booking { get; set; }
    }
}
