
using Application.Dtos.Common;
using Application.Dtos.Events;

namespace Application.Interface.Services.Events
{
    public interface IEventDateRuleServices
    {
        // CREATE
        Task<ApiResponse<object>> CreateAsync(
            CreateEventDateRuleDto dto,
            string userId,
            CancellationToken ct = default);

        // UPDATE
        Task<ApiResponse<object>> UpdateAsync(
            UpdateEventDateRuleDto dto,
            string userId,
            CancellationToken ct = default);

        // GET BY ID
        Task<ApiResponse<object>> GetByIdAsync(
            long id,
            CancellationToken ct = default);

        // GET LIST
        Task<ApiResponse<object>> GetListAsync(
            PaginationRequestDto request,
            long? eventId,
            string? ruleType,
            CancellationToken ct = default);
    }
}
