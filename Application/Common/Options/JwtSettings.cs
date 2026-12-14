using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Options
{

    public sealed class JwtSettings
    {
        public const string SectionName = "Jwt";

        [Required] public string Key { get; set; } = string.Empty;
        [Required] public string Issuer { get; set; } = string.Empty;
        [Required] public string Audience { get; set; } = string.Empty;

        [Range(1, 60)] public int AccessTokenMinutes { get; set; } = 15;
        [Range(1, 90)] public int RefreshTokenDays { get; set; } = 7;
        [Range(1, 365)] public int RefreshTokenAbsoluteDays { get; set; } = 30;

        public byte[] GetSigningKeyBytes() => SecretKeyParser.ParseBase64Key(Key, "Jwt:Key");
    }
}
