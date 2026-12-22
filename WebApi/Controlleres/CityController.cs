using Application.Common.Pagination;
using Application.Common.SystemMessage;
using Application.Features.Cities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres
{
    [ApiController]
    [Route("api/[controller]")]
    public class CityController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CityController(IMediator mediator) => _mediator = mediator;

        [HttpGet, AllowAnonymous]
        public async Task<IActionResult> GetAll(
            [FromQuery] PagedRequest request, [FromQuery] int? stateId, CancellationToken ct)
            => Ok(await _mediator.Send(new GetCitiesQuery(request, stateId), ct));

        [HttpGet("{id:int}"), AllowAnonymous]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
            => Ok(await _mediator.Send(new GetCityByIdQuery(id), ct));

        [HttpPost, Authorize]
        public async Task<IActionResult> Create([FromBody] CityRequest request, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateCityCommand(request), ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { message = AppMessages.RecordCreated, id });
        }

        [HttpPut("{id:int}"), Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] CityRequest request, CancellationToken ct)
        {
            await _mediator.Send(new UpdateCityCommand(id, request), ct);
            return Ok(new { message = AppMessages.RecordUpdated });
        }

        [HttpDelete("{id:int}"), Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteCityCommand(id), ct);
            return Ok(new { message = AppMessages.RecordDeleted });
        }
    }
}
