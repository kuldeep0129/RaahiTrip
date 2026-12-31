using Application.Dtos.Common;
using Application.Dtos.Events;
using Application.Interface.Services.Events;
using Domain.Common.Constants;
using Domain.Common.ConstrantEnums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventZoneController : ControllerBase
    {
        private const string AdminRoles =
            AppRoles.SuperAdmin + "," + AppRoles.Admin;

        private readonly IEventZoneServices _service;

        public EventZoneController(IEventZoneServices service)
        {
            _service = service;
        }

        // CREATE EVENT ZONE
        [HttpPost("Create-EventZone")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Create(
            [FromBody] CreateEventZoneDto dto,
            CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            return Send(await _service.CreateAsync(dto, userId, ct));
        }

        // UPDATE EVENT ZONE
        [HttpPost("Update-EventZone")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Update(
            [FromBody] UpdateEventZoneDto dto,
            CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            return Send(await _service.UpdateAsync(dto, userId, ct));
        }

        // ACTIVE / INACTIVE EVENT ZONE
        [HttpPost("Update-Status-EventZone")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateStatus(
            [FromQuery] long id,
            CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            return Send(
                await _service.UpdateStatusAsync(id, userId, ct));
        }

        // GET EVENT ZONE BY ID
        [HttpPost("Get-ById-EventZone")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetById(
            [FromQuery] long id,
            CancellationToken ct)
        {
            return Send(
                await _service.GetByIdAsync(id, false, ct));
        }

        // GET EVENT ZONE LIST
        [HttpPost("Get-List-EventZone")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetList(
            [FromQuery] PaginationRequestDto dto,
            [FromQuery] long? eventId,
            [FromQuery] string? search,
            CancellationToken ct)
        {
            return Send(
                await _service.GetListAsync(
                    dto, eventId, search, ct));
        }

        // PUBLIC EVENT ZONE LIST
        [HttpGet("Public-EventZone-List")]
        [AllowAnonymous]
        public async Task<IActionResult> PublicList(
            [FromQuery] PaginationRequestDto dto,
            [FromQuery] long? eventId,
            [FromQuery] string? search,
            CancellationToken ct)
        {
            dto.Type = EntityStatusType.Active;

            return Send(
                await _service.GetListAsync(
                    dto, eventId, search, ct));
        }

        // PUBLIC EVENT ZONE BY ID
        [HttpGet("Public-EventZone-GetById/{id:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> PublicById(
            long id,
            CancellationToken ct)
        {
            return Send(
                await _service.GetByIdAsync(id, true, ct));
        }

        private IActionResult Send(ApiResponse<object> res)
        {
            return StatusCode(res.StatusCode!.Value, res);
        }
    }
}