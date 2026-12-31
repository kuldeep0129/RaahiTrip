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
    [Route("api/admin/rate-plan-daily-price")]
    [ApiController]
    [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
    public class AdminRatePlanDailyPriceController : ControllerBase
    {
        private readonly IRatePlanDailyPriceService _service;
        public AdminRatePlanDailyPriceController(IRatePlanDailyPriceService service) => _service = service;

        [HttpPost("bulk-create")]
        public async Task<IActionResult> BulkCreate([FromBody] DailyPriceRangeDto dto, CancellationToken ct) =>
            Send(await _service.BulkCreateAsync(dto, null, ct));

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] PaginationRequestDto dto, [FromQuery] int? ratePlanId, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, CancellationToken ct) =>
            Send(await _service.GetListAsync(dto, ratePlanId, fromDate, toDate, null, ct));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
            Send(await _service.GetByIdAsync(id, null, ct));

        [HttpPut("bulk-update")]
        public async Task<IActionResult> BulkUpdate([FromBody] DailyPriceRangeDto dto, CancellationToken ct) =>
            Send(await _service.BulkUpdateAsync(dto, null, ct));

        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }

    [Route("api/vendor/rate-plan-daily-price")]
    [ApiController]
    [Authorize]
    public class VendorRatePlanDailyPriceController : ControllerBase
    {
        private readonly IRatePlanDailyPriceService _service;
        public VendorRatePlanDailyPriceController(IRatePlanDailyPriceService service) => _service = service;

        [HttpPost("bulk-create")]
        public async Task<IActionResult> BulkCreate([FromBody] DailyPriceRangeDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.BulkCreateAsync(dto, UserId, ct));
        }

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] PaginationRequestDto dto, [FromQuery] int? ratePlanId, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetListAsync(dto, ratePlanId, fromDate, toDate, UserId, ct));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetByIdAsync(id, UserId, ct));
        }

        [HttpPut("bulk-update")]
        public async Task<IActionResult> BulkUpdate([FromBody] DailyPriceRangeDto dto, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.BulkUpdateAsync(dto, UserId, ct));
        }

        private string? UserId => User.FindFirstValue("sub");
        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }

    [Route("api/customer/rate-plan-daily-price")]
    [ApiController]
    [Authorize]
    public class CustomerRatePlanDailyPriceController : ControllerBase
    {
        private readonly IRatePlanDailyPriceService _service;
        public CustomerRatePlanDailyPriceController(IRatePlanDailyPriceService service) => _service = service;

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] PaginationRequestDto dto, [FromQuery] int ratePlanId, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, CancellationToken ct) =>
            Send(await _service.GetAvailableAsync(dto, ratePlanId, fromDate, toDate, ct));

        [HttpGet("calculate")]
        public async Task<IActionResult> Calculate([FromQuery] int ratePlanId, [FromQuery] DateTime checkInDate, [FromQuery] DateTime checkOutDate, [FromQuery] int adults, [FromQuery] int children, CancellationToken ct) =>
            Send(await _service.CalculateAsync(ratePlanId, checkInDate, checkOutDate, adults, children, ct));

        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);

    }
}
