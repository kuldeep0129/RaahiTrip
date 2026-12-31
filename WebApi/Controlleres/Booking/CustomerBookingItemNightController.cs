using Application.Dtos.Booking;
using Application.Interface.Services.Booking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/customer/booking-item-nights")]
    [Authorize]
    public class CustomerBookingItemNightController : BookingControllerBase
    {
        private readonly IBookingItemNightService _service;
        public CustomerBookingItemNightController(IBookingItemNightService service) => _service = service;

        [HttpGet("list/{bookingItemId:int}")]
        public async Task<IActionResult> List(int bookingItemId, CancellationToken ct) =>
            Send(await _service.GetListAsync(bookingItemId, BookingScope.Customer(UserId), ct));
    }
}
