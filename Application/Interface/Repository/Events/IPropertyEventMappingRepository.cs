using Application.Dtos.Common;
using Domain.Entity.Model.Master.Events;

namespace Application.Interface.Repository.Events
{
    public interface IPropertyEventMappingRepository
    {
        Task CreateAsync(
            PropertyEventMapping entity,
            CancellationToken ct = default);

        Task<PropertyEventMapping?> GetByIdAsync(
            long id,
            CancellationToken ct = default);

        Task<PagedResult<PropertyEventMapping>> GetListAsync(
            PaginationRequestDto dto,
            long? propertyId,
            long? eventZoneId,
            string? approvalStatus,
            CancellationToken ct = default);

        Task<bool> IsMappingExistsAsync(
            long propertyId,
            long eventZoneId,
            long? excludeId = null,
            CancellationToken ct = default);

        Task<bool> EventZoneExistsAsync(
            long eventZoneId,
            CancellationToken ct = default);
    }
}