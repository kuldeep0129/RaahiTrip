using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Options
{
    public sealed class PasswordResetSettings
    {
        public const string SectionName = "PasswordReset";

        [Range(1, 15)] public int OtpExpiryMinutes { get; set; } = 5;
        [Range(10, 600)] public int ResendCooldownSeconds { get; set; } = 60;
        [Range(1, 20)] public int MaxOtpSendsPerSession { get; set; } = 5;
        [Range(1, 10)] public int MaxOtpVerifyAttempts { get; set; } = 5;
        [Range(10, 240)] public int SessionMinutes { get; set; } = 30;
        [Range(5, 60)] public int ResetTokenMinutes { get; set; } = 10;
    }
}
