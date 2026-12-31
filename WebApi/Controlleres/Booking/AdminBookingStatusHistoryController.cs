using Application.Dtos.Booking;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/admin/booking-status-history")]
    [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
    public class AdminBookingStatusHistoryController : BookingControllerBase
    {
        private readonly IBookingStatusHistoryService _service;
        public AdminBookingStatusHistoryController(IBookingStatusHistoryService service) => _service = service;

        [HttpGet("list/{bookingId:int}")]
        public async Task<IActionResult> List(int bookingId, CancellationToken ct) =>
            Send(await _service.GetListAsync(bookingId, BookingScope.Admin, ct));
    }
}
