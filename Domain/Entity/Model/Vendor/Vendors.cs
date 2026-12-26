using Domain.Common.ConstrantEnums;
using Domain.Entity.Common;
using Domain.Entity.Idnetity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public string? MobileNo { get; set; }
        public string? BusinessType { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string? CountryCode { get; set; } = "IN";
        public string? PreferredLanguage { get; set; } = "en";
        public bool? AcceptTerms { get; set; }
        public string? GSTNumber { get; set; }
        public string? ApprovalStatus { get; set; }
        public string? BusinessAddress { get; set; }

    }
}
