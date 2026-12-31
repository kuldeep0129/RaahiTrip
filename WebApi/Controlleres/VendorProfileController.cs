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
    public class VendorProfileController : ControllerBase
    {
        private const string AdminRoles = AppRoles.SuperAdmin + "," + AppRoles.Admin;
        private readonly IProfileVendorService _service;
        private const long MaxRequest = 11 * 1024 * 1024;

        public VendorProfileController(IProfileVendorService service)
        {
            _service = service;
        }

        #region Vendor
        [HttpPost("Update-Vendor")]
        public async Task<IActionResult> UpdateVendor([FromBody] UpdateVendorDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateVendorAsync(dto, UserId, IsAdmin, IsSuperAdmin, ct));
        }

        [HttpPost("Update-Status-Vendor"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateStatusVendor([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateStatusVendorAsync(id, UserId, IsSuperAdmin, Client, ct));
        }

        [HttpPost("Get-ById-Vendor")]
        public async Task<IActionResult> GetByIdVendor([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetByIdVendorAsync(id, UserId, IsAdmin, ct));
        }

        [HttpPost("Get-My-Vendor")]
        public async Task<IActionResult> GetMyVendor(CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetMyVendorAsync(UserId, ct));
        }

        [HttpPost("Get-List-Vendor"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetListVendor([FromQuery] PaginationRequestDto dto, [FromQuery] string? search, CancellationToken ct)
        {
            return Send(await _service.GetListVendorAsync(dto, search, ct));
        }

        #endregion


        #region VendorDocument

        [HttpPost("Update-VendorDocument")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(MaxRequest), RequestFormLimits(MultipartBodyLengthLimit = MaxRequest)]
        public async Task<IActionResult> UpdateVendorDocument([FromForm] UpdateVendorDocumentDto dto, IFormFile? file, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            await using var stream = file?.OpenReadStream();
            return Send(await _service.UpdateVendorDocumentAsync(dto, stream, UserId, IsAdmin, IsSuperAdmin, ct));
        }

        [HttpPost("Update-Status-VendorDocument")]
        public async Task<IActionResult> UpdateStatusVendorDocument([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateStatusVendorDocumentAsync(id, UserId, IsAdmin, IsSuperAdmin, ct));
        }

        [HttpPost("Get-ById-VendorDocument")]
        public async Task<IActionResult> GetByIdVendorDocument([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetByIdVendorDocumentAsync(id, UserId, IsAdmin, ct));
        }

        [HttpPost("Get-List-VendorDocument")]
        public async Task<IActionResult> GetListVendorDocument([FromQuery] PaginationRequestDto dto, [FromQuery] string? userId, [FromQuery] string? verificationStatus, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetListVendorDocumentAsync(dto, userId, verificationStatus, UserId, IsAdmin, ct));
        }

        #endregion

        #region VendorBankAccount

        [HttpPost("Update-VendorBankAccount")]
        public async Task<IActionResult> UpdateVendorBankAccount([FromBody] UpdateVendorBankAccountDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateVendorBankAccountAsync(dto, UserId, IsAdmin, IsSuperAdmin, ct));
        }

        [HttpPost("Update-Status-VendorBankAccount")]
        public async Task<IActionResult> UpdateStatusVendorBankAccount([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateStatusVendorBankAccountAsync(id, UserId, IsAdmin, IsSuperAdmin, ct));
        }

        [HttpPost("Get-ById-VendorBankAccount")]
        public async Task<IActionResult> GetByIdVendorBankAccount([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetByIdVendorBankAccountAsync(id, UserId, IsAdmin, ct));
        }

        [HttpPost("Get-List-VendorBankAccount")]
        public async Task<IActionResult> GetListVendorBankAccount([FromQuery] PaginationRequestDto dto, [FromQuery] string? userId, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetListVendorBankAccountAsync(dto, userId, UserId, IsAdmin, ct));
        }

        #endregion

        #region VendorCommission

        [HttpPost("Update-VendorCommission"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateVendorCommission([FromBody] UpdateVendorCommissionDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateVendorCommissionAsync(dto, UserId, ct));
        }

        [HttpPost("Update-Status-VendorCommission"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateStatusVendorCommission([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateStatusVendorCommissionAsync(id, UserId, ct));
        }

        [HttpPost("Get-ById-VendorCommission")]
        public async Task<IActionResult> GetByIdVendorCommission([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetByIdVendorCommissionAsync(id, UserId, IsAdmin, ct));
        }

        [HttpPost("Get-List-VendorCommission")]
        public async Task<IActionResult> GetListVendorCommission([FromQuery] PaginationRequestDto dto, [FromQuery] string? userId, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetListVendorCommissionAsync(dto, userId, UserId, IsAdmin, ct));
        }

        #endregion

        #region VendorDocumentApproval

        [HttpPost("Get-Pending-VendorDocument")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetPendingVendorDocuments([FromQuery] PaginationRequestDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId))
                return Unauthorized();

            return Send(await _service.GetPendingVendorDocumentsAsync(dto, ct));
        }


        [HttpPost("Update-VendorDocument-Approval")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateVendorDocumentApproval([FromBody] VendorDocumentApprovalDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId))
                return Unauthorized();

            return Send(await _service.UpdateVendorDocumentApprovalAsync(dto, UserId, ct));
        }


        #endregion


        #region VendorBankDetailsApproval

        [HttpPost("Get-Pending-VendorBankDetails")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetPendingVendorBankDetails([FromQuery] PaginationRequestDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId))
                return Unauthorized();

            return Send(await _service.GetPendingVendorBankDetailsAsync(dto, ct));
        }

        [HttpPost("Update-VendorBankDetails-Approval")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateVendorBankDetailsApproval([FromBody] VendorBankDetailsApprovalDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId))
                return Unauthorized();

            return Send(await _service.UpdateVendorBankDetailsApprovalAsync(dto, UserId, ct));
        }

        #endregion

        #region Common
        private string? UserId => User.FindFirstValue("sub");
        private bool IsSuperAdmin => User.IsInRole(AppRoles.SuperAdmin);
        private bool IsAdmin => IsSuperAdmin || User.IsInRole(AppRoles.Admin);
        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
        private ClientInfo Client => new(HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers.UserAgent.ToString());
        #endregion
    }
}
