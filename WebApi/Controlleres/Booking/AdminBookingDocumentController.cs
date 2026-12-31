using Application.Dtos.Booking;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/admin/booking-documents")]
    [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
    public class AdminBookingDocumentController : BookingControllerBase
    {
        private readonly IBookingDocumentService _service;
        public AdminBookingDocumentController(IBookingDocumentService service) => _service = service;

        [HttpPost("generate/{bookingId:int}")]
        public async Task<IActionResult> Generate(int bookingId, [FromBody] GenerateDocumentDto dto, CancellationToken ct) =>
            Send(await _service.GenerateAsync(bookingId, dto, UserId, ct));

        [HttpGet("list/{bookingId:int}")]
        public async Task<IActionResult> List(int bookingId, CancellationToken ct) =>
            Send(await _service.GetListAsync(bookingId, BookingScope.Admin, ct));
    }
}
