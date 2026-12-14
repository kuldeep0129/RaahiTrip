using Domain.Common.ConstrantEnums;
using Domain.Entity.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Authentication
{
    public class RegistrationSession 
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = default!;
        public string? NormalizedEmail { get; set; } = default!;
        public RegistrationProvider Provider { get; set; }
        public string? ProviderUserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? ProfileImageUrl { get; set; }

        public string? OtpHash { get; set; }
        public DateTime? OtpExpiresAtUtc { get; set; }
        public int? OtpFailedAttempts { get; set; }
        public int? OtpSentCount { get; set; }
        public DateTime? LastOtpSentAtUtc { get; set; }

        public bool IsEmailVerified { get; set; }
        public DateTime? VerifiedAtUtc { get; set; }
        public string? RegistrationTokenHash { get; set; }
        public DateTime? RegistrationTokenExpiresAtUtc { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public DateTime? CompletedAtUtc { get; set; }
        public string? CreatedByIp { get; set; }
    }
}
