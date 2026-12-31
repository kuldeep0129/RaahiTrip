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
    public class Refunds : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int PaymentTransactionId { get; set; }

        [Required]
        public int BookingCancellationId { get; set; }

        [Required]
        [MaxLength(40)]
        public string RefundNumber { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal RefundAmount { get; set; }

        [MaxLength(100)]
        public string? GatewayRefundId { get; set; }

        [Required]
        public string RefundStatus { get; set; }

        public DateTime? RefundedAt { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(PaymentTransactionId))]
        public PaymentTransactions? PaymentTransaction { get; set; }

        [ForeignKey(nameof(BookingCancellationId))]
        public BookingCancellations? BookingCancellation { get; set; }
    }
}
