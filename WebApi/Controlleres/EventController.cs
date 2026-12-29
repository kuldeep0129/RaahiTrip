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
    public class EventController : ControllerBase
    {
        private const string AdminRoles = AppRoles.SuperAdmin + "," + AppRoles.Admin;
        private readonly IEventServices _service;

        public EventController(IEventServices service) => _service = service;

        [HttpPost("Create-Event"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Create([FromBody] CreateEventDto dto, CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            return Send(await _service.CreateAsync(dto, userId, ct));
        }

        [HttpPost("Update-Event"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Update([FromBody] UpdateEventDto dto, CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            return Send(await _service.UpdateAsync(dto, userId, ct));
        }

        [HttpPost("Update-Status-Event"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateStatus([FromQuery] long id, CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            return Send(await _service.UpdateStatusAsync(id, userId, ct));
        }

        [HttpPost("Get-ById-Event"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetById([FromQuery] long id, CancellationToken ct) =>
            Send(await _service.GetByIdAsync(id, false, ct));

        [HttpPost("Get-List-Event"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetList([FromQuery] PaginationRequestDto dto, [FromQuery] int? destinationId, [FromQuery] string? search, CancellationToken ct) =>
            Send(await _service.GetListAsync(dto, destinationId, search, ct));

        [HttpGet("public-Event-List"), AllowAnonymous]
        public async Task<IActionResult> PublicList([FromQuery] PaginationRequestDto dto, [FromQuery] int? destinationId, [FromQuery] string? search, CancellationToken ct)
        {
            dto.Type = EntityStatusType.Active;
            return Send(await _service.GetListAsync(dto, destinationId, search, ct));
        }

        [HttpGet("public-Event-GetById/{id:long}"), AllowAnonymous]
        public async Task<IActionResult> PublicById(long id, CancellationToken ct) =>
            Send(await _service.GetByIdAsync(id, true, ct));

        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }
}