using Application.Common.Model;
using Application.Dtos.Auth;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Idnetity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services
{
    public interface IRegistrationService
    {
        Task<OtpSentResponse> StartWithEmailAsync(StartEmailRegistrationRequest request, ClientInfo client, CancellationToken ct);
        Task<RegistrationTokenResponse> StartWithExternalAsync(StartExternalRegistrationRequest request, ClientInfo client, CancellationToken ct);
        Task<RegistrationTokenResponse> VerifyOtpAsync(VerifyOtpRequest request, ClientInfo client, CancellationToken ct);
        Task<AuthResponse> CompleteAsync(CompleteRegistrationRequest request, ClientInfo client, CancellationToken ct);

        //for property owner
        Task<AuthVendorResponse> CompletePropertyOwnerAsync(CompleteRegistrationPropertyOwnerRequest request, ClientInfo client, CancellationToken ct);

    }

    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request, ClientInfo client, CancellationToken ct);
        Task<AuthResponse> LoginExternalAsync(ExternalLoginRequest request, ClientInfo client, CancellationToken ct);
        Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, ClientInfo client, CancellationToken ct);
        Task LogoutAsync(LogoutRequest request, ClientInfo client, CancellationToken ct);
        Task LogoutAllAsync(string userId, ClientInfo client, CancellationToken ct);
        Task<UserSummaryDto> GetCurrentUserAsync(string userId, CancellationToken ct);
    }

    public interface ITokenService
    {
        Task<TokenPair> IssueTokensAsync(ApplicationUser user, IList<string> roles, ClientInfo client, CancellationToken ct);
        Task<RefreshResult> RotateAsync(string rawRefreshToken, ClientInfo client, CancellationToken ct);
        Task RevokeAsync(string rawRefreshToken, ClientInfo client, CancellationToken ct);
        Task RevokeAllForUserAsync(string userId, string reason, ClientInfo client, CancellationToken ct);
    }

    public interface IExternalTokenValidator
    {
        ExternalProvider Provider { get; }
        Task<ExternalUserInfo> ValidateAsync(string token, CancellationToken ct);
    }

    public interface IExternalAuthValidator
    {
        Task<ExternalUserInfo> ValidateAsync(ExternalProvider provider, string token, CancellationToken ct);
    }

    public interface IAppEmailSender
    {
        Task SendOtpAsync(string toEmail, string otp, int expiryMinutes, CancellationToken ct);
        Task SendAccountAlreadyExistsAsync(string toEmail, CancellationToken ct);
        // ---------------- forgot / change password ----------------

        /// <summary>6-digit code for "forgot password".</summary>
        Task SendPasswordResetOtpAsync(string toEmail, string otp, int expiryMinutes, CancellationToken ct);

        /// <summary>Forgot-password asked for a Google/Facebook-only account (it has no password).</summary>
        Task SendPasswordResetNotAvailableAsync(string toEmail, CancellationToken ct);

        /// <summary>Security notice after a password reset or change.</summary>
        Task SendPasswordChangedAsync(string toEmail, CancellationToken ct);
    }
}
