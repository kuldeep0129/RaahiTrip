using Application.Common.Model;
using Application.Dtos.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services
{
    public interface IPasswordService
    {
        /// <summary>Step 1: always returns a generic response (no account enumeration).</summary>
        Task<OtpSentResponse> ForgotPasswordAsync(ForgotPasswordRequest request, ClientInfo client, CancellationToken ct);

        /// <summary>Step 2: verifies the email OTP and returns a single-use reset token.</summary>
        Task<ResetTokenResponse> VerifyResetOtpAsync(VerifyResetOtpRequest request, ClientInfo client, CancellationToken ct);

        /// <summary>Step 3: sets the new password, revokes every refresh token of the user.</summary>
        Task<MessageResponse> ResetPasswordAsync(ResetPasswordRequest request, ClientInfo client, CancellationToken ct);

        /// <summary>Logged-in user changes password. Other devices are logged out, this device gets fresh tokens.</summary>
        Task<AuthResponse> ChangePasswordAsync(string userId, ChangePasswordRequest request, ClientInfo client, CancellationToken ct);
    }
}
