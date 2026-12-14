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
        var text = $"Your RaahiTrip verification code is {otp}. It expires in {expiryMinutes} minutes. " +
                   "Never share this code with anyone. If you did not request it, ignore this email.";
        var html = $"<p>Your RaahiTrip verification code is:</p>" +
                   $"<p style=\"font-size:28px;letter-spacing:6px;font-weight:bold\">{otp}</p>" +
                   $"<p>It expires in {expiryMinutes} minutes. Never share this code with anyone.<br/>" +
                   "If you did not request it, you can safely ignore this email.</p>";

        return SendAsync(toEmail, "Your RaahiTrip verification code", text, html, ct);
    }

    public Task SendAccountAlreadyExistsAsync(string toEmail, CancellationToken ct)
    {
        const string text = "Someone tried to register a RaahiTrip account with this email, but an account already exists. " +
                            "If it was you, please log in instead. If it was not you, you can ignore this email.";
        const string html = "<p>Someone tried to register a RaahiTrip account with this email, but an account already exists.</p>" +
                            "<p>If it was you, please log in instead. If it was not you, you can ignore this email.</p>";

        return SendAsync(toEmail, "RaahiTrip account already exists", text, html, ct);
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