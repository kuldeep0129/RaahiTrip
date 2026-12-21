using Application.Common.Pagination;
using Application.Common.SystemMessage;
using Application.Features.VendorCommissionSetting.Commands;
using Application.Features.VendorCommissionSetting.Queries;
using Domain.Common.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VendorCommissionSettingController : ControllerBase
    {
        private const string AdminRoles = AppRoles.SuperAdmin + "," + AppRoles.Admin;
        private readonly IMediator _mediator;

        public VendorCommissionSettingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Create([FromBody] VendorCommissionSettingRequest request, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateVendorCommissionSettingCommand(request), ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { Message = AppMessages.RecordCreated, Id = id });
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Update(int id, [FromBody] VendorCommissionSettingRequest request, CancellationToken ct)
        {
            await _mediator.Send(new UpdateVendorCommissionSettingCommand(id, request), ct);
            return Ok(new { Message = AppMessages.RecordUpdated });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteVendorCommissionSettingCommand(id), ct);
            return Ok(new { Message = AppMessages.RecordDeleted });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
            => Ok(await _mediator.Send(new GetVendorCommissionSettingByIdQuery(id), ct));

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PagedRequest request, [FromQuery] string? userId, CancellationToken ct)
            => Ok(await _mediator.Send(new GetVendorCommissionSettingsQuery(request, userId), ct));
    }
}
