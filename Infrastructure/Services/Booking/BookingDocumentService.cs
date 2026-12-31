using Application.Common.SystemMessage;
using Application.Dtos.Booking;
using Application.Dtos.Common;
using Application.Interface.Repository.Booking;
using Application.Interface.Services.Booking;
using Application.Interface.Services.Common;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Booking;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Booking
{
    public class BookingDocumentService : BaseService, IBookingDocumentService
    {
        private readonly IBookingDocumentRepository _repo;
        private readonly IFileStorage _storage;
        private readonly HttpClient _http;

        public BookingDocumentService(IBookingDocumentRepository repo, IFileStorage storage, HttpClient http)
        {
            _repo = repo;
            _storage = storage;
            _http = http;
        }

        public async Task<ApiResponse<object>> GenerateAsync(int bookingId, GenerateDocumentDto dto, string userId, CancellationToken ct)
        {
            var type = dto.DocumentType!.Value;
            if (type is not (BookingDocumentType.BookingVoucher or BookingDocumentType.Invoice))
                return Fail(400, AppMessages.InvalidDocumentType);

            var booking = await _repo.GetBookingAsync(bookingId, BookingScope.Admin, ct);
            if (booking == null || !booking.IsActive) return Fail(404, AppMessages.RecordNotFound);
            if (!IsConfirmed(booking.BookingStatus)) return Fail(409, AppMessages.DocumentNotAllowed);

            var existing = await _repo.GetListAsync(bookingId, true, ct);
            if (existing.Any(d => d.DocumentType == type.ToString()))
                return Fail(409, AppMessages.DocumentAlreadyExists);

            var prefix = type == BookingDocumentType.Invoice ? "INV" : "VCH";
            var number = $"{prefix}{DateTime.UtcNow:yyMMdd}{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

            using var stream = new MemoryStream(SimplePdf.Create(Lines(booking, type, number)));
            var file = await _storage.UploadAsync(stream, "booking-documents", ct);

            var document = new BookingDocument
            {
                BookingId = bookingId,
                DocumentType = type.ToString(),
                DocumentNumber = number,
                FilePath = file.Url,
                GeneratedAt = DateTime.UtcNow,
                CreateBy = userId
            };

            try
            {
                await _repo.AddAsync(document, ct);
                await _repo.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                // Parallel request ne pehle bana diya (unique index)
                await _storage.DeleteAsync(file.PublicId, file.Kind);
                return Fail(409, AppMessages.DocumentAlreadyExists);
            }

            return Ok(ToDto(document), AppMessages.RecordCreated, 201);
        }

        public async Task<ApiResponse<object>> GetListAsync(int bookingId, BookingScope scope, CancellationToken ct)
        {
            var booking = await _repo.GetBookingAsync(bookingId, scope, ct);
            if (booking == null) return Fail(404, AppMessages.RecordNotFound);

            var documents = await _repo.GetListAsync(bookingId, activeOnly: !scope.IsAdmin, ct);

            // Vendor: confirmed booking, saare items usi ke, aur sirf voucher
            if (scope.VendorId != null)
            {
                if (!IsConfirmed(booking.BookingStatus) || !await _repo.OwnsAllItemsAsync(bookingId, scope.VendorId, ct))
                    return Fail(403, AppMessages.DocumentNotAllowed);

                documents = documents.Where(d => d.DocumentType == nameof(BookingDocumentType.BookingVoucher)).ToList();
            }

            return Ok(documents.Select(ToDto).ToList());
        }

        public async Task<(DocumentFile? File, ApiResponse<object>? Error)> DownloadAsync(int id, BookingScope scope, CancellationToken ct)
        {
            var document = await _repo.GetAsync(id, scope, ct);
            if (document == null) return (null, Fail(404, AppMessages.RecordNotFound));

            // Cloudinary URL client ko nahi dete, server se stream karte hain
            using var response = await _http.GetAsync(document.FilePath, ct);
            if (!response.IsSuccessStatusCode) return (null, Fail(502, AppMessages.DocumentDownloadFailed));

            var bytes = await response.Content.ReadAsByteArrayAsync(ct);
            return (new DocumentFile(bytes, $"{document.DocumentNumber}.pdf"), null);
        }

        private static bool IsConfirmed(string status) =>
            status is nameof(BookingStatus.Confirmed) or nameof(BookingStatus.PartiallyConfirmed) or nameof(BookingStatus.Completed);

        private static List<string> Lines(Bookings b, BookingDocumentType type, string number)
        {
            static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
            static string Day(DateTime value) => value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);

            var lines = new List<string>
            {
                $"RAAHITRIP - {(type == BookingDocumentType.Invoice ? "INVOICE" : "BOOKING VOUCHER")}",
                "",
                $"Document No : {number}",
                $"Booking No  : {b.BookingNumber}",
                $"Status      : {b.BookingStatus}",
                $"Stay        : {Day(b.CheckInDate)} to {Day(b.CheckOutDate)}",
                $"Guests      : {b.TotalGuests}",
                ""
            };

            foreach (var item in b.BookingItems.Where(i => i.IsActive))
            {
                lines.Add($"Property    : {item.Property?.PropertyName}");
                lines.Add($"Room        : {item.RoomType?.RoomTypeName} x {item.Quantity}");
                lines.Add($"Amount      : {b.CurrencyCode} {Money(item.TotalAmount)}");
                foreach (var guest in item.Guests.Where(g => g.IsActive))
                    lines.Add($"  Guest     : {guest.GuestName} ({guest.GuestType})");
                lines.Add("");
            }

            lines.Add($"Sub Total   : {b.CurrencyCode} {Money(b.SubTotal)}");
            lines.Add($"Discount    : {b.CurrencyCode} {Money(b.DiscountAmount)}");
            lines.Add($"Tax         : {b.CurrencyCode} {Money(b.TaxAmount)}");
            lines.Add($"Grand Total : {b.CurrencyCode} {Money(b.GrandTotal)}");
            lines.Add($"Paid        : {b.CurrencyCode} {Money(b.PaidAmount)}");
            return lines;
        }

        private static BookingDocumentResponseDto ToDto(BookingDocument d) => new()
        {
            Id = d.Id,
            BookingId = d.BookingId,
            DocumentType = d.DocumentType,
            DocumentNumber = d.DocumentNumber,
            Status = nameof(BookingDocumentStatus.Uploaded),   // entity me status column nahi hai
            GeneratedAt = d.GeneratedAt,
            IsActive = d.IsActive
        };
    }
}
