using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Options
{

    public sealed class GoogleAuthSettings
    {
        public const string SectionName = "Google";
        public string[] ClientIds { get; set; } = Array.Empty<string>();
    }
    public sealed class FacebookAuthSettings
    {
        public const string SectionName = "Facebook";
        public string AppId { get; set; } = string.Empty;
        public string AppSecret { get; set; } = string.Empty;
        public string GraphApiVersion { get; set; } = "v23.0";
    }
    public sealed class EmailSettings
    {
        public const string SectionName = "Email";
        public string Provider { get; set; } = "Smtp";
        public string FromAddress { get; set; } = string.Empty;
        public string FromName { get; set; } = "RaahiTrip";
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public bool UseStartTls { get; set; } = true;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? LoginUrl { get; set; } = string.Empty;
        public string ForgotPasswordUrl { get; set; } = string.Empty;

    }
    public sealed class RefreshCookieSettings
    {
        public const string SectionName = "RefreshCookie";
        public string Name { get; set; } = "raahitrip_rt";
        public string SameSite { get; set; } = "Strict";
        public bool Secure { get; set; } = true;
        public string Path { get; set; } = "/api/auth";
    }
}
