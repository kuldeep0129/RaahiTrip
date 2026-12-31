// Path: WebApi/Controlleres/CancellationPolicyControllers.cs
using Application.Common.Model;
using Application.Dtos.Common;
using Application.Dtos.Price;
using Application.Interface.Services.Price;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres
{
    [Route("api/admin/cancellation-policy")]
    [ApiController]
    [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
    public class AdminCancellationPolicyController : ControllerBase
    {
        private readonly ICancellationPolicyService _service;
        public AdminCancellationPolicyController(ICancellationPolicyService service) => _service = service;

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] SaveCancellationPolicyDto dto, CancellationToken ct) =>
            Send(await _service.CreateAsync(dto, ct));

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] PaginationRequestDto dto, [FromQuery] string? search, CancellationToken ct) =>
            Send(await _service.GetListAsync(dto, search, false, ct));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
            Send(await _service.GetByIdAsync(id, false, ct));

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SaveCancellationPolicyDto dto, CancellationToken ct) =>
            Send(await _service.UpdateAsync(id, dto, ct));

        [HttpPatch("update-status/{id:int}")]
        public async Task<IActionResult> UpdateStatus(int id, CancellationToken ct) =>
            Send(await _service.UpdateStatusAsync(id, ct));

        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }

    [Route("api/vendor/cancellation-policy")]
    [ApiController]
    [Authorize]
    public class VendorCancellationPolicyController : ControllerBase
    {
        private readonly ICancellationPolicyService _service;
        public VendorCancellationPolicyController(ICancellationPolicyService service) => _service = service;

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] PaginationRequestDto dto, [FromQuery] string? search, CancellationToken ct) =>
            Send(await _service.GetListAsync(dto, search, true, ct));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
            Send(await _service.GetByIdAsync(id, true, ct));

        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }

    [Route("api/customer/cancellation-policy")]
    [ApiController]
    [Authorize]
    public class CustomerCancellationPolicyController : ControllerBase
    {
        private readonly ICancellationPolicyService _service;
        public CustomerCancellationPolicyController(ICancellationPolicyService service) => _service = service;

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
            Send(await _service.GetByIdAsync(id, true, ct));

        [HttpGet("booking/{bookingId:int}")]
        public async Task<IActionResult> GetByBooking(int bookingId, CancellationToken ct)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            return Send(await _service.GetByBookingAsync(bookingId, userId, ct));
        }

        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }
}
