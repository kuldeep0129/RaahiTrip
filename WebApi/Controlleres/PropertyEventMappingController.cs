
using Application.Dtos.Common;
using Application.Dtos.Events;
using Application.Interface.Services.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertyEventMappingController : ControllerBase
    {
        private readonly IPropertyEventMappingServices _services;

        public PropertyEventMappingController(
            IPropertyEventMappingServices services)
        {
            _services = services;
        }

        private string GetUserId()
        {
            return User.FindFirstValue("sub")
                ?? User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? string.Empty;
        }

        // CREATE MAPPING
        [HttpPost("Create")]
        [Authorize(Roles = "Admin,Vendor")]
        public async Task<IActionResult> Create(
            [FromBody] CreatePropertyEventMappingDto dto,
            CancellationToken ct)
        {
            var response = await _services.CreateAsync(
                dto, GetUserId(), ct);

            return StatusCode((int)response.StatusCode, response);
        }

        // UPDATE MAPPING
        [HttpPut("Update")]
        [Authorize(Roles = "Admin,Vendor")]
        public async Task<IActionResult> Update(
            [FromBody] UpdatePropertyEventMappingDto dto,
            CancellationToken ct)
        {
            var response = await _services.UpdateAsync(
                dto, GetUserId(), ct);

            return StatusCode((int)response.StatusCode, response);
        }

        // UPDATE APPROVAL STATUS
        [HttpPut("UpdateApprovalStatus")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateApprovalStatus(
            [FromBody] UpdateEventApprovalDto dto,
            CancellationToken ct)
        {
            var response = await _services.UpdateApprovalStatusAsync(
                dto, GetUserId(), ct);

            return StatusCode((int)response.StatusCode, response);
        }

        // GET BY ID
        [HttpGet("GetById/{id:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(
            long id,
            CancellationToken ct)
        {
            var response = await _services.GetByIdAsync(id, ct);

            return StatusCode((int)response.StatusCode, response);
        }

        // GET LIST
        [HttpGet("GetList")]
        [AllowAnonymous]
        public async Task<IActionResult> GetList(
            [FromQuery] PaginationRequestDto request,
            [FromQuery] long? propertyId,
            [FromQuery] long? eventZoneId,
            [FromQuery] string? approvalStatus,
            CancellationToken ct)
        {
            var response = await _services.GetListAsync(
                request,
                propertyId,
                eventZoneId,
                approvalStatus,
                ct);

            return StatusCode((int)response.StatusCode, response);
        }
    }
}
