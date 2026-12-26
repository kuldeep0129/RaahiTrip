using Application.Interface.Services;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Emailing;

public sealed class ConsoleEmailSender : IAppEmailSender
{
    private readonly ILogger<ConsoleEmailSender> _logger;

    public ConsoleEmailSender(ILogger<ConsoleEmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendOtpAsync(string toEmail, string otp, int expiryMinutes, CancellationToken ct)
    {
        _logger.LogWarning("[DEV EMAIL] OTP for {Email}: {Otp} (valid {Minutes} min)", toEmail, otp, expiryMinutes);
        return Task.CompletedTask;
    }

    public Task SendAccountAlreadyExistsAsync(string toEmail, CancellationToken ct)
    {
        _logger.LogWarning("[DEV EMAIL] 'Account already exists' notice for {Email}", toEmail);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetOtpAsync(string toEmail, string otp, int expiryMinutes, CancellationToken ct)
    {
        _logger.LogWarning("[DEV EMAIL] PASSWORD RESET OTP for {Email}: {Otp} (valid {Minutes} min)", toEmail, otp, expiryMinutes);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetNotAvailableAsync(string toEmail, CancellationToken ct)
    {
        _logger.LogWarning("[DEV EMAIL] 'No password (social account)' notice for {Email}", toEmail);
        return Task.CompletedTask;
    }

    public Task SendPasswordChangedAsync(string toEmail, CancellationToken ct)
    {
        _logger.LogWarning("[DEV EMAIL] 'Password changed' notice for {Email}", toEmail);
        return Task.CompletedTask;
    }
}