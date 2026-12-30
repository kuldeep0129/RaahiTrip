using Application.Common.Model;
using Application.Dtos.Common;
using Application.Dtos.Profile;
using Application.Interface.Services.Porfile;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfileController : ControllerBase
    {
        private const string AdminRoles = AppRoles.SuperAdmin + "," + AppRoles.Admin;
        private readonly IProfileUserServices _service;

        public UserProfileController(IProfileUserServices service)
        {
            _service = service;
        }

        #region UserDetails

        [HttpPost("Update-UserDetails")]
        public async Task<IActionResult> UpdateUserDetails([FromBody] UpdateUserDetailsDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateUserDetailsAsync(dto, UserId, IsAdmin, IsSuperAdmin, ct));
        }

        [HttpPost("Update-Status-UserDetails"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateStatusUserDetails([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateStatusUserDetailsAsync(id, UserId, IsSuperAdmin, Client, ct));
        }

        [HttpPost("Get-ById-UserDetails")]
        public async Task<IActionResult> GetByIdUserDetails([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetByIdUserDetailsAsync(id, UserId, IsAdmin, ct));
        }

        [HttpPost("Get-My-UserDetails")]
        public async Task<IActionResult> GetMyUserDetails(CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetMyUserDetailsAsync(UserId, ct));
        }

        [HttpPost("Get-List-UserDetails"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetListUserDetails([FromQuery] PaginationRequestDto dto, [FromQuery] string? search, CancellationToken ct)
        {
            return Send(await _service.GetListUserDetailsAsync(dto, search, ct));
        }

        #endregion

        #region UserAddress

        [HttpPost("Create-UserAddress")]
        public async Task<IActionResult> CreateUserAddress([FromBody] CreateUserAddressDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.CreateUserAddressAsync(dto, UserId, ct));
        }

        [HttpPost("Update-UserAddress")]
        public async Task<IActionResult> UpdateUserAddress([FromBody] UpdateUserAddressDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateUserAddressAsync(dto, UserId, IsAdmin, IsSuperAdmin, ct));
        }

        [HttpPost("Update-Status-UserAddress")]
        public async Task<IActionResult> UpdateStatusUserAddress([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateStatusUserAddressAsync(id, UserId, IsAdmin, IsSuperAdmin, ct));
        }

        [HttpPost("Get-ById-UserAddress")]
        public async Task<IActionResult> GetByIdUserAddress([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetByIdUserAddressAsync(id, UserId, IsAdmin, ct));
        }

        [HttpPost("Get-List-UserAddress")]
        public async Task<IActionResult> GetListUserAddress([FromQuery] PaginationRequestDto dto, [FromQuery] string? userId, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetListUserAddressAsync(dto, userId, UserId, IsAdmin, ct));
        }

        #endregion

        #region Common
        private string? UserId => User.FindFirstValue("sub");
        private bool IsSuperAdmin => User.IsInRole(AppRoles.SuperAdmin);
        private bool IsAdmin => IsSuperAdmin || User.IsInRole(AppRoles.Admin);
        private ClientInfo Client => new(HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers.UserAgent.ToString());
        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
        #endregion
    }
}
