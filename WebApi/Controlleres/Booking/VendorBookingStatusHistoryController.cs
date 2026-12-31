using Application.Dtos.Booking;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/vendor/booking-status-history")]
    [Authorize(Roles = AppRoles.PropertyOwner)]
    public class VendorBookingStatusHistoryController : BookingControllerBase
    {
        private readonly IBookingStatusHistoryService _service;
        public VendorBookingStatusHistoryController(IBookingStatusHistoryService service) => _service = service;

        [HttpGet("list/{bookingId:int}")]
        public async Task<IActionResult> List(int bookingId, CancellationToken ct) =>
            Send(await _service.GetListAsync(bookingId, BookingScope.Vendor(UserId), ct));
    }
}
