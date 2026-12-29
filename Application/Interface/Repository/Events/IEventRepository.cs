using Application.Dtos.Common;
using Domain.Entity.Model.Master.Events;

namespace Application.Interface.Repository.Events
{
    public interface IEventRepository
    {
        Task CreateAsync(Event entity, CancellationToken ct = default);
        Task<Event?> GetByIdAsync(long id, CancellationToken ct = default);
        Task<PagedResult<Event>> GetListAsync(PaginationRequestDto dto, int? destinationId, string? search, CancellationToken ct = default);
        Task<bool> IsEventCodeExistsAsync(string eventCode, long? excludeId = null, CancellationToken ct = default);
        Task<bool> DestinationExistsAsync(int destinationId, CancellationToken ct = default);
    }
}