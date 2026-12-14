using Domain.Entity.Common;
using Domain.Entity.Idnetity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Authentication
{
    public class RefreshToken 
    {
        public long Id { get; set; }
        public string? UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }
        public Guid? FamilyId { get; set; }
        public string TokenHash { get; set; } = default!;

        public DateTime CreatedAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public DateTime AbsoluteExpiresAtUtc { get; set; }
        public string? CreatedByIp { get; set; }
        public string? UserAgent { get; set; }
        public DateTime? RevokedAtUtc { get; set; }
        public string? RevokedByIp { get; set; }
        public string? RevokeReason { get; set; }
        public string? ReplacedByTokenHash { get; set; }
        public bool IsRevoked => RevokedAtUtc.HasValue;
        public bool IsExpired(DateTime nowUtc) => nowUtc >= ExpiresAtUtc;
    }
}
