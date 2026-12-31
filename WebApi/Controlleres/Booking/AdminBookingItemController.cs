using Application.Dtos.Common;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/admin/booking-items")]
    [ApiController]
    [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
    public class AdminBookingItemController : ControllerBase
    {
        private readonly IBookingItemService _service;
        public AdminBookingItemController(IBookingItemService service) => _service = service;

        [HttpGet("list/{bookingId:int}")]
        public async Task<IActionResult> List(int bookingId, CancellationToken ct) =>
            Send(await _service.GetListAsync(bookingId, null, null, ct));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
            Send(await _service.GetByIdAsync(id, null, null, ct));

        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }
}
