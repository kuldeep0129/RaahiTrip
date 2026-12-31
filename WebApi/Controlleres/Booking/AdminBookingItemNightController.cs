using Application.Dtos.Booking;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/admin/booking-item-nights")]
    [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
    public class AdminBookingItemNightController : BookingControllerBase
    {
        private readonly IBookingItemNightService _service;
        public AdminBookingItemNightController(IBookingItemNightService service) => _service = service;

        [HttpGet("list/{bookingItemId:int}")]
        public async Task<IActionResult> List(int bookingItemId, CancellationToken ct) =>
            Send(await _service.GetListAsync(bookingItemId, BookingScope.Admin, ct));
    }
}
