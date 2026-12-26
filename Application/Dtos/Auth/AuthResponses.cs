using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Application.Dtos.Auth
{
    public sealed class OtpSentResponse
    {
        public string Message { get; init; } = string.Empty;
        public int ResendAfterSeconds { get; init; }
        public int OtpExpiresInSeconds { get; init; }
    }

    public sealed class RegistrationTokenResponse
    {
        public string RegistrationToken { get; init; } = string.Empty;
        public int ExpiresInSeconds { get; init; }
        public string Email { get; init; } = string.Empty;
        public string Provider { get; init; } = string.Empty;
        public bool RequiresPassword { get; init; }
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public string? ProfileImageUrl { get; init; }
    }

    public sealed class UserSummaryDto
    {
        public string Id { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public string? DisplayName { get; init; }
        public string? ProfileImageUrl { get; init; }
        public IReadOnlyList<string> Roles { get; init; } = Array.Empty<string>();
    }
    public sealed class PropetyOwnerSummaryDto
    {
        public string Id { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string? VendorName { get; init; }
        public string? DisplayName { get; init; }
        public string? ProfileImageUrl { get; init; }
        public IReadOnlyList<string> Roles { get; init; } = Array.Empty<string>();
    }

    public sealed class AuthResponse
    {
        public string TokenType { get; init; } = "Bearer";
        public string AccessToken { get; init; } = string.Empty;
        public DateTime AccessTokenExpiresAtUtc { get; init; }

        // Service layer fills it; the controller moves it into an HttpOnly cookie and sets it to null.
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? RefreshToken { get; set; }

        public DateTime RefreshTokenExpiresAtUtc { get; init; }
        public UserSummaryDto User { get; init; } = new();
    }
    public sealed class AuthVendorResponse
    {
        public string TokenType { get; init; } = "Bearer";
        public string AccessToken { get; init; } = string.Empty;
        public DateTime AccessTokenExpiresAtUtc { get; init; }

        // Service layer fills it; the controller moves it into an HttpOnly cookie and sets it to null.
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? RefreshToken { get; set; }

        public DateTime RefreshTokenExpiresAtUtc { get; init; }
        public PropetyOwnerSummaryDto  User { get; init; } = new();
    }
}
