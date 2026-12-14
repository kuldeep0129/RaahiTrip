using Application.Common.Model;
using Application.Dtos.Auth;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Auth
{

    internal static class AuthMapper
    {
        public static UserSummaryDto ToSummary(ApplicationUser user, UserDetails? details, IEnumerable<string> roles) => new()
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = details?.FirstName,
            LastName = details?.LastName,
            DisplayName = details?.DisplayName,
            ProfileImageUrl = details?.ProfileImageUrl,
            Roles = roles.ToArray()
        };

        public static AuthResponse ToAuthResponse(TokenPair tokens, UserSummaryDto user) => new()
        {
            AccessToken = tokens.AccessToken,
            AccessTokenExpiresAtUtc = tokens.AccessTokenExpiresAtUtc,
            RefreshToken = tokens.RefreshToken,
            RefreshTokenExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc,
            User = user
        };
    }
}
