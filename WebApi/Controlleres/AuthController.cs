using Application.Common.Exceptions;
using Application.Common.Model;
using Application.Common.Options;
using Application.Dtos.Auth;
using Application.Interface.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace WebApi.Controlleres
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IRegistrationService _registration;
        private readonly IAuthService _auth;
        private readonly IPasswordService _password;
        private readonly RefreshCookieSettings _cookie;
        public AuthController(IRegistrationService registration, IAuthService auth, IOptions<RefreshCookieSettings> cookie, IPasswordService password)
        {
            _registration = registration;
            _auth = auth;
            _cookie = cookie.Value;
            _password = password;
        }

        private ClientInfo Client
        {
            get
            {
                var userAgent = Request.Headers.UserAgent.ToString();
                return new ClientInfo(
                    HttpContext.Connection.RemoteIpAddress?.ToString(),
                    string.IsNullOrWhiteSpace(userAgent) ? null : userAgent);
            }
        }

        [HttpPost("register/start-email")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-sensitive")]
        [ProducesResponseType(typeof(OtpSentResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<OtpSentResponse>> StartWithEmail([FromBody] StartEmailRegistrationRequest request, CancellationToken ct) => Ok(await _registration.StartWithEmailAsync(request, Client, ct));



        [HttpPost("register/start-external")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-sensitive")]
        [ProducesResponseType(typeof(RegistrationTokenResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<RegistrationTokenResponse>> StartWithExternal([FromBody] StartExternalRegistrationRequest request, CancellationToken ct) 
            => Ok(await _registration.StartWithExternalAsync(request, Client, ct));


        [HttpPost("register/verify-otp")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-sensitive")]
        [ProducesResponseType(typeof(RegistrationTokenResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<RegistrationTokenResponse>> VerifyOtp([FromBody] VerifyOtpRequest request, CancellationToken ct)=> Ok(await _registration.VerifyOtpAsync(request, Client, ct));


        [HttpPost("register/complete")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-sensitive")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
        public async Task<ActionResult<AuthResponse>> Complete([FromBody] CompleteRegistrationRequest request, CancellationToken ct)=> StatusCode(StatusCodes.Status201Created, MoveRefreshTokenToCookie(await _registration.CompleteAsync(request, Client, ct)));

        [HttpPost("register/property-owner/complete")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-sensitive")]
        [ProducesResponseType(  typeof(AuthResponse),StatusCodes.Status201Created)]
        public async Task<ActionResult<AuthResponse>> CompletePropertyOwner(  [FromBody] CompleteRegistrationPropertyOwnerRequest request,  CancellationToken ct)
        {
            var response =  await _registration.CompletePropertyOwnerAsync( request,  Client,ct);
            return StatusCode(  StatusCodes.Status201Created, MoveRefreshTokenToCookie(response));
        }


        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-sensitive")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)=> Ok(MoveRefreshTokenToCookie(await _auth.LoginAsync(request, Client, ct)));

        [HttpPost("login/external")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-sensitive")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<AuthResponse>> LoginExternal([FromBody] ExternalLoginRequest request, CancellationToken ct)=> Ok(MoveRefreshTokenToCookie(await _auth.LoginExternalAsync(request, Client, ct)));


        [HttpPost("refresh")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-general")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<AuthResponse>> Refresh(CancellationToken ct)
        {
            if (!HasCsrfHeader())
                return Problem(detail: "Missing required request header.", statusCode: StatusCodes.Status400BadRequest);

            var raw = Request.Cookies[_cookie.Name];
            if (string.IsNullOrWhiteSpace(raw) || raw.Length > 256)
                return Problem(detail: "Not signed in.", statusCode: StatusCodes.Status401Unauthorized);

            try
            {
                var result = await _auth.RefreshAsync(new RefreshTokenRequest { RefreshToken = raw }, Client, ct);
                return Ok(MoveRefreshTokenToCookie(result));
            }
            catch (UnauthorizedException ex)
            {
                ClearRefreshCookie();
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status401Unauthorized);
            }
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-general")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            if (!HasCsrfHeader())
                return Problem(detail: "Missing required request header.", statusCode: StatusCodes.Status400BadRequest);

            var raw = Request.Cookies[_cookie.Name];
            if (!string.IsNullOrWhiteSpace(raw) && raw.Length <= 256)
                await _auth.LogoutAsync(new LogoutRequest { RefreshToken = raw }, Client, ct);

            ClearRefreshCookie();
            return NoContent();
        }

        [HttpPost("logout-all")]
        [Authorize]
        [EnableRateLimiting("auth-general")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> LogoutAll(CancellationToken ct)
        {
            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            await _auth.LogoutAllAsync(userId, Client, ct);
            ClearRefreshCookie();
            return NoContent();
        }


        [HttpGet("me")]
        [Authorize]
        [EnableRateLimiting("auth-general")]
        [ProducesResponseType(typeof(UserSummaryDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<UserSummaryDto>> Me(CancellationToken ct)
        {
            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            return Ok(await _auth.GetCurrentUserAsync(userId, ct));
        }



        [HttpPost("password/forgot")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-sensitive")]
        [ProducesResponseType(typeof(OtpSentResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<OtpSentResponse>> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken ct) =>
           Ok(await _password.ForgotPasswordAsync(request, Client, ct));

        /// <summary>Step 2: verify the 6-digit code, receive a single-use reset token.</summary>
        [HttpPost("password/verify-otp")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-sensitive")]
        [ProducesResponseType(typeof(ResetTokenResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<ResetTokenResponse>> VerifyResetOtp([FromBody] VerifyResetOtpRequest request, CancellationToken ct) =>
            Ok(await _password.VerifyResetOtpAsync(request, Client, ct));

        [HttpPost("password/reset")]
        [AllowAnonymous]
        [EnableRateLimiting("auth-sensitive")]
        [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<MessageResponse>> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
        {
            var result = await _password.ResetPasswordAsync(request, Client, ct);
            ClearRefreshCookie();
            return Ok(result);
        }

        [HttpPost("password/change")]
        [Authorize]
        [EnableRateLimiting("auth-sensitive")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<AuthResponse>> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
        {
            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            return Ok(MoveRefreshTokenToCookie(await _password.ChangePasswordAsync(userId, request, Client, ct)));
        }


        private bool HasCsrfHeader() => string.Equals(Request.Headers["X-Requested-With"].ToString(), "XMLHttpRequest", StringComparison.Ordinal);


        private AuthResponse MoveRefreshTokenToCookie(AuthResponse response)
        {
            if (!string.IsNullOrEmpty(response.RefreshToken))
            {
                Response.Cookies.Append(_cookie.Name, response.RefreshToken, BuildCookieOptions(
                    new DateTimeOffset(DateTime.SpecifyKind(response.RefreshTokenExpiresAtUtc, DateTimeKind.Utc))));
            }

            response.RefreshToken = null;
            return response;
        }
        private AuthVendorResponse MoveRefreshTokenToCookie(AuthVendorResponse response)
        {
            if (!string.IsNullOrEmpty(response.RefreshToken))
            {
                Response.Cookies.Append(_cookie.Name, response.RefreshToken, BuildCookieOptions(
                    new DateTimeOffset(DateTime.SpecifyKind(response.RefreshTokenExpiresAtUtc, DateTimeKind.Utc))));
            }

            response.RefreshToken = null;
            return response;
        }



        private void ClearRefreshCookie() => Response.Cookies.Delete(_cookie.Name, BuildCookieOptions(null));

        private CookieOptions BuildCookieOptions(DateTimeOffset? expires)
        {
            var sameSite = Enum.TryParse<SameSiteMode>(_cookie.SameSite, ignoreCase: true, out var mode) ? mode : SameSiteMode.Strict;
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = _cookie.Secure,
                SameSite = sameSite,
                Path = _cookie.Path,
                Expires = expires,
                IsEssential = true
            };
        }
    }
}
