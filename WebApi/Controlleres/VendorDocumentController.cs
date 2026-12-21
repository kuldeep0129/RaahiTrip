using Application.Common.Pagination;
using Application.Common.SystemMessage;
using Application.Features.VendorDocument.Commands;
using Application.Features.VendorDocument.Queries;
using Domain.Common.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VendorDocumentController : ControllerBase
    {
        private const string AdminRoles = AppRoles.SuperAdmin + "," + AppRoles.Admin;
        private readonly IMediator _mediator;

        public VendorDocumentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VendorDocumentRequest request, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateVendorDocumentCommand(request), ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { Message = AppMessages.RecordCreated, Id = id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] VendorDocumentRequest request, CancellationToken ct)
        {
            await _mediator.Send(new UpdateVendorDocumentCommand(id, request), ct);
            return Ok(new { Message = AppMessages.RecordUpdated });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteVendorDocumentCommand(id), ct);
            return Ok(new { Message = AppMessages.RecordDeleted });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
            => Ok(await _mediator.Send(new GetVendorDocumentByIdQuery(id), ct));

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PagedRequest request, [FromQuery] string? userId, [FromQuery] string? verificationStatus, CancellationToken ct)
            => Ok(await _mediator.Send(new GetVendorDocumentsQuery(request, userId, verificationStatus), ct));

        [HttpPatch("{id:int}/verify")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Verify(int id, [FromQuery] string status, CancellationToken ct)
        {
            await _mediator.Send(new VerifyVendorDocumentCommand(id, status), ct);
            return Ok(new { Message = AppMessages.RecordUpdated });
        }
    }
}
