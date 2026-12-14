using Application.Common.Exceptions;
using Application.Common.Model;
using Application.Common.Options;
using Application.Common.SystemMessage;
using Application.Interface.Services;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.Authentication;
using Infrastructure.Persistence;
using Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace Infrastructure.Auth;

public sealed class TokenService : ITokenService
{
    private const int RotationGraceSeconds = 10;

    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtSettings _jwt;
    private readonly SymmetricSecurityKey _signingKey;
    private readonly TimeProvider _time;
    private readonly ILogger<TokenService> _logger;
    private readonly JsonWebTokenHandler _handler = new();

    public TokenService(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        IOptions<JwtSettings> jwt,
        TimeProvider time,
        ILogger<TokenService> logger)
    {
        _db = db;
        _userManager = userManager;
        _jwt = jwt.Value;
        _time = time;
        _logger = logger;
        _signingKey = new SymmetricSecurityKey(_jwt.GetSigningKeyBytes());
    }

    public async Task<TokenPair> IssueTokensAsync(ApplicationUser user, IList<string> roles, ClientInfo client, CancellationToken ct)
    {
        var now = Now();
        var absoluteExpiry = now.AddDays(_jwt.RefreshTokenAbsoluteDays);
        var (rawRefresh, entity) = CreateRefreshToken(user.Id, Guid.NewGuid(), now, absoluteExpiry, client);

        _db.RefreshTokens.Add(entity);
        await _db.SaveChangesAsync(ct);

        var (access, accessExpiry) = CreateAccessToken(user, roles, now);
        return new TokenPair(access, accessExpiry, rawRefresh, entity.ExpiresAtUtc);
    }

    public async Task<RefreshResult> RotateAsync(string rawRefreshToken, ClientInfo client, CancellationToken ct)
    {
        var now = Now();
        var hash = TokenCrypto.Sha256(rawRefreshToken);

        var existing = await _db.RefreshTokens
            .AsNoTracking()
            .Include(x => x.User)
            .SingleOrDefaultAsync(x => x.TokenHash == hash, ct);

        if (existing is null)
            throw new UnauthorizedException(AppMessages.InvalidRefreshToken);

        if (existing.IsRevoked)
        {
            var insideGrace = existing.RevokeReason == RevokeReasons.Rotated
                              && existing.RevokedAtUtc!.Value.AddSeconds(RotationGraceSeconds) > now;

            if (!insideGrace)
            {
                await RevokeFamilyAsync(existing.FamilyId.Value, RevokeReasons.ReuseDetected, client, now, ct);
                _logger.LogWarning("Refresh token reuse detected. UserId: {UserId}, Family: {Family}, Ip: {Ip}",
                    existing.UserId, existing.FamilyId, client.IpAddress);
            }

            throw new UnauthorizedException(AppMessages.InvalidRefreshToken);
        }

        if (existing.IsExpired(now) || now >= existing.AbsoluteExpiresAtUtc)
            throw new UnauthorizedException(AppMessages.InvalidRefreshToken);

        var user = existing.User;
        if (!user.IsActive || await _userManager.IsLockedOutAsync(user))
        {
            await RevokeFamilyAsync(existing.FamilyId.Value, RevokeReasons.UserDisabled, client, now, ct);
            throw new UnauthorizedException(AppMessages.InvalidRefreshToken);
        }

        var roles = await _userManager.GetRolesAsync(user);
        var (rawRefresh, newEntity) = CreateRefreshToken(user.Id, existing.FamilyId.Value, now, existing.AbsoluteExpiresAtUtc, client);

        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        var claimed = await _db.RefreshTokens
            .Where(x => x.Id == existing.Id && x.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.RevokedAtUtc, (DateTime?)now)
                .SetProperty(x => x.RevokedByIp, client.IpAddress)
                .SetProperty(x => x.RevokeReason, RevokeReasons.Rotated)
                .SetProperty(x => x.ReplacedByTokenHash, newEntity.TokenHash), ct);

        if (claimed == 0)
            throw new UnauthorizedException(AppMessages.InvalidRefreshToken);

        _db.RefreshTokens.Add(newEntity);
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        var (access, accessExpiry) = CreateAccessToken(user, roles, now);
        return new RefreshResult(user, roles, new TokenPair(access, accessExpiry, rawRefresh, newEntity.ExpiresAtUtc));
    }

    public async Task RevokeAsync(string rawRefreshToken, ClientInfo client, CancellationToken ct)
    {
        var hash = TokenCrypto.Sha256(rawRefreshToken);
        var familyId = await _db.RefreshTokens
            .Where(x => x.TokenHash == hash)
            .Select(x => (Guid?)x.FamilyId)
            .FirstOrDefaultAsync(ct);

        if (familyId is null) return;

        await RevokeFamilyAsync(familyId.Value, RevokeReasons.LoggedOut, client, Now(), ct);
    }

    public async Task RevokeAllForUserAsync(string userId, string reason, ClientInfo client, CancellationToken ct)
    {
        var now = Now();
        await _db.RefreshTokens
            .Where(x => x.UserId == userId && x.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.RevokedAtUtc, (DateTime?)now)
                .SetProperty(x => x.RevokedByIp, client.IpAddress)
                .SetProperty(x => x.RevokeReason, reason), ct);
    }

    private DateTime Now() => _time.GetUtcNow().UtcDateTime;

    private Task<int> RevokeFamilyAsync(Guid familyId, string reason, ClientInfo client, DateTime now, CancellationToken ct) =>
        _db.RefreshTokens
            .Where(x => x.FamilyId == familyId && x.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.RevokedAtUtc, (DateTime?)now)
                .SetProperty(x => x.RevokedByIp, client.IpAddress)
                .SetProperty(x => x.RevokeReason, reason), ct);

    private (string Raw, RefreshToken Entity) CreateRefreshToken(
        string userId, Guid familyId, DateTime now, DateTime absoluteExpiry, ClientInfo client)
    {
        var raw = TokenCrypto.GenerateToken(64);
        var slidingExpiry = now.AddDays(_jwt.RefreshTokenDays);

        var entity = new RefreshToken
        {
            UserId = userId,
            FamilyId = familyId,
            TokenHash = TokenCrypto.Sha256(raw),
            CreatedAtUtc = now,
            ExpiresAtUtc = slidingExpiry < absoluteExpiry ? slidingExpiry : absoluteExpiry,
            AbsoluteExpiresAtUtc = absoluteExpiry,
            CreatedByIp = client.IpAddress,
            UserAgent = Truncate(client.UserAgent, 256)
        };

        return (raw, entity);
    }

    private (string Token, DateTime ExpiresAtUtc) CreateAccessToken(ApplicationUser user, IEnumerable<string> roles, DateTime now)
    {
        var expires = now.AddMinutes(_jwt.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new("sub", user.Id),
            new("jti", Guid.NewGuid().ToString("N")),
            new("email", user.Email ?? string.Empty)
        };
        claims.AddRange(roles.Select(r => new Claim("role", r)));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            NotBefore = now,
            IssuedAt = now,
            Expires = expires,
            SigningCredentials = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256)
        };

        return (_handler.CreateToken(descriptor), expires);
    }

    private static string? Truncate(string? value, int max) =>
        value is null ? null : (value.Length <= max ? value : value[..max]);
}