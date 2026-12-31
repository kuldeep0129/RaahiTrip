using Domain.Entity.Model.Inventory;

namespace Application.Interface.Repository.Inventory
{
    public interface IRoomTypeAmenityRepository
    {
        Task<List<RoomTypeAmenity>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<RoomTypeAmenity?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<bool> RoomTypeExistsAsync(
            long roomTypeId,
            CancellationToken cancellationToken);

        Task AddAsync(
            RoomTypeAmenity entity,
            CancellationToken cancellationToken);

        Task DeleteAsync(
            RoomTypeAmenity entity,
            CancellationToken cancellationToken);

        Task SaveChangesAsync(
            CancellationToken cancellationToken);
    }
}