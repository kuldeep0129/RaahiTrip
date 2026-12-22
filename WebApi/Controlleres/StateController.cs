using Application.Common.Pagination;
using Application.Common.SystemMessage;
using Application.Features.States;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres
{
    [ApiController]
    [Route("api/[controller]")]
    public class StateController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StateController(IMediator mediator) => _mediator = mediator;

        [HttpGet, AllowAnonymous]
        public async Task<IActionResult> GetAll(
            [FromQuery] PagedRequest request, [FromQuery] int? countryId, CancellationToken ct)
            => Ok(await _mediator.Send(new GetStatesQuery(request, countryId), ct));

        [HttpGet("{id:int}"), AllowAnonymous]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
            => Ok(await _mediator.Send(new GetStateByIdQuery(id), ct));

        [HttpPost, Authorize]
        public async Task<IActionResult> Create([FromBody] StateRequest request, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateStateCommand(request), ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { message = AppMessages.RecordCreated, id });
        }

        [HttpPut("{id:int}"), Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] StateRequest request, CancellationToken ct)
        {
            await _mediator.Send(new UpdateStateCommand(id, request), ct);
            return Ok(new { message = AppMessages.RecordUpdated });
        }

        [HttpDelete("{id:int}"), Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteStateCommand(id), ct);
            return Ok(new { message = AppMessages.RecordDeleted });
        }
    }
}
