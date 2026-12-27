using Application.Common.Pagination;
using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Geography;
using Application.Features.Countries;
using Application.Interface.Services.GeoGraphy;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountryController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IGeographyServices _geographyServices;


        public CountryController(IMediator mediator, IGeographyServices geographyServices)
        {
            _mediator = mediator;
            _geographyServices = geographyServices;
        }


        [HttpPost("Create-Country")]
        [Authorize]
        public async Task<IActionResult> CreateCountry([FromBody] CreateCountryDto dto , CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _geographyServices.CreateCountryAsync(dto, userId, ct);
            return StatusCode((int)res.StatusCode, res);
        }


        [HttpPost("Update-Country")]
        [Authorize]
        public async Task<IActionResult> UpdateCountry([FromBody] UpdateCountryDto dto , CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _geographyServices.UpdateCountryAsync(dto, userId, ct);
            return StatusCode((int)res.StatusCode, res);
        }


        [HttpPost("Update-Status-Country")]
        [Authorize]
        public async Task<IActionResult> UpdateStatusCountry([FromQuery]  int Id , CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _geographyServices.UpdateStatusCountryAsync(Id, userId, ct);
            return StatusCode((int)res.StatusCode, res);
        }

        [HttpPost("Get-ById-Country")]
        [Authorize]
        public async Task<IActionResult> GetByIdCountry([FromQuery]  int Id , CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _geographyServices.GetByIdCountryAsync(Id, ct);
            return StatusCode((int)res.StatusCode, res);
        }

        [HttpPost("Get-List-Country")]
        [Authorize]
        public async Task<IActionResult> GetListCountry([FromQuery]  PaginationRequestDto dto , CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _geographyServices.GetListCountryAsync(dto, ct);
            return StatusCode((int)res.StatusCode, res);
        }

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
