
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
    public class EventDateRuleController : ControllerBase
    {
        private readonly IEventDateRuleServices _services;

        public EventDateRuleController(
            IEventDateRuleServices services)
        {
            _services = services;
        }

        private string GetUserId()
        {
            return User.FindFirstValue("sub")
                ?? User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? string.Empty;
        }

        // CREATE
        [HttpPost("Create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] CreateEventDateRuleDto dto,
            CancellationToken ct)
        {
            var response = await _services.CreateAsync(
                dto, GetUserId(), ct);

            return StatusCode((int)response.StatusCode, response);
        }

        // UPDATE
        [HttpPut("Update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            [FromBody] UpdateEventDateRuleDto dto,
            CancellationToken ct)
        {
            var response = await _services.UpdateAsync(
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
            [FromQuery] long? eventId,
            [FromQuery] string? ruleType,
            CancellationToken ct)
        {
            var response = await _services.GetListAsync(
                request,
                eventId,
                ruleType,
                ct);

            return StatusCode((int)response.StatusCode, response);
        }
    }
}
