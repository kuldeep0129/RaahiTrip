using Domain.Common.ConstrantEnums;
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
    public class PaymentTransactions : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int BookingId { get; set; }

        [Required]
        [MaxLength(40)]
        public string TransactionNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string GatewayName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string GatewayOrderId { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? GatewayPaymentId { get; set; }

        [Required]
        public PaymentMethodEnum PaymentMethod { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [Column(TypeName = "char(3)")]
        public string CurrencyCode { get; set; } = "INR";

        [Required]
        public string TransactionStatus { get; set; }

        public DateTime? PaidAt { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? GatewayResponse { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(BookingId))]
        public Bookings? Booking { get; set; }

        public ICollection<Refunds> Refunds { get; set; } = new List<Refunds>();
    }
}
