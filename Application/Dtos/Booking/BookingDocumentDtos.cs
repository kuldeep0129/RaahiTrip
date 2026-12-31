using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Booking
{
    public class GenerateDocumentDto
    {
        // BookingVoucher ya Invoice
        [Required, EnumDataType(typeof(BookingDocumentType))]
        public BookingDocumentType? DocumentType { get; set; }
    }

    // FilePath jaan-boojh kar response me nahi hai
    public class BookingDocumentResponseDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed record DocumentFile(byte[] Content, string FileName);
}
