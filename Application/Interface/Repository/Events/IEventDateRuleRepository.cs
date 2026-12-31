
using Application.Dtos.Common;
using Domain.Entity.Model.Master.Events;

namespace Application.Interface.Repository.Events
{
    public interface IEventDateRuleRepository
    {
        Task CreateAsync(
            EventDateRule entity,
            CancellationToken ct = default);

        Task<EventDateRule?> GetByIdAsync(
            long id,
            CancellationToken ct = default);

        Task<PagedResult<EventDateRule>> GetListAsync(
            PaginationRequestDto dto,
            long? eventId,
            string? ruleType,
            CancellationToken ct = default);

        Task<bool> EventExistsAsync(
            long eventId,
            CancellationToken ct = default);
    }
}

