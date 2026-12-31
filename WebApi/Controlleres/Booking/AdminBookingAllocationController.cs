using Application.Dtos.Booking;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/admin/booking-allocations")]
    [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
    public class AdminBookingAllocationController : BookingControllerBase
    {
        private readonly IBookingAllocationService _service;
        public AdminBookingAllocationController(IBookingAllocationService service) => _service = service;

        [HttpPost("assign")]
        public async Task<IActionResult> Assign([FromBody] AssignRoomDto dto, CancellationToken ct) =>
            Send(await _service.AssignAsync(dto, BookingScope.Admin, UserId, ct));

        [HttpGet("list/{bookingItemId:int}")]
        public async Task<IActionResult> List(int bookingItemId, CancellationToken ct) =>
            Send(await _service.GetListAsync(bookingItemId, BookingScope.Admin, ct));
    }
}
