using Application.Dtos.Booking;
using Application.Dtos.Common;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Domain.Common.ConstrantEnums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/admin/booking-cancellations")]
    [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
    public class AdminBookingCancellationController : BookingControllerBase
    {
        private readonly IBookingCancellationService _service;
        public AdminBookingCancellationController(IBookingCancellationService service) => _service = service;

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] PaginationRequestDto dto, [FromQuery] BookingCancellationStatus? status, CancellationToken ct) =>
            Send(await _service.GetListAsync(dto, status, BookingScope.Admin, ct));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
            Send(await _service.GetAsync(id, BookingScope.Admin, ct));

        [HttpPatch("process/{id:int}")]
        public async Task<IActionResult> Process(int id, [FromBody] ProcessCancellationDto dto, CancellationToken ct) =>
            Send(await _service.ProcessAsync(id, dto, UserId, ct));
    }
}
