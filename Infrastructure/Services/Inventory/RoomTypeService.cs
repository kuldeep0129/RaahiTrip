
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;
using Application.Interface.Repository.Inventory;
using Application.Interface.Services.Inventory;
using Domain.Entity.Model.Inventory;
using System.Text.Json;

namespace Infrastructure.Services.Inventory
{
    public class RoomTypeService : IRoomTypeService
    {
        private readonly IRoomTypeRepository _repository;

        public RoomTypeService(IRoomTypeRepository repository)
        {
            _repository = repository;
        }

        // CREATE
        public async Task<RoomTypeDto> CreateAsync(
            RoomTypeRequest request,
            CancellationToken cancellationToken)
        {
            await ValidateReferencesAsync(request, cancellationToken);
            ValidateBedConfiguration(request.BedConfiguration);

            var entity = new RoomType
            {
                PropertyId = request.PropertyId,
                AccommodationTypeId = request.AccommodationTypeId,
                RoomTypeName = request.RoomTypeName.Trim(),
                RoomTypeCode = request.RoomTypeCode.Trim().ToUpperInvariant(),
                Description = request.Description?.Trim(),
                InventoryMode = request.InventoryMode.Trim().ToUpperInvariant(),
                MaxAdults = request.MaxAdults,
                MaxChildren = request.MaxChildren,
                TotalCapacity = request.TotalCapacity,
                BedConfiguration = request.BedConfiguration,
                SizeSqFt = request.SizeSqFt,
                BaseOccupancy = request.BaseOccupancy,
                IsActive = true,
                CreateAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return MapToDto(entity);
        }

        // GET ALL
        public async Task<List<RoomTypeDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var entities = await _repository.GetAllAsync(cancellationToken);

            return entities.Select(MapToDto).ToList();
        }

        // GET BY ID
        public async Task<RoomTypeDto?> GetByIdAsync(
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
        public async Task<RoomTypeDto?> UpdateAsync(
            long id,
            RoomTypeRequest request,
            CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(
                id, cancellationToken);

            if (entity == null || !entity.IsActive)
                return null;

            await ValidateReferencesAsync(request, cancellationToken);
            ValidateBedConfiguration(request.BedConfiguration);

            entity.PropertyId = request.PropertyId;
            entity.AccommodationTypeId = request.AccommodationTypeId;
            entity.RoomTypeName = request.RoomTypeName.Trim();
            entity.RoomTypeCode = request.RoomTypeCode.Trim().ToUpperInvariant();
            entity.Description = request.Description?.Trim();
            entity.InventoryMode = request.InventoryMode.Trim().ToUpperInvariant();
            entity.MaxAdults = request.MaxAdults;
            entity.MaxChildren = request.MaxChildren;
            entity.TotalCapacity = request.TotalCapacity;
            entity.BedConfiguration = request.BedConfiguration;
            entity.SizeSqFt = request.SizeSqFt;
            entity.BaseOccupancy = request.BaseOccupancy;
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

        // FOREIGN KEY VALIDATION
        private async Task ValidateReferencesAsync(
            RoomTypeRequest request,
            CancellationToken cancellationToken)
        {
            //var propertyExists = await _repository.PropertyExistsAsync(
            //    request.PropertyId, cancellationToken);

            //if (!propertyExists)
            //    throw new InvalidOperationException(
            //        "Selected Property does not exist or is inactive.");

            var accommodationTypeExists =
                await _repository.AccommodationTypeExistsAsync(
                    request.AccommodationTypeId, cancellationToken);

            if (!accommodationTypeExists)
                throw new InvalidOperationException(
                    "Selected Accommodation Type does not exist or is inactive.");
        }

        // JSON VALIDATION
        private static void ValidateBedConfiguration(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return;

            try
            {
                using var document = JsonDocument.Parse(json);

                if (document.RootElement.ValueKind != JsonValueKind.Object &&
                    document.RootElement.ValueKind != JsonValueKind.Array)
                {
                    throw new InvalidOperationException(
                        "BedConfiguration must be a JSON object or array.");
                }
            }
            catch (JsonException)
            {
                throw new InvalidOperationException(
                    "BedConfiguration contains invalid JSON.");
            }
        }

        // ENTITY TO DTO
        private static RoomTypeDto MapToDto(RoomType entity)
        {
            return new RoomTypeDto
            {
                Id = entity.Id,
                PropertyId = entity.PropertyId,
                AccommodationTypeId = entity.AccommodationTypeId,
                RoomTypeName = entity.RoomTypeName,
                RoomTypeCode = entity.RoomTypeCode,
                Description = entity.Description,
                InventoryMode = entity.InventoryMode,
                MaxAdults = entity.MaxAdults,
                MaxChildren = entity.MaxChildren,
                TotalCapacity = entity.TotalCapacity,
                BedConfiguration = entity.BedConfiguration,
                SizeSqFt = entity.SizeSqFt,
                BaseOccupancy = entity.BaseOccupancy,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreateAt
            };
        }
    }
}
