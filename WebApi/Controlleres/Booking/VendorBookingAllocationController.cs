using Application.Dtos.Booking;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/vendor/booking-allocations")]
    [Authorize(Roles = AppRoles.PropertyOwner)]
    public class VendorBookingAllocationController : BookingControllerBase
    {
        private readonly IBookingAllocationService _service;
        public VendorBookingAllocationController(IBookingAllocationService service) => _service = service;

        [HttpPost("assign")]
        public async Task<IActionResult> Assign([FromBody] AssignRoomDto dto, CancellationToken ct) =>
            Send(await _service.AssignAsync(dto, BookingScope.Vendor(UserId), UserId, ct));

        [HttpGet("list/{bookingItemId:int}")]
        public async Task<IActionResult> List(int bookingItemId, CancellationToken ct) =>
            Send(await _service.GetListAsync(bookingItemId, BookingScope.Vendor(UserId), ct));

        [HttpDelete("remove/{id:int}")]
        public async Task<IActionResult> Remove(int id, CancellationToken ct) =>
            Send(await _service.RemoveAsync(id, BookingScope.Vendor(UserId), UserId, ct));
    }
}
