using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Auth
{
    /// <summary>Step 1 of "forgot password".</summary>
    public sealed class ForgotPasswordRequest
    {
        [Required, EmailAddress, StringLength(254)]
        public string Email { get; init; } = string.Empty;
    }

    /// <summary>Step 2 of "forgot password": verify the 6-digit code from the email.</summary>
    public sealed class VerifyResetOtpRequest
    {
        [Required, EmailAddress, StringLength(254)]
        public string Email { get; init; } = string.Empty;

        [Required, RegularExpression(@"^\d{6}$", ErrorMessage = "OTP must be exactly 6 digits.")]
        public string Otp { get; init; } = string.Empty;
    }

    /// <summary>Step 3 of "forgot password": set the new password using the reset token.</summary>
    public sealed class ResetPasswordRequest
    {
        [Required, StringLength(256)]
        public string ResetToken { get; init; } = string.Empty;

        [Required, StringLength(128, MinimumLength = 8)]
        public string NewPassword { get; init; } = string.Empty;

        [Required, StringLength(128)]
        public string ConfirmPassword { get; init; } = string.Empty;
    }

    /// <summary>Logged-in user changes their own password.</summary>
    public sealed class ChangePasswordRequest
    {
        [Required, StringLength(128)]
        public string CurrentPassword { get; init; } = string.Empty;

        [Required, StringLength(128, MinimumLength = 8)]
        public string NewPassword { get; init; } = string.Empty;

        [Required, StringLength(128)]
        public string ConfirmPassword { get; init; } = string.Empty;
    }
}
