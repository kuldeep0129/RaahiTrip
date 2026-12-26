using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Authentication
{
    public class PasswordResetSession
    {
        public Guid Id { get; set; }

        public string UserId { get; set; } = default!;
        public string Email { get; set; } = default!;

        // ---- OTP step
        public string? OtpHash { get; set; }
        public DateTime? OtpExpiresAtUtc { get; set; }
        public int OtpFailedAttempts { get; set; }
        public int OtpSentCount { get; set; }
        public DateTime? LastOtpSentAtUtc { get; set; }

        // ---- after OTP verified
        public DateTime? VerifiedAtUtc { get; set; }
        public string? ResetTokenHash { get; set; }
        public DateTime? ResetTokenExpiresAtUtc { get; set; }

        // ---- lifecycle
        public DateTime CreatedAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public DateTime? CompletedAtUtc { get; set; }
        public string? CreatedByIp { get; set; }
    }
}
