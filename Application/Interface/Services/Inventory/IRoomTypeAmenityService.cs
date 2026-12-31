
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;

namespace Application.Interface.Services.Inventory
{
    public interface IRoomTypeAmenityService
    {
        Task<List<RoomTypeAmenityDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<RoomTypeAmenityDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<RoomTypeAmenityDto> CreateAsync(
            RoomTypeAmenityRequest request,
            CancellationToken cancellationToken);

        Task<RoomTypeAmenityDto?> UpdateAsync(
            long id,
            RoomTypeAmenityRequest request,
            CancellationToken cancellationToken);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken);
    }
}
