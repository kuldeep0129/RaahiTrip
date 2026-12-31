using Application.Dtos.Booking;
using Application.Dtos.Common;
using Application.Interface.Services.Booking;
using Domain.Common.ConstrantEnums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/customer/booking-cancellations")]
    [Authorize]
    public class CustomerBookingCancellationController : BookingControllerBase
    {
        private readonly IBookingCancellationService _service;
        public CustomerBookingCancellationController(IBookingCancellationService service) => _service = service;

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateCancellationDto dto, CancellationToken ct) =>
            Send(await _service.CreateAsync(dto, UserId, ct));

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] PaginationRequestDto dto, [FromQuery] BookingCancellationStatus? status, CancellationToken ct) =>
            Send(await _service.GetListAsync(dto, status, BookingScope.Customer(UserId), ct));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
            Send(await _service.GetAsync(id, BookingScope.Customer(UserId), ct));
    }
}
