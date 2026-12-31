using Application.Dtos.Booking;
using Application.Dtos.Common;
using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Booking
{
    public interface IBookingCancellationService
    {
        Task<ApiResponse<object>> CreateAsync(CreateCancellationDto dto, string userId, CancellationToken ct);
        Task<ApiResponse<object>> GetAsync(int id, BookingScope scope, CancellationToken ct);
        Task<ApiResponse<object>> GetListAsync(PaginationRequestDto dto, BookingCancellationStatus? status, BookingScope scope, CancellationToken ct);
        Task<ApiResponse<object>> ProcessAsync(int id, ProcessCancellationDto dto, string userId, CancellationToken ct);
    }
}
