using Domain.Entity.Common;
using Domain.Entity.Idnetity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Model.Vendor
{
    public class Vendors : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        public string? userId { get; set; }
        [ForeignKey(nameof(userId))]
        public ApplicationUser? user { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? BusinessType { get; set; }
        public string? GSTNumber { get; set; }
        public string? ApprovalStatus { get; set; }
        public string? BusinessAddress { get; set; }

    }
}
