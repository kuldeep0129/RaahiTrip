using Application.Dtos.Booking;
using Application.Dtos.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Booking
{
    public interface IBookingDocumentService
    {
        Task<ApiResponse<object>> GenerateAsync(int bookingId, GenerateDocumentDto dto, string userId, CancellationToken ct);
        Task<ApiResponse<object>> GetListAsync(int bookingId, BookingScope scope, CancellationToken ct);
        Task<(DocumentFile? File, ApiResponse<object>? Error)> DownloadAsync(int id, BookingScope scope, CancellationToken ct);
    }
}
