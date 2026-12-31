using Application.Dtos.Booking;
using Application.Dtos.Common;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{

    [Route("api/admin/bookings")]
    [ApiController]
    [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
    public class AdminBookingController : ControllerBase
    {
        private readonly IBookingService _service;
        public AdminBookingController(IBookingService service) => _service = service;

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] PaginationRequestDto dto, [FromQuery] BookingFilterDto filter, CancellationToken ct) =>
            Send(await _service.GetListAsync(dto, filter, null, false, ct));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
            Send(await _service.GetAsync(id, null, null, null, ct));

        [HttpGet("booking-number/{bookingNumber}")]
        public async Task<IActionResult> GetByNumber(string bookingNumber, CancellationToken ct) =>
            Send(await _service.GetAsync(null, bookingNumber, null, null, ct));

        [HttpPatch("update-status/{id:int}")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateBookingStatusDto dto, CancellationToken ct) =>
            Send(await _service.UpdateStatusAsync(id, dto, User.FindFirst("sub")!.Value, ct));

        [HttpPatch("update-active-status/{id:int}")]
        public async Task<IActionResult> UpdateActiveStatus(int id, CancellationToken ct) =>
            Send(await _service.UpdateActiveStatusAsync(id, ct));

        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);

    }
}
