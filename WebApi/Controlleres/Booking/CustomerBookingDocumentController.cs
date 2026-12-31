using Application.Dtos.Booking;
using Application.Interface.Services.Booking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Booking
{
    [Route("api/customer/booking-documents")]
    [Authorize]
    public class CustomerBookingDocumentController : BookingControllerBase
    {
        private readonly IBookingDocumentService _service;
        public CustomerBookingDocumentController(IBookingDocumentService service) => _service = service;

        [HttpGet("list/{bookingId:int}")]
        public async Task<IActionResult> List(int bookingId, CancellationToken ct) =>
            Send(await _service.GetListAsync(bookingId, BookingScope.Customer(UserId), ct));

        [HttpGet("download/{id:int}")]
        public async Task<IActionResult> Download(int id, CancellationToken ct)
        {
            var (file, error) = await _service.DownloadAsync(id, BookingScope.Customer(UserId), ct);
            return file == null ? Send(error!) : File(file.Content, "application/pdf", file.FileName);
        }
    }
}
