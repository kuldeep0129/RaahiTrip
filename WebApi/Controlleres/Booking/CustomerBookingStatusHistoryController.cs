using Application.Dtos.Booking;
using Application.Interface.Services.Booking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/customer/booking-status-history")]
    [Authorize]
    public class CustomerBookingStatusHistoryController : BookingControllerBase
    {
        private readonly IBookingStatusHistoryService _service;
        public CustomerBookingStatusHistoryController(IBookingStatusHistoryService service) => _service = service;

        [HttpGet("list/{bookingId:int}")]
        public async Task<IActionResult> List(int bookingId, CancellationToken ct) =>
            Send(await _service.GetListAsync(bookingId, BookingScope.Customer(UserId), ct));
    }
}
