using Application.Common.Pagination;
using Application.Common.SystemMessage;
using Application.Features.DestinationMedia;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres
{
    [ApiController]
    [Route("api/[controller]")]
    public class DestinationMediaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DestinationMediaController(IMediator mediator) => _mediator = mediator;

        [HttpGet, AllowAnonymous]
        public async Task<IActionResult> GetAll(
            [FromQuery] PagedRequest request,
            [FromQuery] int? destinationId,
            [FromQuery] string? mediaType,
            CancellationToken ct)
            => Ok(await _mediator.Send(
                new GetDestinationMediaQuery(request, destinationId, mediaType), ct));

        [HttpGet("{id:int}"), AllowAnonymous]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
            => Ok(await _mediator.Send(new GetDestinationMediaByIdQuery(id), ct));

        [HttpPost, Authorize]
        public async Task<IActionResult> Create([FromBody] DestinationMediaRequest request, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateDestinationMediaCommand(request), ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { message = AppMessages.RecordCreated, id });
        }

        [HttpPut("{id:int}"), Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] DestinationMediaRequest request, CancellationToken ct)
        {
            await _mediator.Send(new UpdateDestinationMediaCommand(id, request), ct);
            return Ok(new { message = AppMessages.RecordUpdated });
        }

        [HttpDelete("{id:int}"), Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteDestinationMediaCommand(id), ct);
            return Ok(new { message = AppMessages.RecordDeleted });
        }
    }
}
