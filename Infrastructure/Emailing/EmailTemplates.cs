using System.Net;
using System.Text;

namespace Infrastructure.Emailing;

/// <summary>
/// Professional, email-client-safe (table layout + inline CSS) HTML templates for RaahiTrip.
/// All dynamic values are HTML-encoded.
/// </summary>
internal static class EmailTemplates
{
    // ---- Brand ----
    // ---- Brand ----
    private const string Brand = "RaahiTrip";
    private const string Tagline = "Your journey, our care";
    private const string Primary = "#0E7C86";      // teal
    private const string PrimaryDark = "#0A5C64";
    private const string Accent = "#F59E0B";       // amber
    private const string Ink = "#1F2937";
    private const string Muted = "#6B7280";
    private const string PageBg = "#F3F4F6";
    private const string Font = "'Segoe UI',Roboto,Helvetica,Arial,sans-serif";

    // =====================================================================
    // 1) Registration OTP
    // =====================================================================
    public static (string Text, string Html) Otp(string otp, int expiryMinutes)
    {
        var text =
$@"{Brand} - Verification code

Your verification code is: {otp}

This code expires in {expiryMinutes} minutes.
Never share this code with anyone. {Brand} will never ask for it by phone, chat or email.

If you did not request this code, you can safely ignore this email.

- Team {Brand}";

        var body = new StringBuilder()
            .Append(H1("Verify your email address"))
            .Append(P("Welcome to <strong>" + Brand + "</strong>! Use the verification code below to continue creating your account."))
            .Append(OtpBox(otp, expiryMinutes))
            .Append(Notice("Security tip", "Never share this code with anyone. " + Brand + " will never ask for it by phone, chat or email."))
            .Append(P("If you did not request this code, you can safely ignore this email &mdash; no account will be created.", muted: true))
            .ToString();

        return (text, Layout("Your " + Brand + " verification code is " + otp + ". It expires in " + expiryMinutes + " minutes.", body));
    }

    // =====================================================================
    // 2) Registration: account already exists
    // =====================================================================
    public static (string Text, string Html) AccountAlreadyExists(string? loginUrl)
    {
        var hasUrl = !string.IsNullOrWhiteSpace(loginUrl);
        var text =
$@"{Brand} - Account already exists

Someone tried to register a {Brand} account with this email address, but an account already exists.

If it was you, please log in instead{(hasUrl ? ": " + loginUrl : ".")}
If it was not you, you can safely ignore this email. Your account is secure and no changes were made.

- Team {Brand}";

        var sb = new StringBuilder()
            .Append(H1("You already have an account"))
            .Append(P("We received a request to create a <strong>" + Brand + "</strong> account using this email address, but an account already exists."))
            .Append(P("If it was you, simply log in to continue planning your trips."));

        if (hasUrl)
            sb.Append(Button("Log in to " + Brand, loginUrl!));

        sb.Append(Notice("Wasn't you?", "You can ignore this email. Your account is secure and no changes were made."));

        return (text, Layout("An account with this email already exists. Please log in instead.", sb.ToString()));
    }

    // =====================================================================
    // 3) Forgot password: OTP
    // =====================================================================
    public static (string Text, string Html) PasswordResetOtp(string otp, int expiryMinutes)
    {
        var text =
$@"{Brand} - Reset your password

We received a request to reset the password of your {Brand} account.

Your password reset code is: {otp}

This code expires in {expiryMinutes} minutes.
Never share this code with anyone. {Brand} will never ask for it by phone, chat or email.

If you did not request a password reset, you can safely ignore this email. Your password will not change.

- Team {Brand}";

        var body = new StringBuilder()
            .Append(H1("Reset your password"))
            .Append(P("We received a request to reset the password of your <strong>" + Brand + "</strong> account. Enter the code below to continue."))
            .Append(OtpBox(otp, expiryMinutes))
            .Append(Notice("Security tip", "Never share this code with anyone. " + Brand + " will never ask for it by phone, chat or email."))
            .Append(P("If you did not request a password reset, you can safely ignore this email &mdash; your password will not change.", muted: true))
            .ToString();

        return (text, Layout("Your " + Brand + " password reset code is " + otp + ". It expires in " + expiryMinutes + " minutes.", body));
    }

    // =====================================================================
    // 4) Forgot password requested for a Google/Facebook-only account
    // =====================================================================
    public static (string Text, string Html) PasswordResetNotAvailable(string? loginUrl)
    {
        var hasUrl = !string.IsNullOrWhiteSpace(loginUrl);
        var text =
$@"{Brand} - Password reset request

We received a request to reset the password of your {Brand} account.

Your account signs in with Google or Facebook, so it has no password to reset.
Please use the ""Continue with Google"" or ""Continue with Facebook"" button on the login page{(hasUrl ? ": " + loginUrl : ".")}

If you did not make this request, you can safely ignore this email.

- Team {Brand}";

        var sb = new StringBuilder()
            .Append(H1("No password to reset"))
            .Append(P("We received a request to reset the password of your <strong>" + Brand + "</strong> account."))
            .Append(P("Your account signs in with <strong>Google or Facebook</strong>, so it has no password. Please use the <em>Continue with Google</em> or <em>Continue with Facebook</em> button on the login page."));

        if (hasUrl)
            sb.Append(Button("Go to login", loginUrl!));

        sb.Append(P("If you did not make this request, you can safely ignore this email.", muted: true));

        return (text, Layout("Your account signs in with Google or Facebook, so there is no password to reset.", sb.ToString()));
    }

    // =====================================================================
    // 5) Password changed / reset confirmation
    // =====================================================================
    public static (string Text, string Html) PasswordChanged(string? forgotPasswordUrl)
    {
        var when = DateTime.UtcNow.ToString("dd MMM yyyy, HH:mm") + " UTC";
        var hasUrl = !string.IsNullOrWhiteSpace(forgotPasswordUrl);

        var text =
$@"{Brand} - Your password was changed

The password of your {Brand} account was changed on {when}.
For your security, you have been signed out of all other devices.

If this was you, no further action is needed.
If you did NOT do this, reset your password immediately{(hasUrl ? ": " + forgotPasswordUrl : ".")} and contact our support team.

- Team {Brand}";

        var sb = new StringBuilder()
            .Append(H1("Your password was changed"))
            .Append(P("The password of your <strong>" + Brand + "</strong> account was changed on <strong>" + WebUtility.HtmlEncode(when) + "</strong>."))
            .Append(P("For your security, you have been signed out of all other devices. If this was you, no further action is needed."));

        if (hasUrl)
            sb.Append(Button("Secure my account", forgotPasswordUrl!));

        sb.Append(Notice("Wasn't you?", "Reset your password immediately and contact our support team."));

        return (text, Layout("Your " + Brand + " password was changed.", sb.ToString()));
    }

    // =====================================================================
    // Building blocks
    // =====================================================================
    private static string OtpBox(string otp, int expiryMinutes)
    {
        var code = WebUtility.HtmlEncode(otp);
        return
$@"
<table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""margin:28px 0;"">
  <tr><td align=""center"">
    <div style=""display:inline-block;background:#ECFEFF;border:2px dashed {Primary};border-radius:12px;padding:18px 34px;"">
      <div style=""font-family:'Courier New',Consolas,monospace;font-size:38px;line-height:44px;font-weight:700;letter-spacing:10px;color:{PrimaryDark};"">{code}</div>
    </div>
    <div style=""font-family:{Font};font-size:13px;color:{Muted};margin-top:12px;"">
      This code expires in <strong style=""color:{Ink};"">{expiryMinutes} minutes</strong>
    </div>
  </td></tr>
</table>";
    }

    private static string H1(string t) =>
        $@"<h1 style=""margin:0 0 14px 0;font-family:{Font};font-size:24px;line-height:32px;font-weight:700;color:{Ink};"">{t}</h1>";

    private static string P(string html, bool muted = false) =>
        $@"<p style=""margin:0 0 16px 0;font-family:{Font};font-size:15px;line-height:24px;color:{(muted ? Muted : "#374151")};"">{html}</p>";

    private static string Notice(string title, string message) =>
$@"<table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""margin:8px 0 20px 0;"">
  <tr>
    <td style=""background:#FFFBEB;border-left:4px solid {Accent};border-radius:6px;padding:12px 16px;font-family:{Font};font-size:13px;line-height:20px;color:#92400E;"">
      <strong>{WebUtility.HtmlEncode(title)}:</strong> {WebUtility.HtmlEncode(message)}
    </td>
  </tr>
</table>";

    private static string Button(string label, string url) =>
$@"<table role=""presentation"" cellpadding=""0"" cellspacing=""0"" style=""margin:24px 0;"">
  <tr><td align=""center"" bgcolor=""{Primary}"" style=""border-radius:8px;"">
    <a href=""{WebUtility.HtmlEncode(url)}"" target=""_blank""
       style=""display:inline-block;padding:13px 30px;font-family:{Font};font-size:15px;font-weight:600;color:#FFFFFF;text-decoration:none;border-radius:8px;"">{WebUtility.HtmlEncode(label)}</a>
  </td></tr>
</table>";

    private static string Layout(string preheader, string content) =>
$@"<!DOCTYPE html>
<html lang=""en"" xmlns=""http://www.w3.org/1999/xhtml"">
<head>
  <meta charset=""utf-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1"">
  <meta name=""x-apple-disable-message-reformatting"">
  <meta name=""color-scheme"" content=""light"">
  <title>{Brand}</title>
</head>
<body style=""margin:0;padding:0;background:{PageBg};"">
  <!-- Preheader (inbox preview text) -->
  <div style=""display:none;max-height:0;overflow:hidden;opacity:0;color:transparent;font-size:1px;line-height:1px;"">
    {WebUtility.HtmlEncode(preheader)}&nbsp;&zwnj;&nbsp;&zwnj;&nbsp;&zwnj;&nbsp;&zwnj;&nbsp;&zwnj;
  </div>

  <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background:{PageBg};"">
    <tr><td align=""center"" style=""padding:32px 12px;"">

      <table role=""presentation"" width=""600"" cellpadding=""0"" cellspacing=""0"" style=""width:100%;max-width:600px;background:#FFFFFF;border-radius:14px;overflow:hidden;box-shadow:0 2px 10px rgba(0,0,0,0.06);"">

        <!-- Header -->
        <tr>
          <td align=""center"" bgcolor=""{Primary}"" style=""background:linear-gradient(135deg,{Primary},{PrimaryDark});padding:30px 24px;"">
            <div style=""font-family:{Font};font-size:28px;line-height:34px;font-weight:800;color:#FFFFFF;letter-spacing:0.5px;"">
              Raahi<span style=""color:#FCD34D;"">Trip</span>
            </div>
            <div style=""font-family:{Font};font-size:13px;color:#CFFAFE;margin-top:4px;letter-spacing:1px;"">{Tagline}</div>
          </td>
        </tr>

        <!-- Body -->
        <tr>
          <td style=""padding:36px 36px 12px 36px;"">
            {content}
          </td>
        </tr>

        <!-- Sign-off -->
        <tr>
          <td style=""padding:0 36px 32px 36px;"">
            <p style=""margin:0;font-family:{Font};font-size:15px;line-height:24px;color:#374151;"">
              Warm regards,<br><strong>Team {Brand}</strong>
            </p>
          </td>
        </tr>

        <!-- Footer -->
        <tr>
          <td align=""center"" style=""background:#F9FAFB;border-top:1px solid #E5E7EB;padding:20px 24px;"">
            <p style=""margin:0 0 6px 0;font-family:{Font};font-size:12px;line-height:18px;color:{Muted};"">
              This is an automated message &mdash; please do not reply to this email.
            </p>
            <p style=""margin:0;font-family:{Font};font-size:12px;line-height:18px;color:#9CA3AF;"">
              &copy; {DateTime.UtcNow.Year} {Brand}. All rights reserved.
            </p>
          </td>
        </tr>

      </table>
    </td></tr>
  </table>
</body>
</html>";
}
