using Application.Dtos.Booking;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/vendor/booking-documents")]
    [Authorize(Roles = AppRoles.PropertyOwner)]
    public class VendorBookingDocumentController : BookingControllerBase
    {
        private readonly IBookingDocumentService _service;
        public VendorBookingDocumentController(IBookingDocumentService service) => _service = service;

        [HttpGet("list/{bookingId:int}")]
        public async Task<IActionResult> List(int bookingId, CancellationToken ct) =>
            Send(await _service.GetListAsync(bookingId, BookingScope.Vendor(UserId), ct));
    }
}
