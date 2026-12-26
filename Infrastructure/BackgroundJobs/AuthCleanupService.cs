using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundJobs;

public sealed class AuthCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<AuthCleanupService> _logger;

    public AuthCleanupService(IServiceScopeFactory scopes, ILogger<AuthCleanupService> logger)
    {
        _scopes = scopes;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(6));

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    using var scope = _scopes.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var now = DateTime.UtcNow;

                    var sessions = await db.RegistrationSessions
                        .Where(x => x.ExpiresAtUtc < now.AddDays(-1))
                        .ExecuteDeleteAsync(stoppingToken);

                    var resetSessions = await db.PasswordResetSessions
                        .Where(x => x.ExpiresAtUtc < now.AddDays(-1))
                        .ExecuteDeleteAsync(stoppingToken);

                    var tokens = await db.RefreshTokens
                        .Where(x => x.AbsoluteExpiresAtUtc < now.AddDays(-7)
                                    || (x.RevokedAtUtc != null && x.RevokedAtUtc < now.AddDays(-30)))
                        .ExecuteDeleteAsync(stoppingToken);

                    _logger.LogInformation(
                        "Auth cleanup removed {Sessions} registration sessions, {ResetSessions} password-reset sessions and {Tokens} refresh tokens.",
                        sessions, resetSessions, tokens);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(ex, "Auth cleanup failed.");
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }
}