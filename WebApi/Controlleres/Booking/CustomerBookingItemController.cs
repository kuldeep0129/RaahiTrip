using Application.Dtos.Common;
using Application.Interface.Services.Booking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres.Booking
{
    [Route("api/customer/booking-items")]
    [ApiController]
    [Authorize]
    public class CustomerBookingItemController : ControllerBase
    {
        private readonly IBookingItemService _service;
        public CustomerBookingItemController(IBookingItemService service) => _service = service;

        [HttpGet("list/{bookingId:int}")]
        public async Task<IActionResult> List(int bookingId, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetListAsync(bookingId, UserId, null, ct));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(UserId)) return Unauthorized();
            return Send(await _service.GetByIdAsync(id, UserId, null, ct));
        }

        private string? UserId => User.FindFirstValue("sub");
        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }
}
