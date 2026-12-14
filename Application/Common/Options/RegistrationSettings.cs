using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Options
{
    public sealed class RegistrationSettings
    {
        public const string SectionName = "Registration";

        [Required] public string Secret { get; set; } = string.Empty;

        [Range(1, 15)] public int OtpExpiryMinutes { get; set; } = 5;
        [Range(10, 600)] public int ResendCooldownSeconds { get; set; } = 60;
        [Range(1, 20)] public int MaxOtpSendsPerSession { get; set; } = 5;
        [Range(1, 10)] public int MaxOtpVerifyAttempts { get; set; } = 5;
        [Range(10, 1440)] public int SessionMinutes { get; set; } = 60;
        [Range(5, 60)] public int RegistrationTokenMinutes { get; set; } = 15;

        public byte[] GetSecretBytes() => SecretKeyParser.ParseBase64Key(Secret, "Registration:Secret");
    }
}
