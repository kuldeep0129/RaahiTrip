using Application.Common.Model;
using Application.Dtos.Auth;
using Azure.Core;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.Authentication;
using Domain.Entity.Model.User;
using Domain.Entity.Model.Vendor;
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
        public static PropetyOwnerSummaryDto ToOwnerSummary(ApplicationUser user, Vendors? details, IEnumerable<string> roles) => new()
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            VendorName = details?.VendorName,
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

        public static AuthVendorResponse ToAuthPropertyOwnerResponse(TokenPair tokens, PropetyOwnerSummaryDto propetyOwnerSummaryDto) => new()
        {
            AccessToken = tokens.AccessToken,
            AccessTokenExpiresAtUtc = tokens.AccessTokenExpiresAtUtc,
            RefreshToken = tokens.RefreshToken,
            RefreshTokenExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc,
            User = propetyOwnerSummaryDto
        };

    }
}
