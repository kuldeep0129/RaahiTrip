using Application.Common.Pagination;
using Application.Dtos.Common;
using Application.Dtos.Geography;
using Application.Features.States;
using Application.Interface.Services.GeoGraphy;
using Domain.Common.Constants;
using Domain.Common.ConstrantEnums;
using Infrastructure.Services.Geography;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeographyController : ControllerBase
    {
        private const string AdminRoles = AppRoles.SuperAdmin + "," + AppRoles.Admin;
        private readonly IGeographyServices _service;
        private readonly IMediator _mediator;
        private const long MaxRequest = 51 * 1024 * 1024;
        public GeographyController(IMediator mediator,  IGeographyServices service)
        {
            _mediator = mediator;
            _service = service;
        }



        #region Country


        [HttpPost("Create-Country")]
        [Authorize]
        public async Task<IActionResult> CreateCountry([FromBody] CreateCountryDto dto, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.CreateCountryAsync(dto, userId, ct);
            return StatusCode((int)res.StatusCode, res);
        }


        [HttpPost("Update-Country")]
        [Authorize]
        public async Task<IActionResult> UpdateCountry([FromBody] UpdateCountryDto dto, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.UpdateCountryAsync(dto, userId, ct);
            return StatusCode((int)res.StatusCode, res);
        }


        [HttpPost("Update-Status-Country")]
        [Authorize]
        public async Task<IActionResult> UpdateStatusCountry([FromQuery] int Id, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.UpdateStatusCountryAsync(Id, userId, ct);
            return StatusCode((int)res.StatusCode, res);
        }

        [HttpPost("Get-ById-Country")]
        [Authorize]
        public async Task<IActionResult> GetByIdCountry([FromQuery] int Id, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.GetByIdCountryAsync(Id, ct);
            return StatusCode((int)res.StatusCode, res);
        }

        [HttpPost("Get-List-Country")]
        [Authorize]
        public async Task<IActionResult> GetListCountry([FromQuery] PaginationRequestDto dto, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.GetListCountryAsync(dto, ct);
            return StatusCode((int)res.StatusCode, res);
        }



        #endregion

        #region State

        [HttpPost("Create-State"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Create([FromBody] CreateStateDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.CreateStateAsync(dto, UserId, ct));
        }

        [HttpPost("Update-State"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Update([FromBody] UpdateStateDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateStateAsync(dto, UserId, ct));
        }

        [HttpPost("Update-Status-State"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateStatus([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateStatusStateAsync(id, UserId, ct));
        }

        [HttpPost("Get-ById-State"), Authorize]
        public async Task<IActionResult> GetByIdState([FromQuery] int id, CancellationToken ct) =>
            Send(await _service.GetByIdStateAsync(id, ct));

        [HttpPost("Get-List-State"), Authorize]
        public async Task<IActionResult> GetPublicListState([FromQuery] PaginationRequestDto dto, [FromQuery] int? countryId, CancellationToken ct) =>
            Send(await _service.GetListStateAsync(dto, countryId, ct));

        // Public dropdowns ke liye
        [HttpGet("Public-Get-State-List"), AllowAnonymous]
        public async Task<IActionResult> GetStateList([FromQuery] PagedRequest request, [FromQuery] int? countryId, CancellationToken ct) =>
            Ok(await _mediator.Send(new GetStatesQuery(request, countryId), ct));

        [HttpGet("Public-State-ById/{id:int}"), AllowAnonymous]
        public async Task<IActionResult> GetPublicStateById(int id, CancellationToken ct) =>
            Ok(await _mediator.Send(new GetStateByIdQuery(id), ct));

        #endregion

        #region City
        [HttpPost("Create-City"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Create([FromBody] CreateCityDto dto, CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            return Send(await _service.CreateCityAsync(dto, userId, ct));
        }

        [HttpPost("Update-City"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Update([FromBody] UpdateCityDto dto, CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            return Send(await _service.UpdateCityAsync(dto, userId, ct));
        }

        [HttpPost("Update-Status-City"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateStatusCity([FromQuery] int id, CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            return Send(await _service.UpdateStatusCityAsync(id, userId, ct));
        }

        [HttpPost("Get-ById-City"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetByIdCity([FromQuery] int id, CancellationToken ct) =>
         Send(await _service.GetByIdCityAsync(id, false, ct));

        [HttpPost("Get-List-City"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetListCity([FromQuery] PaginationRequestDto dto, [FromQuery] int? stateId, [FromQuery] string? search, CancellationToken ct) =>
            Send(await _service.GetListCityAsync(dto, stateId, search, ct));

        // ---------- Public: sirf active cities ----------
        [HttpGet("Public-City-List"), AllowAnonymous]
        public async Task<IActionResult> PublicList([FromQuery] PaginationRequestDto dto, [FromQuery] int? stateId, [FromQuery] string? search, CancellationToken ct)
        {
            dto.Type = EntityStatusType.Active;
            return Send(await _service.GetListCityAsync(dto, stateId, search, ct));
        }

        [HttpGet("Public-City-ById/{id:int}"), AllowAnonymous]
        public async Task<IActionResult> PublicById(int id, CancellationToken ct) =>
            Send(await _service.GetByIdCityAsync(id, true, ct));

        #endregion

        #region Destination
        [HttpPost("Create-Destination"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Create([FromBody] CreateDestinationDto dto, CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            return Send(await _service.CreateDestinationAsync(dto, userId, ct));
        }

        [HttpPost("Update-Destination"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> Update([FromBody] UpdateDestinationDto dto, CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            return Send(await _service.UpdateDestinationAsync(dto, userId, ct));
        }

        [HttpPost("Update-Status-Destination"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateStatusDestination([FromQuery] int id, CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            return Send(await _service.UpdateStatusDestinationAsync(id, userId, ct));
        }

        [HttpPost("Get-ById-Destination"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetByIdDestination([FromQuery] int id, CancellationToken ct) =>
            Send(await _service.GetByIdDestinationAsync(id, false, ct));

        [HttpPost("Get-List-Destination"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetListDestination([FromQuery] PaginationRequestDto dto, [FromQuery] int? cityId, [FromQuery] int? parentId, [FromQuery] string? search, CancellationToken ct) =>
            Send(await _service.GetListDestinationAsync(dto, cityId, parentId, search, ct));

        // ---------- Public: sirf active destinations ----------
        [HttpGet("public-Destination-List"), AllowAnonymous]
        public async Task<IActionResult> PublicList([FromQuery] PaginationRequestDto dto, [FromQuery] int? cityId, [FromQuery] int? parentId, [FromQuery] string? search, CancellationToken ct)
        {
            dto.Type = EntityStatusType.Active;
            return Send(await _service.GetListDestinationAsync(dto, cityId, parentId, search, ct));
        }

        [HttpGet("public-Destination-GetById/{id:int}"), AllowAnonymous]
        public async Task<IActionResult> PublicByIdDestination(int id, CancellationToken ct) =>
            Send(await _service.GetByIdDestinationAsync(id, true, ct));

        #endregion

        #region DestinationMedia

        [HttpPost("Create-DestinationMedia"), Authorize(Roles = AdminRoles)]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(MaxRequest), RequestFormLimits(MultipartBodyLengthLimit = MaxRequest)]
        public async Task<IActionResult> Create([FromForm] int destinationId, [FromForm] int? displayOrder, IFormFile file, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();

            await using var stream = file.OpenReadStream();
            return Send(await _service.CreateDestinationMediaAsync(destinationId, displayOrder, stream, file.Length, UserId, ct));
        }

        [HttpPost("Upload-DestinationMedia"), Authorize(Roles = AdminRoles)]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(MaxRequest), RequestFormLimits(MultipartBodyLengthLimit = MaxRequest)]
        public Task<IActionResult> UploadDestinationMedia([FromForm] int destinationId, IFormFile file, CancellationToken ct) =>
               Create(destinationId, null, file, ct);

        [HttpPost("Update-DestinationMedia"), Authorize(Roles = AdminRoles)]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(MaxRequest), RequestFormLimits(MultipartBodyLengthLimit = MaxRequest)]
        public async Task<IActionResult> UpdateDestinationMedia([FromForm] UpdateDestinationMediaDto dto, IFormFile? file, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();

            await using var stream = file?.OpenReadStream();
            return Send(await _service.UpdateDestinationMediaAsync(dto, stream, UserId, ct));
        }

        [HttpPost("Update-Status-DestinationMedia"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> UpdateStatusDestinationMedia([FromQuery] int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateStatusDestinationMediaAsync(id, UserId, ct));
        }

        [HttpPost("Delete-DestinationMedia"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> DeleteDestinationMedia([FromQuery] int id, CancellationToken ct) =>
            Send(await _service.DeleteDestinationMediaAsync(id, ct));

        [HttpPost("Get-ById-DestinationMedia"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetByIdDestinationMedia([FromQuery] int id, CancellationToken ct) =>
            Send(await _service.GetByIdDestinationMediaAsync(id, false, ct));

        [HttpPost("Get-List-DestinationMedia"), Authorize(Roles = AdminRoles)]
        public async Task<IActionResult> GetListDestinationMedia([FromQuery] PaginationRequestDto dto, [FromQuery] int? destinationId, [FromQuery] string? mediaType, CancellationToken ct) =>
            Send(await _service.GetListDestinationMediaAsync(dto, destinationId, mediaType, ct));

        // ---------- Public: sirf active media ----------
        [HttpGet("public-DestinationMedia-List"), AllowAnonymous]
        public async Task<IActionResult> PublicListDestinationMedia([FromQuery] PaginationRequestDto dto, [FromQuery] int? destinationId, [FromQuery] string? mediaType, CancellationToken ct)
        {
            dto.Type = EntityStatusType.Active;
            return Send(await _service.GetListDestinationMediaAsync(dto, destinationId, mediaType, ct));
        }

        [HttpGet("public-DestinationMedia-GetById/{id:int}"), AllowAnonymous]
        public async Task<IActionResult> PublicDestinationMediaById(int id, CancellationToken ct) =>
            Send(await _service.GetByIdDestinationMediaAsync(id, true, ct));

        #endregion

        #region Common 
        private string? UserId => User.FindFirstValue("sub");
        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
        #endregion
    }
}
