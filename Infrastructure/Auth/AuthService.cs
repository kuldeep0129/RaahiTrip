using Application.Common.Exceptions;
using Application.Common.Model;
using Application.Common.SystemMessage;
using Application.Dtos.Auth;
using Application.Interface.Services;
using Domain.Common.Constants;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.User;
using Domain.Entity.Model.Vendor;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Infrastructure.Auth;

public sealed class AuthService : IAuthService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokens;
    private readonly IExternalAuthValidator _external;
    private readonly TimeProvider _time;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AuthService(RoleManager<IdentityRole> roleManager,  ApplicationDbContext db, UserManager<ApplicationUser> userManager,  ITokenService tokens, IExternalAuthValidator external, TimeProvider time)
    {
        _db = db;
        _userManager = userManager;
        _tokens = tokens;
        _roleManager = roleManager;
        _external = external;
        _time = time;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, ClientInfo client, CancellationToken ct)
    {
        var user = await _userManager.FindByEmailAsync(request.Email.Trim());

        if (user is null)
        {
            _userManager.PasswordHasher.HashPassword(new ApplicationUser(), request.Password);
            throw new UnauthorizedException(AppMessages.InvalidCredentials);
        }

        if (await _userManager.IsLockedOutAsync(user))
            throw new AppException(AppMessages.AccountLocked, 423);

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
        {
            await _userManager.AccessFailedAsync(user);
            throw new UnauthorizedException(AppMessages.InvalidCredentials);
        }

        await _userManager.ResetAccessFailedCountAsync(user);
        EnsureUsable(user);

        return await SignInAsync(user, client, ct);
    }

    public async Task<AuthResponse> LoginExternalAsync(ExternalLoginRequest request, ClientInfo client, CancellationToken ct)
    {
        var requestedRole = request.AccountType switch
        {
            AccountType.Customer => AppRoles.Customer,
            AccountType.PropertyOwner => AppRoles.PropertyOwner,
            _ => throw new AppException("Invalid account type.", 400)
        };

        var info = await _external.ValidateAsync(request.Provider, request.Token, ct);
        if (!info.EmailVerified)
            throw new UnauthorizedException("External email is not verified.");

        var provider = request.Provider.ToString();
        await using var transaction = await _db.Database.BeginTransactionAsync(ct);

        var user = await _userManager.FindByLoginAsync(provider, info.ProviderUserId);
        var isNewUser = user is null;

        if (user is null)
        {
            // Password wale account ko bina verify kiye link nahi karte
            if (await _userManager.FindByEmailAsync(info.Email) is not null)
                throw new ConflictException(AppMessages.ExternalEmailUsesPassword);

            user = new ApplicationUser
            {
                UserName = info.Email,
                Email = info.Email,
                EmailConfirmed = true,
                IsActive = true,
                CreatedAtUtc = _time.GetUtcNow().UtcDateTime
            };

            ThrowIfFailed(await _userManager.CreateAsync(user));
            ThrowIfFailed(await _userManager.AddLoginAsync(user, new UserLoginInfo(provider, info.ProviderUserId, provider)));
        }
        else
        {
            if (await _userManager.IsLockedOutAsync(user))
                throw new AppException(AppMessages.AccountLocked, 423);
            EnsureUsable(user);
        }

        var roles = await _userManager.GetRolesAsync(user);
        if (!roles.Contains(requestedRole))
        {
            // Sirf naya user, bina role wala, ya Customer -> Vendor upgrade
            var canAssign = roles.Count == 0 ||
                (requestedRole == AppRoles.PropertyOwner && roles.All(r => r == AppRoles.Customer));

            if (!canAssign)
                throw new ConflictException("This Google account is already registered with a different account type.");

            ThrowIfFailed(await _userManager.AddToRoleAsync(user, requestedRole));
        }

        var firstName = string.IsNullOrWhiteSpace(info.FirstName) ? info.Email.Split('@')[0] : info.FirstName.Trim();

        if (isNewUser || !await _db.UserDetails.AnyAsync(x => x.UserId == user.Id, ct))
        {
            var lastName = string.IsNullOrWhiteSpace(info.LastName) ? null : info.LastName.Trim();
            _db.UserDetails.Add(new UserDetails
            {
                UserId = user.Id,
                FirstName = firstName,
                LastName = lastName ?? firstName,
                DisplayName = lastName is null ? firstName : $"{firstName} {lastName}",
                ProfileImageUrl = info.PictureUrl,
                PreferredLanguage = "en",
                Gender = Gender.NotSpecified,
                RegistrationSource = request.Provider == ExternalProvider.Google
                    ? RegistrationProvider.Google
                    : RegistrationProvider.Facebook,
                CreateBy = user.Id
            });
        }

        if (!await _db.UserAddresses.AnyAsync(x => x.UserId == user.Id, ct))
            _db.UserAddresses.Add(new UserAddresses { UserId = user.Id });

        if (requestedRole == AppRoles.PropertyOwner)
            await EnsureVendorAsync(user.Id, firstName, ct);

        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return await SignInAsync(user, client, ct);
    }

    private async Task EnsureVendorAsync(string userId, string vendorName, CancellationToken ct)
    {
        if (!await _db.Vendors.AnyAsync(x => x.userId == userId, ct))
            _db.Vendors.Add(new Vendors
            {
                userId = userId,
                VendorName = vendorName,
                ApprovalStatus = ApprovalStatusType.Accept.ToString(),
                CreateBy = userId
            });

        if (!await _db.VendorDocuments.AnyAsync(x => x.UserId == userId, ct))
            _db.VendorDocuments.Add(new VendorDocuments
            {
                UserId = userId,
                VerificationStatus = ApprovalStatusType.Pending.ToString()
            });

        if (!await _db.VendorCommissionSettings.AnyAsync(x => x.UserId == userId, ct))
            _db.VendorCommissionSettings.Add(new VendorCommissionSettings { UserId = userId });

        if (!await _db.VendorBankAccounts.AnyAsync(x => x.UserId == userId, ct))
            _db.VendorBankAccounts.Add(new VendorBankAccounts { UserId = userId, IsVerified = false });
    }

    private static void ThrowIfFailed(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new ConflictException(string.Join(", ", result.Errors.Select(x => x.Description)));
    }
    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, ClientInfo client, CancellationToken ct)
    {
        var result = await _tokens.RotateAsync(request.RefreshToken, client, ct);
        var details = await GetDetailsAsync(result.User.Id, ct);
        return AuthMapper.ToAuthResponse(result.Tokens, AuthMapper.ToSummary(result.User, details, result.Roles));
    }

    public Task LogoutAsync(LogoutRequest request, ClientInfo client, CancellationToken ct) =>
        _tokens.RevokeAsync(request.RefreshToken, client, ct);

    public Task LogoutAllAsync(string userId, ClientInfo client, CancellationToken ct) =>
        _tokens.RevokeAllForUserAsync(userId, RevokeReasons.LoggedOutAll, client, ct);

    public async Task<UserSummaryDto> GetCurrentUserAsync(string userId, CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null || !user.IsActive)
            throw new UnauthorizedException(AppMessages.Unauthorized);

        var roles = await _userManager.GetRolesAsync(user);
        var details = await GetDetailsAsync(user.Id, ct);
        return AuthMapper.ToSummary(user, details, roles);
    }

    private async Task<AuthResponse> SignInAsync(ApplicationUser user, ClientInfo client, CancellationToken ct)
    {
        user.LastLoginAtUtc = _time.GetUtcNow().UtcDateTime;
        await _userManager.UpdateAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        var details = await GetDetailsAsync(user.Id, ct);
        var tokens = await _tokens.IssueTokensAsync(user, roles, client, ct);

        return AuthMapper.ToAuthResponse(tokens, AuthMapper.ToSummary(user, details, roles));
    }

    private static void EnsureUsable(ApplicationUser user)
    {
        if (!user.IsActive || !user.EmailConfirmed)
            throw new AppException(AppMessages.AccountDisabled, 403);
    }

    private Task<UserDetails?> GetDetailsAsync(string userId, CancellationToken ct) =>
        _db.UserDetails.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
}