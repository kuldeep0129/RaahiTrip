
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;

namespace Application.Interface.Services.Inventory
{
    public interface IRoomTypeService
    {
        Task<RoomTypeDto> CreateAsync(
            RoomTypeRequest request,
            CancellationToken cancellationToken);

        Task<List<RoomTypeDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<RoomTypeDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<RoomTypeDto?> UpdateAsync(
            long id,
            RoomTypeRequest request,
            CancellationToken cancellationToken);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken);
    }
}
