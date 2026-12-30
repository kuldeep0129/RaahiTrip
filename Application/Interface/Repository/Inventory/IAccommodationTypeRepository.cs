
using Domain.Entity.Model.Inventory;

namespace Application.Interface.Repository.Inventory
{
    public interface IAccommodationTypeRepository
    {
        Task<List<AccommodationType>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<AccommodationType?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<bool> TypeCodeExistsAsync(
            string typeCode,
            long? excludeId,
            CancellationToken cancellationToken);

        Task AddAsync(
            AccommodationType entity,
            CancellationToken cancellationToken);

        Task SaveChangesAsync(
            CancellationToken cancellationToken);
    }
}
