using Application.Dtos.Common;
using Application.Dtos.Property;
using Application.Interface.Services.Property;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertyPolicyController : ControllerBase
    {
        private readonly IPropertyPolicyService _service;

        public PropertyPolicyController(IPropertyPolicyService service) => _service = service;

        #region Vendor
        [HttpPost("vendor-api/Create-Property-Policy")]
        public async Task<IActionResult> CreatePropertyPolicy([FromBody] CreatePropertyPolicyDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.CreatePropertyPolicyAsync(dto, UserId, ct));
        }

        [HttpPost("vendor-api/Update-Property-Policy")]
        public async Task<IActionResult> UpdatePropertyPolicy([FromBody] UpdatePropertyPolicyDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdatePropertyPolicyAsync(dto, UserId, ct));
        }

        [HttpPost("vendor-api/Update-Status-Property-Policy")]
        public async Task<IActionResult> UpdateStatusPropertyPolicy([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateStatusPropertyPolicyAsync(id, UserId, ct));
        }

        [HttpGet("vendor-api/Get-ById-Property-Policy")]
        public async Task<IActionResult> GetByIdPropertyPolicy([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetByIdPropertyPolicyAsync(id, UserId, ct));
        }

        [HttpGet("vendor-api/Get-List-Property-Policy")]
        public async Task<IActionResult> GetListPropertyPolicy([FromQuery] PaginationRequestDto dto, [FromQuery] int? propertyId, [FromQuery] string? policyType, [FromQuery] string? search, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetListPropertyPolicyAsync(dto, propertyId, policyType, search, UserId, ct));
        }
        #endregion

        #region Customer
        [HttpGet("customer-api/Get-Property-Policies"), AllowAnonymous]
        public async Task<IActionResult> GetPropertyPolicies([FromQuery] int propertyId, CancellationToken ct)
        {
            return Send(await _service.GetPublicPropertyPoliciesAsync(propertyId, ct));
        }
        #endregion

        #region Property Contact - Vendor
        [HttpPost("vendor-api/Create-Property-Contact")]
        public async Task<IActionResult> CreatePropertyContact([FromBody] CreatePropertyContactDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.CreatePropertyContactAsync(dto, UserId, ct));
        }

        [HttpPost("vendor-api/Update-Property-Contact")]
        public async Task<IActionResult> UpdatePropertyContact([FromBody] UpdatePropertyContactDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdatePropertyContactAsync(dto, UserId, ct));
        }

        [HttpPost("vendor-api/Delete-Property-Contact")]
        public async Task<IActionResult> DeletePropertyContact([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.DeletePropertyContactAsync(id, UserId, ct));
        }

        [HttpGet("vendor-api/Get-List-Property-Contact")]
        public async Task<IActionResult> GetListPropertyContact([FromQuery] PaginationRequestDto dto, [FromQuery] int? propertyId, [FromQuery] string? contactType, [FromQuery] string? search, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetListPropertyContactAsync(dto, propertyId, contactType, search, UserId, ct));
        }
        #endregion

        #region Property Contact - Customer
        [HttpGet("customer-api/Get-Property-Contacts"), AllowAnonymous]
        public async Task<IActionResult> GetPropertyContacts([FromQuery] int propertyId, CancellationToken ct)
        {
            return Send(await _service.GetPublicPropertyContactsAsync(propertyId, ct));
        }

        [HttpGet("customer-api/Get-Primary-Property-Contact"), AllowAnonymous]
        public async Task<IActionResult> GetPrimaryPropertyContact([FromQuery] int propertyId, CancellationToken ct)
        {
            return Send(await _service.GetPrimaryPropertyContactAsync(propertyId, ct));
        }
        #endregion

        #region Common
        private string? UserId => User.FindFirstValue("sub");
        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
        #endregion
    }
}
