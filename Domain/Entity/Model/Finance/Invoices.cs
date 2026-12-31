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
    public class Invoices : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        [MaxLength(40)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Column(TypeName = "date")]
        public DateTime InvoiceDate { get; set; }

        [MaxLength(20)]
        public string? CustomerGSTIN { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxableAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CGST { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SGST { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal IGST { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [MaxLength(500)]
        public string InvoicePath { get; set; } = string.Empty;



        // Navigation Property
        [ForeignKey(nameof(BookingId))]
        public Bookings? Booking { get; set; }
    }
}
