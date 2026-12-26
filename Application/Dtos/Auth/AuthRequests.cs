using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Auth
{
    public sealed class StartEmailRegistrationRequest
    {
        [Required, EmailAddress, StringLength(254)]
        public string Email { get; init; } = string.Empty;
    }

    public sealed class StartExternalRegistrationRequest
    {
        [EnumDataType(typeof(ExternalProvider))]
        public ExternalProvider Provider { get; init; }

        [Required, StringLength(4096)]
        public string Token { get; init; } = string.Empty;
    }
    public sealed class VerifyOtpRequest
    {
        [Required, EmailAddress, StringLength(254)]
        public string Email { get; init; } = string.Empty;

        [Required, RegularExpression(@"^\d{6}$", ErrorMessage = "OTP must be exactly 6 digits.")]
        public string Otp { get; init; } = string.Empty;
    }
    //For Customer

    public sealed class CompleteRegistrationRequest
    {
        public const string NamePattern = @"^[\p{L}\p{M}][\p{L}\p{M}' .\-]*$";

        [Required, StringLength(256)]
        public string RegistrationToken { get; init; } = string.Empty;

        [StringLength(128, MinimumLength = 8)]
        public string? Password { get; init; }

        [StringLength(128)]
        public string? ConfirmPassword { get; init; }

        [Required, StringLength(100), RegularExpression(NamePattern, ErrorMessage = "First name contains invalid characters.")]
        public string FirstName { get; init; } = string.Empty;

        [StringLength(100), RegularExpression(NamePattern, ErrorMessage = "Last name contains invalid characters.")]
        public string? LastName { get; init; } = string.Empty;

        [RegularExpression(@"^\+[1-9]\d{7,14}$", ErrorMessage = "Phone number must be in international format, e.g. +919876543210.")]
        public string? PhoneNumber { get; init; }

        public DateOnly? DateOfBirth { get; init; }

        [EnumDataType(typeof(Gender))]
        public Gender? Gender { get; init; }

        [RegularExpression(@"^[A-Za-z]{2}$", ErrorMessage = "Country code must be a 2-letter ISO code.")]
        public string? CountryCode { get; init; }

        [RegularExpression(@"^[a-z]{2}(-[A-Za-z]{2})?$", ErrorMessage = "Language must look like 'en' or 'hi-IN'.")]
        public string? PreferredLanguage { get; init; }

        public bool AcceptTerms { get; init; }
    }


    //For PropertyOwner 
    public sealed class CompleteRegistrationPropertyOwnerRequest
    {
        public const string NamePattern = @"^[\p{L}\p{M}][\p{L}\p{M}' .\-]*$";

        [Required, StringLength(256)]
        public string RegistrationToken { get; init; } = string.Empty;

        [StringLength(128, MinimumLength = 8)]
        public string? Password { get; init; }

        [StringLength(128)]
        public string? ConfirmPassword { get; init; }

        [Required, StringLength(100), RegularExpression(NamePattern, ErrorMessage = "First name contains invalid characters.")]
        public string VendorName { get; init; } = string.Empty;
        [EnumDataType(typeof(VendorBusinessType))]
        public VendorBusinessType? BusinesType { get; init; } 

        [RegularExpression(@"^\+[1-9]\d{7,14}$", ErrorMessage = "Phone number must be in international format, e.g. +919876543210.")]
        public string? PhoneNumber { get; init; }

        public DateOnly? DateOfBirth { get; init; }

        [EnumDataType(typeof(Gender))]
        public Gender? Gender { get; init; }

        [RegularExpression(@"^[A-Za-z]{2}$", ErrorMessage = "Country code must be a 2-letter ISO code.")]
        public string? CountryCode { get; init; }

        [RegularExpression(@"^[a-z]{2}(-[A-Za-z]{2})?$", ErrorMessage = "Language must look like 'en' or 'hi-IN'.")]
        public string? PreferredLanguage { get; init; }

        public bool AcceptTerms { get; init; }
    }


    public  class AuthVenorDto
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string VendorName { get; set; }
        public string Roles { get; set; }

    }


    public sealed class LoginRequest
    {
        [Required, EmailAddress, StringLength(254)]
        public string Email { get; init; } = string.Empty;

        [Required, StringLength(128)]
        public string Password { get; init; } = string.Empty;
    }

    public sealed class ExternalLoginRequest
    {

        [EnumDataType(typeof(ExternalProvider))]
        public ExternalProvider Provider { get; init; }

        [Required, StringLength(4096)]
        public string Token { get; init; } = string.Empty;
        [EnumDataType(typeof(AccountType))]
        public AccountType AccountType { get; init; }
    }

    public sealed class RefreshTokenRequest
    {
        [Required, StringLength(256)]
        public string RefreshToken { get; init; } = string.Empty;
    }

    public sealed class LogoutRequest
    {
        [Required, StringLength(256)]
        public string RefreshToken { get; init; } = string.Empty;
    }



}
