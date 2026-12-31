using Application.Dtos.Common;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres.Booking
{
    [Route("api/vendor/booking-guests")]
    [ApiController]
    [Authorize(Roles = AppRoles.PropertyOwner)]
    public class VendorBookingGuestController : ControllerBase
    {
        private readonly IBookingGuestService _service;
        public VendorBookingGuestController(IBookingGuestService service) => _service = service;

        [HttpGet("list/{bookingItemId:int}")]
        public async Task<IActionResult> List(int bookingItemId, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetListAsync(bookingItemId, null, UserId, ct));
        }

        private string? UserId => User.FindFirstValue("sub");
        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }
}
