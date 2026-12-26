using Application.Common.Exceptions;
using Application.Common.Options;
using Application.Common.SystemMessage;
using Application.Interface.Services;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Infrastructure.Emailing;

public sealed class SmtpEmailSender : IAppEmailSender
{
    private readonly EmailSettings _settings;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<EmailSettings> settings, ILogger<SmtpEmailSender> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public Task SendOtpAsync(string toEmail, string otp, int expiryMinutes, CancellationToken ct)
    {
        var (text, html) = EmailTemplates.Otp(otp, expiryMinutes);
        return SendAsync(toEmail, "Your RaahiTrip verification code", text, html, ct);
    }

    public Task SendAccountAlreadyExistsAsync(string toEmail, CancellationToken ct)
    {
        var (text, html) = EmailTemplates.AccountAlreadyExists(_settings.LoginUrl);
        return SendAsync(toEmail, "Your RaahiTrip account already exists", text, html, ct);
    }

    public Task SendPasswordResetOtpAsync(string toEmail, string otp, int expiryMinutes, CancellationToken ct)
    {
        var (text, html) = EmailTemplates.PasswordResetOtp(otp, expiryMinutes);
        return SendAsync(toEmail, "Reset your RaahiTrip password", text, html, ct);
    }

    public Task SendPasswordChangedAsync(string toEmail, CancellationToken ct)
    {
        var (text, html) = EmailTemplates.PasswordChanged(_settings.ForgotPasswordUrl);
        return SendAsync(toEmail, "Your RaahiTrip password was changed", text, html, ct);
    }

    public Task SendPasswordResetNotAvailableAsync(string toEmail, CancellationToken ct)
    {
        var (text, html) = EmailTemplates.PasswordResetNotAvailable(_settings.LoginUrl);
        return SendAsync(toEmail, "RaahiTrip password reset request", text, html, ct);
    }

    private async Task SendAsync(string toEmail, string subject, string textBody, string htmlBody, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_settings.Host) || string.IsNullOrWhiteSpace(_settings.FromAddress))
        {
            _logger.LogError("SMTP is not configured (Email:Host / Email:FromAddress).");
            throw new AppException(AppMessages.EmailSendFailed, 503);
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;
            message.Priority = MessagePriority.Urgent;                 // OTP = time-sensitive
            message.Headers.Add("Auto-Submitted", "auto-generated");   // stops auto-replies / out-of-office loops
            message.Body = new BodyBuilder { TextBody = textBody, HtmlBody = htmlBody }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_settings.Host, _settings.Port,
                _settings.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.SslOnConnect, ct);

            if (!string.IsNullOrEmpty(_settings.Username))
                await client.AuthenticateAsync(_settings.Username, _settings.Password, ct);

            await client.SendAsync(message, ct);
            await client.DisconnectAsync(true, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Failed to send email with subject '{Subject}'.", subject);
            throw new AppException(AppMessages.EmailSendFailed, 503);
        }
    }
}