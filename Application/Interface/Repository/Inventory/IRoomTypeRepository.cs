
using Domain.Entity.Model.Inventory;

namespace Application.Interface.Repository.Inventory
{
    public interface IRoomTypeRepository
    {
        Task<List<RoomType>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<RoomType?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        //Task<bool> PropertyExistsAsync(
        //    long propertyId,
        //    CancellationToken cancellationToken);

        Task<bool> AccommodationTypeExistsAsync(
            long accommodationTypeId,
            CancellationToken cancellationToken);

        Task AddAsync(
            RoomType entity,
            CancellationToken cancellationToken);

        Task SaveChangesAsync(
            CancellationToken cancellationToken);
    }
}
