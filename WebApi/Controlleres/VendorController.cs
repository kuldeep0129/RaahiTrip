using Application.Common.Pagination;
using Application.Common.SystemMessage;
using Application.Features.Vendor.Commands;
using Application.Features.Vendor.Queries;
using Domain.Common.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VendorController : ControllerBase
    {
        private const string AdminRoles = AppRoles.SuperAdmin + "," + AppRoles.Admin;
        private readonly IMediator _mediator;

        public VendorController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VendorRequest request, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateVendorCommand(request), ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { Message = AppMessages.RecordCreated, Id = id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] VendorRequest request, CancellationToken ct)
        {
            await _mediator.Send(new UpdateVendorCommand(id, request), ct);
            return Ok(new { Message = AppMessages.RecordUpdated });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteVendorCommand(id), ct);
            return Ok(new { Message = AppMessages.RecordDeleted });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
            => Ok(await _mediator.Send(new GetVendorByIdQuery(id), ct));

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PagedRequest request, [FromQuery] string? approvalStatus, CancellationToken ct)
            => Ok(await _mediator.Send(new GetVendorsQuery(request, approvalStatus), ct));

        [HttpPatch("{id:int}/approval")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateApproval(int id, [FromQuery] string status, CancellationToken ct)
        {
            await _mediator.Send(new UpdateVendorApprovalCommand(id, status), ct);
            return Ok(new { Message = AppMessages.RecordUpdated });
        }
    }
}
