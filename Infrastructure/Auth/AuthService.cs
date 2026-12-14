using Application.Common.Exceptions;
using Application.Common.Model;
using Application.Common.SystemMessage;
using Application.Dtos.Auth;
using Application.Interface.Services;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.User;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Auth;

public sealed class AuthService : IAuthService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokens;
    private readonly IExternalAuthValidator _external;
    private readonly TimeProvider _time;

    public AuthService(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        ITokenService tokens,
        IExternalAuthValidator external,
        TimeProvider time)
    {
        _db = db;
        _userManager = userManager;
        _tokens = tokens;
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
        var info = await _external.ValidateAsync(request.Provider, request.Token, ct);

        var user = await _userManager.FindByLoginAsync(request.Provider.ToString(), info.ProviderUserId);
        if (user is null)
        {
            if (await _userManager.FindByEmailAsync(info.Email) is not null)
                throw new ConflictException(AppMessages.ExternalEmailUsesPassword);

            throw new NotFoundException(AppMessages.ExternalNotRegistered);
        }

        if (await _userManager.IsLockedOutAsync(user))
            throw new AppException(AppMessages.AccountLocked, 423);

        EnsureUsable(user);
        return await SignInAsync(user, client, ct);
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