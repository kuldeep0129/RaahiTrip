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
    public class VendorDocuments : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        public string? UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

      
        public string? DocumentType { get; set; }
        public string? FilePath { get; set; }
        public string? VerificationStatus { get; set; }
        public string? PublicId { get; set; }
        public string? FileType { get; set; }
        public string? VerifiedBy { get; set; }
        [ForeignKey(nameof(VerifiedBy))]
        public ApplicationUser? VerifiedByUser { get; set; }

        public DateTime? VerifiedAt { get; set; }
    }
}
