
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;

namespace Application.Interface.Services.Inventory
{
    public interface IAccommodationTypeService
    {
        Task<AccommodationTypeDto> CreateAsync(
            AccommodationTypeRequest request,
            CancellationToken cancellationToken);

        Task<List<AccommodationTypeDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<AccommodationTypeDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<AccommodationTypeDto?> UpdateAsync(
            long id,
            AccommodationTypeRequest request,
            CancellationToken cancellationToken);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken);
    }
}
