using Application.Dtos.Common;
using Application.Dtos.Price;
using Application.Interface.Services.Price;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres.Price
{
    [Route("api/admin/rate-plan")]
    [ApiController]
    [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
    public class AdminRatePlanController : ControllerBase
    {

        private readonly IRatePlanService _service;
        public AdminRatePlanController(IRatePlanService service) => _service = service;

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] SaveRatePlanDto dto, CancellationToken ct) =>
            Send(await _service.CreateAsync(dto, null, ct));

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] PaginationRequestDto dto, [FromQuery] int? roomTypeId, [FromQuery] int? propertyId, [FromQuery] string? search, CancellationToken ct) =>
            Send(await _service.GetListAsync(dto, null, false, roomTypeId, propertyId, search, ct));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
            Send(await _service.GetByIdAsync(id, null, false, ct));

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SaveRatePlanDto dto, CancellationToken ct) =>
            Send(await _service.UpdateAsync(id, dto, null, ct));

        [HttpPatch("update-status/{id:int}")]
        public async Task<IActionResult> UpdateStatus(int id, CancellationToken ct) =>
            Send(await _service.UpdateStatusAsync(id, null, ct));

        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }

    [Route("api/vendor/rate-plan")]
    [ApiController]
    [Authorize]
    public class VendorRatePlanController : ControllerBase
    {
        private readonly IRatePlanService _service;
        public VendorRatePlanController(IRatePlanService service) => _service = service;

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] SaveRatePlanDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.CreateAsync(dto, UserId, ct));
        }

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] PaginationRequestDto dto, [FromQuery] int? roomTypeId, [FromQuery] int? propertyId, [FromQuery] string? search, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetListAsync(dto, UserId, false, roomTypeId, propertyId, search, ct));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetByIdAsync(id, UserId, false, ct));
        }

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SaveRatePlanDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateAsync(id, dto, UserId, ct));
        }

        [HttpPatch("update-status/{id:int}")]
        public async Task<IActionResult> UpdateStatus(int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.UpdateStatusAsync(id, UserId, ct));
        }

        private string? UserId => User.FindFirstValue("sub");
        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }

    [Route("api/customer/rate-plan")]
    [ApiController]
    [Authorize]
    public class CustomerRatePlanController : ControllerBase
    {
        private readonly IRatePlanService _service;
        public CustomerRatePlanController(IRatePlanService service) => _service = service;

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] PaginationRequestDto dto, [FromQuery] int? roomTypeId, [FromQuery] int? propertyId, [FromQuery] string? search, CancellationToken ct) =>
            Send(await _service.GetListAsync(dto, null, true, roomTypeId, propertyId, search, ct));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
            Send(await _service.GetByIdAsync(id, null, true, ct));

        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);

    }
}
