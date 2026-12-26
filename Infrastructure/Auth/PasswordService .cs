using Application.Common.Exceptions;
using Application.Common.Model;
using Application.Common.Options;
using Application.Common.SystemMessage;
using Application.Dtos.Auth;
using Application.Interface.Services;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.Authentication;
using Infrastructure.Persistence;
using Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Auth
{
    public class PasswordService : IPasswordService
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokens;
        private readonly IAppEmailSender _email;
        private readonly OtpHasher _otpHasher;
        private readonly PasswordResetSettings _settings;
        private readonly TimeProvider _time;
        private readonly ILogger<PasswordService> _logger;

        public PasswordService(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager,
            ITokenService tokens,
            IAppEmailSender email,
            OtpHasher otpHasher,
            IOptions<PasswordResetSettings> settings,
            TimeProvider time,
            ILogger<PasswordService> logger)
        {
            _db = db;
            _userManager = userManager;
            _tokens = tokens;
            _email = email;
            _otpHasher = otpHasher;
            _settings = settings.Value;
            _time = time;
            _logger = logger;
        }

        // =====================================================================
        // STEP 1 - FORGOT PASSWORD  (email -> OTP mail)
        // =====================================================================

        public async Task<OtpSentResponse> ForgotPasswordAsync(ForgotPasswordRequest request, ClientInfo client, CancellationToken ct)
        {
            var email = NormalizeEmail(request.Email);
            var now = Now();

            // Same response whether the account exists or not -> attacker cannot discover registered emails.
            var response = new OtpSentResponse
            {
                Message = AppMessages.PasswordResetOtpSentGeneric,
                ResendAfterSeconds = _settings.ResendCooldownSeconds,
                OtpExpiresInSeconds = _settings.OtpExpiryMinutes * 60
            };

            var user = await _userManager.FindByEmailAsync(email);
            if (user is null || !user.IsActive)
                return response;

            // Google/Facebook-only account: there is no password to reset. Tell the owner what to do instead.
            if (!await _userManager.HasPasswordAsync(user))
            {
                await _email.SendPasswordResetNotAvailableAsync(email, ct);
                return response;
            }

            var session = await _db.PasswordResetSessions
                .Where(x => x.UserId == user.Id
                            && x.CompletedAtUtc == null
                            && x.ExpiresAtUtc > now)
                .OrderByDescending(x => x.CreatedAtUtc)
                .FirstOrDefaultAsync(ct);

            if (session is null)
            {
                session = new PasswordResetSession
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Email = email,
                    CreatedAtUtc = now,
                    ExpiresAtUtc = now.AddMinutes(_settings.SessionMinutes),
                    CreatedByIp = client.IpAddress
                };
                _db.PasswordResetSessions.Add(session);
            }
            else
            {
                if (session.LastOtpSentAtUtc is { } last && (now - last).TotalSeconds < _settings.ResendCooldownSeconds)
                    return response;

                if (session.OtpSentCount >= _settings.MaxOtpSendsPerSession)
                    return response;
            }

            var otp = TokenCrypto.GenerateOtp();
            session.OtpHash = _otpHasher.HashOtp(session.Id, otp);
            session.OtpExpiresAtUtc = now.AddMinutes(_settings.OtpExpiryMinutes);
            session.OtpFailedAttempts = 0;
            session.OtpSentCount++;
            session.LastOtpSentAtUtc = now;

            // A fresh OTP invalidates any reset token issued earlier for this session.
            session.VerifiedAtUtc = null;
            session.ResetTokenHash = null;
            session.ResetTokenExpiresAtUtc = null;

            await _db.SaveChangesAsync(ct);
            await _email.SendPasswordResetOtpAsync(email, otp, _settings.OtpExpiryMinutes, ct);

            return response;
        }

        // =====================================================================
        // STEP 2 - VERIFY OTP  (OTP -> reset token)
        // =====================================================================

        public async Task<ResetTokenResponse> VerifyResetOtpAsync(VerifyResetOtpRequest request, ClientInfo client, CancellationToken ct)
        {
            var email = NormalizeEmail(request.Email);
            var now = Now();

            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                throw new AppException(AppMessages.InvalidOrExpiredOtp, 400);

            var session = await _db.PasswordResetSessions
                .AsNoTracking()
                .Where(x => x.UserId == user.Id
                            && x.CompletedAtUtc == null
                            && x.VerifiedAtUtc == null
                            && x.ExpiresAtUtc > now)
                .OrderByDescending(x => x.CreatedAtUtc)
                .FirstOrDefaultAsync(ct);

            if (session is null
                || session.OtpHash is null
                || session.OtpExpiresAtUtc is null
                || session.OtpExpiresAtUtc <= now)
            {
                throw new AppException(AppMessages.InvalidOrExpiredOtp, 400);
            }

            // Reserve one attempt atomically (stops parallel brute-force requests).
            var maxAttempts = _settings.MaxOtpVerifyAttempts;
            var reserved = await _db.PasswordResetSessions
                .Where(x => x.Id == session.Id && x.OtpFailedAttempts < maxAttempts)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.OtpFailedAttempts, x => x.OtpFailedAttempts + 1), ct);

            if (reserved == 0)
                throw new AppException(AppMessages.InvalidOrExpiredOtp, 400);

            var submittedHash = _otpHasher.HashOtp(session.Id, request.Otp);
            if (!OtpHasher.FixedTimeEquals(session.OtpHash, submittedHash))
            {
                _logger.LogWarning("Wrong password-reset OTP. Session: {Session}, Ip: {Ip}", session.Id, client.IpAddress);
                throw new AppException(AppMessages.InvalidOrExpiredOtp, 400);
            }

            var rawToken = TokenCrypto.GenerateToken();
            var tokenHash = TokenCrypto.Sha256(rawToken);
            var tokenExpiry = now.AddMinutes(_settings.ResetTokenMinutes);
            if (tokenExpiry > session.ExpiresAtUtc) tokenExpiry = session.ExpiresAtUtc;
            var currentOtpHash = session.OtpHash;

            var verified = await _db.PasswordResetSessions
                .Where(x => x.Id == session.Id && x.VerifiedAtUtc == null && x.OtpHash == currentOtpHash)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.VerifiedAtUtc, (DateTime?)now)
                    .SetProperty(x => x.ResetTokenHash, tokenHash)
                    .SetProperty(x => x.ResetTokenExpiresAtUtc, (DateTime?)tokenExpiry)
                    .SetProperty(x => x.OtpHash, (string?)null)
                    .SetProperty(x => x.OtpExpiresAtUtc, (DateTime?)null), ct);

            if (verified == 0)
                throw new AppException(AppMessages.InvalidOrExpiredOtp, 400);

            return new ResetTokenResponse
            {
                ResetToken = rawToken,
                ExpiresInSeconds = (int)(tokenExpiry - now).TotalSeconds
            };
        }

        // =====================================================================
        // STEP 3 - RESET PASSWORD  (reset token + new password)
        // =====================================================================

        public async Task<MessageResponse> ResetPasswordAsync(ResetPasswordRequest request, ClientInfo client, CancellationToken ct)
        {
            if (!string.Equals(request.NewPassword, request.ConfirmPassword, StringComparison.Ordinal))
                throw new AppException(AppMessages.PasswordMismatch, 400);

            var now = Now();
            var tokenHash = TokenCrypto.Sha256(request.ResetToken);

            var session = await _db.PasswordResetSessions
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.ResetTokenHash == tokenHash, ct);

            if (session is null
                || session.CompletedAtUtc is not null
                || session.VerifiedAtUtc is null
                || session.ResetTokenExpiresAtUtc is null
                || session.ResetTokenExpiresAtUtc <= now
                || session.ExpiresAtUtc <= now)
            {
                throw new AppException(AppMessages.InvalidResetToken, 400);
            }

            var user = await _userManager.FindByIdAsync(session.UserId);
            if (user is null || !user.IsActive)
                throw new AppException(AppMessages.InvalidResetToken, 400);

            // Check the password policy BEFORE burning the single-use token,
            // so a "too weak" password lets the user simply try again.
            await EnsurePasswordIsValidAsync(user, request.NewPassword);

            // Atomically claim the token (single use, safe against double-submit).
            var claimed = await _db.PasswordResetSessions
                .Where(x => x.Id == session.Id && x.CompletedAtUtc == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.CompletedAtUtc, (DateTime?)now)
                    .SetProperty(x => x.ResetTokenHash, (string?)null), ct);

            if (claimed == 0)
                throw new AppException(AppMessages.InvalidResetToken, 400);

            var identityToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            ThrowIfPasswordFailed(await _userManager.ResetPasswordAsync(user, identityToken, request.NewPassword));

            // Unlock the account if it was locked by failed attempts.
            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);

            // Kick every device out + cancel any other pending reset sessions.
            await _tokens.RevokeAllForUserAsync(user.Id, RevokeReasons.PasswordReset, client, ct);
            await _db.PasswordResetSessions
                .Where(x => x.UserId == user.Id && x.CompletedAtUtc == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.CompletedAtUtc, (DateTime?)now)
                    .SetProperty(x => x.ResetTokenHash, (string?)null)
                    .SetProperty(x => x.OtpHash, (string?)null), ct);

            _logger.LogInformation("Password reset completed. UserId: {UserId}, Ip: {Ip}", user.Id, client.IpAddress);

            await NotifyPasswordChangedAsync(user, ct);

            return new MessageResponse { Message = AppMessages.PasswordResetSuccess };
        }

        // =====================================================================
        // CHANGE PASSWORD  (logged-in user)
        // =====================================================================

        public async Task<AuthResponse> ChangePasswordAsync(string userId, ChangePasswordRequest request, ClientInfo client, CancellationToken ct)
        {
            if (!string.Equals(request.NewPassword, request.ConfirmPassword, StringComparison.Ordinal))
                throw new AppException(AppMessages.PasswordMismatch, 400);

            if (string.Equals(request.CurrentPassword, request.NewPassword, StringComparison.Ordinal))
                throw new AppException(AppMessages.NewPasswordSameAsCurrent, 400);

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null || !user.IsActive)
                throw new UnauthorizedException(AppMessages.Unauthorized);

            if (await _userManager.IsLockedOutAsync(user))
                throw new AppException(AppMessages.AccountLocked, 423);

            if (!await _userManager.HasPasswordAsync(user))
                throw new AppException(AppMessages.SocialAccountHasNoPassword, 400);

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                if (result.Errors.Any(e => e.Code == "PasswordMismatch"))
                {
                    // Wrong current password counts as a failed attempt (brute-force protection).
                    // NOTE: 400, not 401 - a 401 would make the frontend think the session expired.
                    await _userManager.AccessFailedAsync(user);
                    throw new AppException(AppMessages.CurrentPasswordIncorrect, 400);
                }

                ThrowIfPasswordFailed(result);
            }

            await _userManager.ResetAccessFailedCountAsync(user);

            // Log out every device, then give THIS device fresh tokens so the user stays signed in here.
            await _tokens.RevokeAllForUserAsync(user.Id, RevokeReasons.PasswordChanged, client, ct);

            var roles = await _userManager.GetRolesAsync(user);
            var details = await _db.UserDetails.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == user.Id, ct);
            var tokens = await _tokens.IssueTokensAsync(user, roles, client, ct);

            _logger.LogInformation("Password changed. UserId: {UserId}, Ip: {Ip}", user.Id, client.IpAddress);

            await NotifyPasswordChangedAsync(user, ct);

            return AuthMapper.ToAuthResponse(tokens, AuthMapper.ToSummary(user, details, roles));
        }

        // =====================================================================
        // helpers
        // =====================================================================

        private DateTime Now() => _time.GetUtcNow().UtcDateTime;

        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        /// <summary>Runs Identity's password rules without changing anything.</summary>
        private async Task EnsurePasswordIsValidAsync(ApplicationUser user, string password)
        {
            var errors = new List<string>();
            foreach (var validator in _userManager.PasswordValidators)
            {
                var result = await validator.ValidateAsync(_userManager, user, password);
                if (!result.Succeeded)
                    errors.AddRange(result.Errors.Select(e => e.Description));
            }

            if (errors.Count > 0)
                throw new AppException(string.Join(" ", errors), 400);
        }

        private static void ThrowIfPasswordFailed(IdentityResult result)
        {
            if (result.Succeeded) return;

            var passwordErrors = result.Errors
                .Where(e => e.Code.StartsWith("Password", StringComparison.Ordinal))
                .ToList();

            if (passwordErrors.Count > 0)
                throw new AppException(string.Join(" ", passwordErrors.Select(e => e.Description)), 400);

            throw new InvalidOperationException("Password update failed: " + string.Join(", ", result.Errors.Select(e => e.Code)));
        }

        /// <summary>The password is already changed at this point, so a mail failure must not fail the request.</summary>
        private async Task NotifyPasswordChangedAsync(ApplicationUser user, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(user.Email)) return;

            try
            {
                await _email.SendPasswordChangedAsync(user.Email, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Could not send 'password changed' email. UserId: {UserId}", user.Id);
            }
        }
    }
}
