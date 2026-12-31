using Application.Dtos.Booking;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/vendor/booking-item-nights")]
    [Authorize(Roles = AppRoles.PropertyOwner)]
    public class VendorBookingItemNightController : BookingControllerBase
    {
        private readonly IBookingItemNightService _service;
        public VendorBookingItemNightController(IBookingItemNightService service) => _service = service;

        [HttpGet("list/{bookingItemId:int}")]
        public async Task<IActionResult> List(int bookingItemId, CancellationToken ct) =>
            Send(await _service.GetListAsync(bookingItemId, BookingScope.Vendor(UserId), ct));
    }
}
