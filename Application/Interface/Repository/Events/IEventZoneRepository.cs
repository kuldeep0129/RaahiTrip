using Application.Dtos.Common;
using Domain.Entity.Model.Master.Events;

namespace Application.Interface.Repository.Events
{
    public interface IEventZoneRepository
    {
        Task CreateAsync(EventZone entity, CancellationToken ct = default);

        Task<EventZone?> GetByIdAsync(long id, CancellationToken ct = default);

        Task<PagedResult<EventZone>> GetListAsync(
            PaginationRequestDto dto,
            long? eventId,
            string? search,
            CancellationToken ct = default);

        Task<bool> IsZoneCodeExistsAsync(
            long eventId,
            string zoneCode,
            long? excludeId = null,
            CancellationToken ct = default);

        Task<bool> EventExistsAsync(long eventId, CancellationToken ct = default);
    }
}