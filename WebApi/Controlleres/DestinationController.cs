using Application.Common.Pagination;
using Application.Common.SystemMessage;
using Application.Features.Destinations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres
{
    [ApiController]
    [Route("api/[controller]")]
    public class DestinationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DestinationController(IMediator mediator) => _mediator = mediator;

        [HttpGet, AllowAnonymous]
        public async Task<IActionResult> GetAll(
            [FromQuery] PagedRequest request,
            [FromQuery] int? cityId,
            [FromQuery] int? parentDestinationId,
            [FromQuery] bool rootOnly,
            CancellationToken ct)
            => Ok(await _mediator.Send(
                new GetDestinationsQuery(request, cityId, parentDestinationId, rootOnly), ct));

        [HttpGet("{id:int}"), AllowAnonymous]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
            => Ok(await _mediator.Send(new GetDestinationByIdQuery(id), ct));

        [HttpPost, Authorize]
        public async Task<IActionResult> Create([FromBody] DestinationRequest request, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateDestinationCommand(request), ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { message = AppMessages.RecordCreated, id });
        }

        [HttpPut("{id:int}"), Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] DestinationRequest request, CancellationToken ct)
        {
            await _mediator.Send(new UpdateDestinationCommand(id, request), ct);
            return Ok(new { message = AppMessages.RecordUpdated });
        }

        [HttpDelete("{id:int}"), Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteDestinationCommand(id), ct);
            return Ok(new { message = AppMessages.RecordDeleted });
        }
    }
}
