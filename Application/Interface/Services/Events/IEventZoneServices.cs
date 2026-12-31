using Application.Dtos.Common;
using Application.Dtos.Events;

namespace Application.Interface.Services.Events
{
    public interface IEventZoneServices
    {
        Task<ApiResponse<object>> CreateAsync(
            CreateEventZoneDto dto,
            string userId,
            CancellationToken ct = default);

        Task<ApiResponse<object>> UpdateAsync(
            UpdateEventZoneDto dto,
            string userId,
            CancellationToken ct = default);

        Task<ApiResponse<object>> UpdateStatusAsync(
            long id,
            string userId,
            CancellationToken ct = default);

        Task<ApiResponse<object>> GetByIdAsync(
            long id,
            bool activeOnly,
            CancellationToken ct = default);

        Task<ApiResponse<object>> GetListAsync(
            PaginationRequestDto request,
            long? eventId,
            string? search,
            CancellationToken ct = default);
    }
}