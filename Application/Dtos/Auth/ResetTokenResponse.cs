using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Auth
{
    public sealed class ResetTokenResponse
    {
        public string ResetToken { get; init; } = string.Empty;
        public int ExpiresInSeconds { get; init; }
    }

    public sealed class MessageResponse
    {
        public string Message { get; init; } = string.Empty;
    }
}
