using Application.Common.Exceptions;
using Application.Common.Model;
using Application.Common.Options;
using Application.Common.SystemMessage;
using Application.Dtos.Auth;
using Application.Interface.Services;
using Domain.Common.Constants;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.Authentication;
using Domain.Entity.Model.User;
using Domain.Entity.Model.Vendor;
using Infrastructure.Persistence;
using Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Numerics;

namespace Infrastructure.Auth;

public sealed class RegistrationService : IRegistrationService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IExternalAuthValidator _external;
    private readonly IAppEmailSender _email;
    private readonly ITokenService _tokens;
    private readonly OtpHasher _otpHasher;
    private readonly RegistrationSettings _settings;
    private readonly TimeProvider _time;
    private readonly ILogger<RegistrationService> _logger;

    public RegistrationService(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        IExternalAuthValidator external,
        IAppEmailSender email,
        ITokenService tokens,
        OtpHasher otpHasher,
        IOptions<RegistrationSettings> settings,
        TimeProvider time,
        ILogger<RegistrationService> logger)
    {
        _db = db;
        _userManager = userManager;
        _external = external;
        _email = email;
        _tokens = tokens;
        _otpHasher = otpHasher;
        _settings = settings.Value;
        _time = time;
        _logger = logger;
    }

    // ===================== STEP 1a: email + OTP

    public async Task<OtpSentResponse> StartWithEmailAsync(StartEmailRegistrationRequest request, ClientInfo client, CancellationToken ct)
    {
        var email = NormalizeEmail(request.Email);
        var normalized = email.ToUpperInvariant();
        var now = Now();

        var response = new OtpSentResponse
        {
            Message = AppMessages.OtpSentGeneric,
            ResendAfterSeconds = _settings.ResendCooldownSeconds,
            OtpExpiresInSeconds = _settings.OtpExpiryMinutes * 60
        };

        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            throw new ConflictException(AppMessages.EmailAlreadyExists);
            //  await _email.SendAccountAlreadyExistsAsync(email, ct);
            //  return response;
        }

        var session = await _db.RegistrationSessions
            .Where(x => x.NormalizedEmail == normalized
                        && x.Provider == RegistrationProvider.Email
                        && !x.IsEmailVerified
                        && x.CompletedAtUtc == null
                        && x.ExpiresAtUtc > now)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(ct);

        if (session is null)
        {
            session = new RegistrationSession
            {
                Id = Guid.NewGuid(),
                Email = email,
                NormalizedEmail = normalized,
                Provider = RegistrationProvider.Email,
                CreatedAtUtc = now,
                ExpiresAtUtc = now.AddMinutes(_settings.SessionMinutes),
                CreatedByIp = client.IpAddress
            };
            _db.RegistrationSessions.Add(session);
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

        await _db.SaveChangesAsync(ct);
        await _email.SendOtpAsync(email, otp, _settings.OtpExpiryMinutes, ct);

        return response;
    }

    // ===================== STEP 1b: Google / Facebook

    public async Task<RegistrationTokenResponse> StartWithExternalAsync(StartExternalRegistrationRequest request, ClientInfo client, CancellationToken ct)
    {
        var info = await _external.ValidateAsync(request.Provider, request.Token, ct);
        var email = NormalizeEmail(info.Email);
        var loginProvider = request.Provider.ToString();

        if (await _userManager.FindByLoginAsync(loginProvider, info.ProviderUserId) is not null
            || await _userManager.FindByEmailAsync(email) is not null)
        {
            throw new ConflictException(AppMessages.EmailAlreadyExists);
        }

        var now = Now();
        var rawToken = TokenCrypto.GenerateToken();
        var provider = request.Provider == ExternalProvider.Google ? RegistrationProvider.Google : RegistrationProvider.Facebook;

        var session = new RegistrationSession
        {
            Id = Guid.NewGuid(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            Provider = provider,
            ProviderUserId = info.ProviderUserId,
            FirstName = Truncate(info.FirstName, 100),
            LastName = Truncate(info.LastName, 100),
            ProfileImageUrl = SafeHttpsUrl(info.PictureUrl),
            IsEmailVerified = true,
            VerifiedAtUtc = now,
            RegistrationTokenHash = TokenCrypto.Sha256(rawToken),
            RegistrationTokenExpiresAtUtc = now.AddMinutes(_settings.RegistrationTokenMinutes),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddMinutes(_settings.SessionMinutes),
            CreatedByIp = client.IpAddress
        };

        _db.RegistrationSessions.Add(session);
        await _db.SaveChangesAsync(ct);

        return BuildTokenResponse(session, rawToken, requiresPassword: false);
    }

    // ===================== STEP 2: verify OTP

    public async Task<RegistrationTokenResponse> VerifyOtpAsync(VerifyOtpRequest request, ClientInfo client, CancellationToken ct)
    {
        var email = NormalizeEmail(request.Email);
        var normalized = email.ToUpperInvariant();
        var now = Now();

        var session = await _db.RegistrationSessions
            .AsNoTracking()
            .Where(x => x.NormalizedEmail == normalized
                        && x.Provider == RegistrationProvider.Email
                        && !x.IsEmailVerified
                        && x.CompletedAtUtc == null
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

        var maxAttempts = _settings.MaxOtpVerifyAttempts;
        var reserved = await _db.RegistrationSessions
            .Where(x => x.Id == session.Id && x.OtpFailedAttempts < maxAttempts)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.OtpFailedAttempts, x => x.OtpFailedAttempts + 1), ct);

        if (reserved == 0)
            throw new AppException(AppMessages.InvalidOrExpiredOtp, 400);

        var submittedHash = _otpHasher.HashOtp(session.Id, request.Otp);
        if (!OtpHasher.FixedTimeEquals(session.OtpHash, submittedHash))
        {
            _logger.LogWarning("Wrong registration OTP. Session: {Session}, Ip: {Ip}", session.Id, client.IpAddress);
            throw new AppException(AppMessages.InvalidOrExpiredOtp, 400);
        }

        var rawToken = TokenCrypto.GenerateToken();
        var tokenHash = TokenCrypto.Sha256(rawToken);
        var tokenExpiry = now.AddMinutes(_settings.RegistrationTokenMinutes);
        if (tokenExpiry > session.ExpiresAtUtc) tokenExpiry = session.ExpiresAtUtc;
        var currentOtpHash = session.OtpHash;

        var verified = await _db.RegistrationSessions
            .Where(x => x.Id == session.Id && !x.IsEmailVerified && x.OtpHash == currentOtpHash)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.IsEmailVerified, true)
                .SetProperty(x => x.VerifiedAtUtc, (DateTime?)now)
                .SetProperty(x => x.RegistrationTokenHash, tokenHash)
                .SetProperty(x => x.RegistrationTokenExpiresAtUtc, (DateTime?)tokenExpiry)
                .SetProperty(x => x.OtpHash, (string?)null)
                .SetProperty(x => x.OtpExpiresAtUtc, (DateTime?)null), ct);

        if (verified == 0)
            throw new AppException(AppMessages.InvalidOrExpiredOtp, 400);

        return new RegistrationTokenResponse
        {
            RegistrationToken = rawToken,
            ExpiresInSeconds = (int)(tokenExpiry - now).TotalSeconds,
            Email = session.Email,
            Provider = RegistrationProvider.Email.ToString(),
            RequiresPassword = true
        };
    }

    // ===================== STEP 3: complete

    public async Task<AuthResponse> CompleteAsync(CompleteRegistrationRequest request, ClientInfo client, CancellationToken ct)
    {
        if (!request.AcceptTerms)
            throw new AppException(AppMessages.TermsNotAccepted, 400);

        var now = Now();
        var tokenHash = TokenCrypto.Sha256(request.RegistrationToken);

        var session = await _db.RegistrationSessions
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.RegistrationTokenHash == tokenHash, ct);

        if (session is null
            || !session.IsEmailVerified
            || session.CompletedAtUtc is not null
            || session.RegistrationTokenExpiresAtUtc is null
            || session.RegistrationTokenExpiresAtUtc <= now
            || session.ExpiresAtUtc <= now)
        {
            throw new AppException(AppMessages.InvalidRegistrationToken, 400);
        }

        var isEmailRegistration = session.Provider == RegistrationProvider.Email;
        if (isEmailRegistration)
        {
            if (string.IsNullOrEmpty(request.Password))
                throw new AppException(AppMessages.PasswordRequired, 400);
            if (!string.Equals(request.Password, request.ConfirmPassword, StringComparison.Ordinal))
                throw new AppException(AppMessages.PasswordMismatch, 400);
        }
        else if (!string.IsNullOrEmpty(request.Password))
        {
            throw new AppException(AppMessages.PasswordNotAllowedForSocial, 400);
        }

        if (request.DateOfBirth is { } dob)
        {
            var today = DateOnly.FromDateTime(now);
            if (dob > today || dob < today.AddYears(-120))
                throw new AppException(AppMessages.InvalidDateOfBirth, 400);
        }

        ApplicationUser user;
        UserDetails details;
        IList<string> roles;

        await using (var tx = await _db.Database.BeginTransactionAsync(ct))
        {
            var claimed = await _db.RegistrationSessions
                .Where(x => x.Id == session.Id && x.CompletedAtUtc == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.CompletedAtUtc, (DateTime?)now)
                    .SetProperty(x => x.RegistrationTokenHash, (string?)null), ct);

            if (claimed == 0)
                throw new ConflictException(AppMessages.RegistrationAlreadyCompleted);

            user = new ApplicationUser
            {
                UserName = session.Email,
                Email = session.Email,
                EmailConfirmed = true,
                PhoneNumber = request.PhoneNumber,
                IsActive = true,
                CreatedAtUtc = now
            };

            var createResult = isEmailRegistration
                ? await _userManager.CreateAsync(user, request.Password!)
                : await _userManager.CreateAsync(user);
            ThrowIfFailed(createResult, "User creation");

            ThrowIfFailed(await _userManager.AddToRoleAsync(user, AppRoles.Customer), "Role assignment");

            if (!isEmailRegistration)
            {
                var loginInfo = new UserLoginInfo(session.Provider.ToString(), session.ProviderUserId!, session.Provider.ToString());
                ThrowIfFailed(await _userManager.AddLoginAsync(user, loginInfo), "Linking social login");
            }

            var firstName = request.FirstName.Trim();
            var lastName = request.LastName.Trim();

            details = new UserDetails
            {
                UserId = user.Id,
                FirstName = firstName,
                LastName = lastName,
                DisplayName = $"{firstName} {lastName}",
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender ?? Gender.NotSpecified,
                ProfileImageUrl = session.ProfileImageUrl,
                PreferredLanguage = request.PreferredLanguage ?? "en",
                CountryCode = request.CountryCode?.ToUpperInvariant(),
                RegistrationSource = session.Provider,
                TermsAcceptedAtUtc = now,
                IsActive = true
            };
            var userAddress = new UserAddresses
            {
                UserId = user.Id,
                IsActive = true,
                CreateAt = DateTime.UtcNow,
            };
            _db.UserDetails.Add(details);
            _db.UserAddresses.Add(userAddress);
            await _db.SaveChangesAsync(ct);

            await tx.CommitAsync(ct);
            roles = new List<string> { AppRoles.Customer };
        }

        _logger.LogInformation("User registered. UserId: {UserId}, Source: {Source}", user.Id, session.Provider);

        var tokens = await _tokens.IssueTokensAsync(user, roles, client, ct);
        return AuthMapper.ToAuthResponse(tokens, AuthMapper.ToSummary(user, details, roles));
    }

    // ===================== helpers

    private DateTime Now() => _time.GetUtcNow().UtcDateTime;

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private RegistrationTokenResponse BuildTokenResponse(RegistrationSession session, string rawToken, bool requiresPassword) => new()
    {
        RegistrationToken = rawToken,
        ExpiresInSeconds = _settings.RegistrationTokenMinutes * 60,
        Email = session.Email,
        Provider = session.Provider.ToString(),
        RequiresPassword = requiresPassword,
        FirstName = session.FirstName,
        LastName = session.LastName,
        ProfileImageUrl = session.ProfileImageUrl
    };

    private static void ThrowIfFailed(IdentityResult result, string step)
    {
        if (result.Succeeded) return;

        if (result.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName"))
            throw new ConflictException(AppMessages.EmailAlreadyExists);

        var passwordErrors = result.Errors.Where(e => e.Code.StartsWith("Password", StringComparison.Ordinal)).ToList();
        if (passwordErrors.Count > 0)
            throw new AppException(string.Join(" ", passwordErrors.Select(e => e.Description)), 400);

        throw new InvalidOperationException($"{step} failed: " + string.Join(", ", result.Errors.Select(e => e.Code)));
    }

    private static string? Truncate(string? value, int max) =>
        string.IsNullOrWhiteSpace(value) ? null : (value.Length <= max ? value.Trim() : value[..max].Trim());

    private static string? SafeHttpsUrl(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps && url!.Length <= 2048 ? url : null;

    public async Task<AuthVendorResponse> CompletePropertyOwnerAsync(CompleteRegistrationPropertyOwnerRequest request, ClientInfo client, CancellationToken ct)
    {
        // 1. Terms validation
        if (!request.AcceptTerms)
            throw new AppException(AppMessages.TermsNotAccepted, 400);

        // 2. Basic validation
        if (request.BusinesType is null ||
            !Enum.IsDefined(typeof(VendorBusinessType), request.BusinesType.Value))
        {
            throw new AppException("Invalid business type.", 400);
        }

        if (string.IsNullOrWhiteSpace(request.VendorName))
            throw new AppException("Business name is required.", 400);


        var now = Now();

        // 3. Validate registration token
        var tokenHash = TokenCrypto.Sha256(request.RegistrationToken);

        var session = await _db.RegistrationSessions.AsNoTracking().SingleOrDefaultAsync(x => x.RegistrationTokenHash == tokenHash, ct);

        if (session is null || !session.IsEmailVerified || session.CompletedAtUtc is not null || session.RegistrationTokenExpiresAtUtc is null || session.RegistrationTokenExpiresAtUtc <= now || session.ExpiresAtUtc <= now)
        {
            throw new AppException(AppMessages.InvalidRegistrationToken, 400);
        }

        // 4. Password validation
        var isEmailRegistration = session.Provider == RegistrationProvider.Email;

        if (isEmailRegistration)
        {
            if (string.IsNullOrWhiteSpace(request.Password))
                throw new AppException(AppMessages.PasswordRequired, 400);

            if (!string.Equals(request.Password, request.ConfirmPassword, StringComparison.Ordinal))
            {
                throw new AppException(AppMessages.PasswordMismatch, 400);
            }
        }
        else if (!string.IsNullOrEmpty(request.Password))
        {
            throw new AppException(AppMessages.PasswordNotAllowedForSocial, 400);
        }

        // 5. Date of birth validation
        if (request.DateOfBirth is { } dob)
        {
            var today = DateOnly.FromDateTime(now);

            if (dob > today || dob < today.AddYears(-120))
            {
                throw new AppException(AppMessages.InvalidDateOfBirth, 400);
            }
        }

        ApplicationUser user;
        Vendors? vendor;

        var roles = new List<string>
    {
        AppRoles.PropertyOwner
    };

        // 6. Database transaction
        await using (var tx = await _db.Database.BeginTransactionAsync(ct))
        {
            // Atomically claim registration token.
            // Prevents concurrent/repeated completion.
            var claimed = await _db.RegistrationSessions
                .Where(x =>
                    x.Id == session.Id &&
                    x.CompletedAtUtc == null &&
                    x.RegistrationTokenHash == tokenHash &&
                    x.RegistrationTokenExpiresAtUtc > now &&
                    x.ExpiresAtUtc > now)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(
                        x => x.CompletedAtUtc,
                        (DateTime?)now)
                    .SetProperty(
                        x => x.RegistrationTokenHash,
                        (string?)null),
                    ct);

            if (claimed == 0)
            {
                throw new ConflictException(
                    AppMessages.RegistrationAlreadyCompleted);
            }

            // 7. Create Identity User
            user = new ApplicationUser
            {
                UserName = session.Email,
                Email = session.Email,
                EmailConfirmed = true,
                PhoneNumber = request.PhoneNumber,
                IsActive = true,
                CreatedAtUtc = now
            };

            var createResult = isEmailRegistration
                ? await _userManager.CreateAsync(
                    user, request.Password!)
                : await _userManager.CreateAsync(user);

            ThrowIfFailed(createResult, "User creation");

            // 8. Assign PropertyOwner role
            var roleResult = await _userManager.AddToRoleAsync(
                user,
                AppRoles.PropertyOwner);

            ThrowIfFailed(roleResult, "PropertyOwner role assignment");

            // 9. Link Google / Facebook login
            if (!isEmailRegistration)
            {
                if (string.IsNullOrWhiteSpace(session.ProviderUserId))
                    throw new AppException(
                        AppMessages.InvalidRegistrationToken, 400);

                var loginInfo = new UserLoginInfo(
                    session.Provider.ToString(),
                    session.ProviderUserId,
                    session.Provider.ToString());

                var loginResult = await _userManager.AddLoginAsync(
                    user, loginInfo);

                ThrowIfFailed(loginResult, "Social login linking");
            }

            

            // 11. Create Vendor profile
             vendor = new Vendors
            {
                userId = user.Id,

                VendorName = request.VendorName.Trim(),

                BusinessType = request.BusinesType.Value.ToString(),

                MobileNo = request.PhoneNumber,

                DateOfBirth = request.DateOfBirth?
                    .ToDateTime(TimeOnly.MinValue),

                Gender = request.Gender ?? Gender.NotSpecified,

                CountryCode =
                    request.CountryCode?.ToUpperInvariant() ?? "IN",

                PreferredLanguage =
                    request.PreferredLanguage ?? "en",

                AcceptTerms = true,

                // Admin approval required
                ApprovalStatus = ApprovalStatusType.Accept.ToString(),

                IsActive = true,
                CreateBy = user.Id
            };
            var vendorDocument = new VendorDocuments
            {
                UserId = user.Id,
                VerificationStatus = ApprovalStatusType.Pending.ToString(),
                IsActive = true,
                CreateAt = DateTime.UtcNow,
            };
            var vendorCommision = new VendorCommissionSettings
            {
                UserId = user.Id,
                IsActive = true,
                CreateAt = DateTime.UtcNow,
            };
            var bankAccountDetails = new VendorBankAccounts
            {
                UserId = user.Id,
                IsActive = true,
                IsVerified = false,
                CreateAt = DateTime.UtcNow,
            };
            _db.Vendors.Add(vendor);
            _db.VendorBankAccounts.Add(bankAccountDetails);
            _db.VendorCommissionSettings.Add(vendorCommision);
            _db.VendorDocuments.Add(vendorDocument);

            // 12. Save all changes
            await _db.SaveChangesAsync(ct);

            // 13. Commit
            await tx.CommitAsync(ct);
        }

        _logger.LogInformation(
            "PropertyOwner registered. UserId: {UserId}, Source: {Source}",
            user.Id,
            session.Provider);

        // 14. Issue JWT and refresh token
        var tokens = await _tokens.IssueTokensAsync(
            user,
            roles,
            client,
            ct);

        return AuthMapper.ToAuthPropertyOwnerResponse( tokens, AuthMapper.ToOwnerSummary(user, vendor, roles));
    }
}