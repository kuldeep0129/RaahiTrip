using Application.Common.Pagination;
using Application.Common.SystemMessage;
using Application.Features.Countries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CountryController(IMediator mediator) => _mediator = mediator;

        [HttpGet, AllowAnonymous]
        public async Task<IActionResult> GetAll([FromQuery] PagedRequest request, CancellationToken ct)
            => Ok(await _mediator.Send(new GetCountriesQuery(request), ct));

        [HttpGet("{id:int}"), AllowAnonymous]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
            => Ok(await _mediator.Send(new GetCountryByIdQuery(id), ct));

        [HttpPost, Authorize]
        public async Task<IActionResult> Create([FromBody] CountryRequest request, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateCountryCommand(request), ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { message = AppMessages.RecordCreated, id });
        }

        [HttpPut("{id:int}"), Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] CountryRequest request, CancellationToken ct)
        {
            await _mediator.Send(new UpdateCountryCommand(id, request), ct);
            return Ok(new { message = AppMessages.RecordUpdated });
        }

        [HttpDelete("{id:int}"), Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteCountryCommand(id), ct);
            return Ok(new { message = AppMessages.RecordDeleted });
        }
    }
}
