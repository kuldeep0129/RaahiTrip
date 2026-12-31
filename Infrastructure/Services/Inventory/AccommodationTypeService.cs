
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;
using Application.Interface.Repository.Inventory;
using Application.Interface.Services.Inventory;
using Domain.Entity.Model.Inventory;

namespace Infrastructure.Services.Inventory
{
    public class AccommodationTypeService : IAccommodationTypeService
    {
        private readonly IAccommodationTypeRepository _repository;

        public AccommodationTypeService(
            IAccommodationTypeRepository repository)
        {
            _repository = repository;
        }

        // CREATE
        public async Task<AccommodationTypeDto> CreateAsync(
            AccommodationTypeRequest request,
            CancellationToken cancellationToken)
        {
            var typeCode = request.TypeCode.Trim().ToUpperInvariant();

            var exists = await _repository.TypeCodeExistsAsync(
                typeCode, null, cancellationToken);

            if (exists)
                throw new InvalidOperationException(
                    "Accommodation type code already exists.");

            var entity = new AccommodationType
            {
                TypeName = request.TypeName.Trim(),
                TypeCode = typeCode,
                InventoryMode = request.InventoryMode.Trim().ToUpperInvariant(),
                IsActive = true,
                CreateAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return MapToDto(entity);
        }

        // GET ALL
        public async Task<List<AccommodationTypeDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var entities = await _repository.GetAllAsync(cancellationToken);

            return entities.Select(MapToDto).ToList();
        }

        // GET BY ID
        public async Task<AccommodationTypeDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(
                id, cancellationToken);

            if (entity == null || !entity.IsActive)
                return null;

            return MapToDto(entity);
        }

        // UPDATE
        public async Task<AccommodationTypeDto?> UpdateAsync(
            long id,
            AccommodationTypeRequest request,
            CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(
                id, cancellationToken);

            if (entity == null || !entity.IsActive)
                return null;

            var typeCode = request.TypeCode.Trim().ToUpperInvariant();

            var exists = await _repository.TypeCodeExistsAsync(
                typeCode, id, cancellationToken);

            if (exists)
                throw new InvalidOperationException(
                    "Accommodation type code already exists.");

            entity.TypeName = request.TypeName.Trim();
            entity.TypeCode = typeCode;
            entity.InventoryMode =
                request.InventoryMode.Trim().ToUpperInvariant();

            entity.UpdateAt = DateTime.UtcNow;

            await _repository.SaveChangesAsync(cancellationToken);

            return MapToDto(entity);
        }

        // SOFT DELETE
        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(
                id, cancellationToken);

            if (entity == null || !entity.IsActive)
                return false;

            entity.IsActive = false;
            entity.UpdateAt = DateTime.UtcNow;

            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }

        // ENTITY TO DTO MAPPING
        private static AccommodationTypeDto MapToDto(
            AccommodationType entity)
        {
            return new AccommodationTypeDto
            {
                Id = entity.Id,
                TypeName = entity.TypeName,
                TypeCode = entity.TypeCode,
                InventoryMode = entity.InventoryMode,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreateAt
            };
        }
    }
}

