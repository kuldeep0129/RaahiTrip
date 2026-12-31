using Application.Dtos.Common;
using Application.Dtos.Geography;
using Application.Dtos.Property;
using Application.Interface.Services.GeoGraphy;
using Application.Interface.Services.Property;
using Domain.Common.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertiesController : ControllerBase
    {

        private const string AdminRoles = AppRoles.SuperAdmin + "," + AppRoles.Admin;
        private readonly IPropertiesServices _service;
        public PropertiesController(IPropertiesServices service)
        {
            _service = service;
        }



        #region Property Type


        [HttpPost("Create-PropertyType")]
        [Authorize]
        public async Task<IActionResult> CreatePropertyType([FromBody] PropertyTypeCreateDto dto, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.CreatePropertiesAsync(dto, userId, ct);
            return StatusCode((int)res.StatusCode, res);
        }


        [HttpPost("Update-PropertyType")]
        [Authorize]
        public async Task<IActionResult> UpdatePropertyType([FromBody] PropertyTypeUpdateDto dto, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.UpdatePropertiesAsync(dto, userId, ct);
            return StatusCode((int)res.StatusCode, res);
        }


        [HttpPost("Update-Status-PropertyType")]
        [Authorize]
        public async Task<IActionResult> UpdateStatusPropertyType([FromQuery] int Id, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.UpdateStatusPropertiesAsync(Id, userId, ct);
            return StatusCode((int)res.StatusCode, res);
        }

        [HttpPost("Get-ById-PropertyType")]
        [Authorize]
        public async Task<IActionResult> GetByIdPropertyType([FromQuery] int Id, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.GetByIdPropertiesAsync(Id, ct);
            return StatusCode((int)res.StatusCode, res);
        }

        [HttpPost("Get-List-PropertyType")]
        [Authorize]
        public async Task<IActionResult> GetListPropertyType([FromQuery] PaginationRequestDto dto, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.GetListPropertiesAsync(dto, ct);
            return StatusCode((int)res.StatusCode, res);
        }



        #endregion


        #region Vendor
        [HttpPost("Create-Property")]
        public async Task<IActionResult> CreateProperty([FromBody] CreatePropertyDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.CreatePropertiesAsync(dto, UserId, IsAdmin, ct));
        }

        [HttpPost("Update-Property")]
        public async Task<IActionResult> UpdateProperty([FromBody] UpdatePropertyDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdatePropertiesAsync(dto, UserId, IsAdmin, ct));
        }

        [HttpPost("Update-Status-Property")]
        public async Task<IActionResult> UpdateStatusProperty([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdatePropertiesStatusAsync(id, UserId, IsAdmin, ct));
        }

        [HttpPost("Get-ById-Property")]
        public async Task<IActionResult> GetByIdProperty([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetByIdPropertiesAsync(id, UserId, IsAdmin, ct));
        }

        [HttpPost("Get-List-Property")]
        public async Task<IActionResult> GetListProperty([FromQuery] PaginationRequestDto dto, [FromQuery] string? userId, [FromQuery] string? approvalStatus, [FromQuery] string? search, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetListPropertiesAsync(dto, userId, approvalStatus, search, UserId, IsAdmin, ct));
        }
        #endregion

        #region Admin
        [HttpPost("Get-List-Pending-Property"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetListPendingProperty([FromQuery] PaginationRequestDto dto, [FromQuery] string? userId, [FromQuery] string? search, CancellationToken ct)
        {
            return Send(await _service.GetPendingPropertiesListAsync(dto, userId, search, ct));
        }

        [HttpPost("Approve-Property"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> ApproveProperty([FromBody] ApprovePropertyDto dto, CancellationToken ct)
        {
            return Send(await _service.ApprovePropertiesAsync(dto, ct));
        }

        [HttpPost("Get-List-VendorWise-Property"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetListVendorWiseProperty([FromQuery] PaginationRequestDto dto, [FromQuery] string? approvalStatus, [FromQuery] string? search, CancellationToken ct)
        {
            return Send(await _service.GetVendorWiseListPropertiesAsync(dto, approvalStatus, search, ct));
        }
        #endregion

        #region Properties Media

        #region Vendor
        [HttpPost("vendor-api/Upload-Property-Media")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadPropertyMedia([FromForm] UploadPropertyMediaDto dto,CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId))
                return Unauthorized();

            return Send(await _service.UploadPropertyMediaAsync(dto, UserId, false, ct));
        }

        [HttpPost("vendor-api/Update-Property-Media")]
        public async Task<IActionResult> UpdatePropertyMedia([FromBody] UpdatePropertyMediaDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId))
                return Unauthorized();

            return Send(await _service.UpdatePropertyMediaAsync(dto, UserId, false, ct));
        }

        [HttpPost("vendor-api/Delete-Property-Media")]
        public async Task<IActionResult> DeletePropertyMedia([FromQuery] int id,CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId))
                return Unauthorized();

            return Send(await _service.DeletePropertyMediaAsync(id, UserId, false, ct));
        }

        [HttpPost("vendor-api/Update-Primary-Property-Media")]
        public async Task<IActionResult> UpdatePrimaryPropertyMedia([FromBody] UpdatePrimaryPropertyMediaDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId))
                return Unauthorized();

            return Send(await _service.UpdatePrimaryPropertyMediaAsync(dto, UserId, false, ct));
        }

        [HttpPost("vendor-api/Update-Property-Media-Order")]
        public async Task<IActionResult> UpdatePropertyMediaOrder([FromBody] UpdatePropertyMediaOrderDto dto,CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId))
                return Unauthorized();

            return Send(await _service.UpdatePropertyMediaOrderAsync(dto, UserId, false, ct));
        }

        #endregion

        #region Admin

        [HttpGet("admin-api/Get-List-Property-Media")]
        public async Task<IActionResult> GetListPropertyMedia(CancellationToken ct)
        {
            return Send(await _service.GetListPropertyMediaAsync(ct));
        }

        #endregion

        #region Cusotmer
        [HttpGet("customer-api/Get-Property-Media")]
        public async Task<IActionResult> GetPropertyMedia([FromQuery] int propertyId,CancellationToken ct)
        {
            return Send(await _service.GetPropertyMediaAsync(propertyId, ct));
        }

        [HttpGet("customer-api/Get-Primary-Property-Media")]
        public async Task<IActionResult> GetPrimaryPropertyMedia([FromQuery] int propertyId,CancellationToken ct)
        {
            return Send(await _service.GetPrimaryPropertyMediaAsync(propertyId, ct));
        }
        #endregion

        #endregion

        #region Common
        private string? UserId => User.FindFirstValue("sub");
        private bool IsAdmin => User.IsInRole(AppRoles.SuperAdmin) || User.IsInRole(AppRoles.Admin);
        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
        #endregion
    }
}
