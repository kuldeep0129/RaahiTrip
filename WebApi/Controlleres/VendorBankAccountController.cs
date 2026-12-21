using Application.Common.Pagination;
using Application.Common.SystemMessage;
using Application.Features.VendorBankAccount.Commands;
using Application.Features.VendorBankAccount.Queries;
using Domain.Common.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VendorBankAccountController : ControllerBase
    {
        private const string AdminRoles = AppRoles.SuperAdmin + "," + AppRoles.Admin;
        private readonly IMediator _mediator;

        public VendorBankAccountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VendorBankAccountRequest request, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateVendorBankAccountCommand(request), ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { Message = AppMessages.RecordCreated, Id = id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] VendorBankAccountRequest request, CancellationToken ct)
        {
            await _mediator.Send(new UpdateVendorBankAccountCommand(id, request), ct);
            return Ok(new { Message = AppMessages.RecordUpdated });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteVendorBankAccountCommand(id), ct);
            return Ok(new { Message = AppMessages.RecordDeleted });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
            => Ok(await _mediator.Send(new GetVendorBankAccountByIdQuery(id), ct));

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PagedRequest request, [FromQuery] string? userId, CancellationToken ct)
            => Ok(await _mediator.Send(new GetVendorBankAccountsQuery(request, userId), ct));

        [HttpPatch("{id:int}/verify")]
        [Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Verify(int id, [FromQuery] bool isVerified, CancellationToken ct)
        {
            await _mediator.Send(new VerifyVendorBankAccountCommand(id, isVerified), ct);
            return Ok(new { Message = AppMessages.RecordUpdated });
        }
    }
}
