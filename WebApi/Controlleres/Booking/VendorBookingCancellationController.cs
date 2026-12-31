using Application.Dtos.Booking;
using Application.Dtos.Common;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Domain.Common.ConstrantEnums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{

    [Route("api/vendor/booking-cancellations")]
    [Authorize(Roles = AppRoles.PropertyOwner)]
    public class VendorBookingCancellationController : BookingControllerBase
    {
        private readonly IBookingCancellationService _service;
        public VendorBookingCancellationController(IBookingCancellationService service) => _service = service;

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] PaginationRequestDto dto, [FromQuery] BookingCancellationStatus? status, CancellationToken ct) =>
            Send(await _service.GetListAsync(dto, status, BookingScope.Vendor(UserId), ct));
    }
}
