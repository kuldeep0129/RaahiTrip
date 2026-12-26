using Domain.Common.ConstrantEnums;
using Domain.Entity.Idnetity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Model
{

    public sealed record TokenPair(string AccessToken, DateTime AccessTokenExpiresAtUtc, string RefreshToken, DateTime RefreshTokenExpiresAtUtc);
    public sealed record RefreshResult(ApplicationUser User, IList<string> Roles, TokenPair Tokens);
    public sealed record ExternalUserInfo(ExternalProvider Provider, string ProviderUserId, string Email, string? FirstName, string? LastName, string? PictureUrl, bool EmailVerified);
}
