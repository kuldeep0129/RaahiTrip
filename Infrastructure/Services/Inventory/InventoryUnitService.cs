
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;
using Application.Interface.Repository.Inventory;
using Application.Interface.Services.Inventory;
using Domain.Entity.Model.Inventory;

namespace Infrastructure.Services
{
    public class InventoryUnitService : IInventoryUnitService
    {
        private readonly IInventoryUnitRepository _repository;

        public InventoryUnitService(
            IInventoryUnitRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<InventoryUnitDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var data = await _repository.GetAllAsync(cancellationToken);

            return data.Select(MapToDto).ToList();
        }

        public async Task<List<InventoryUnitDto>> GetByRoomTypeIdAsync(
            long roomTypeId,
            CancellationToken cancellationToken)
        {
            var data = await _repository.GetByRoomTypeIdAsync(
                roomTypeId, cancellationToken);

            return data.Select(MapToDto).ToList();
        }

        public async Task<InventoryUnitDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var data = await _repository.GetByIdAsync(
                id, cancellationToken);

            if (data == null)
                return null;

            return MapToDto(data);
        }

        public async Task<InventoryUnitDto> CreateAsync(
            InventoryUnitRequest request,
            CancellationToken cancellationToken)
        {
            ValidateRequest(request);

            var roomTypeExists = await _repository.RoomTypeExistsAsync(
                request.RoomTypeId, cancellationToken);

            if (!roomTypeExists)
                throw new ArgumentException("Invalid RoomTypeId.");

            var unitCode = request.UnitCode.Trim();

            var unitCodeExists = await _repository.UnitCodeExistsAsync(
                request.RoomTypeId,
                unitCode,
                null,
                cancellationToken);

            if (unitCodeExists)
                throw new ArgumentException(
                    "UnitCode already exists for this RoomType.");

            var entity = new InventoryUnit
            {
                RoomTypeId = request.RoomTypeId,
                UnitCode = unitCode,
                UnitName = request.UnitName.Trim(),
                FloorOrZone = string.IsNullOrWhiteSpace(request.FloorOrZone)
                    ? null
                    : request.FloorOrZone.Trim(),
                PhysicalStatus = request.PhysicalStatus.Trim().ToUpperInvariant(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return MapToDto(entity);
        }

        public async Task<InventoryUnitDto?> UpdateAsync(
            long id,
            InventoryUnitRequest request,
            CancellationToken cancellationToken)
        {
            ValidateRequest(request);

            var entity = await _repository.GetByIdAsync(
                id, cancellationToken);

            if (entity == null)
                return null;

            var roomTypeExists = await _repository.RoomTypeExistsAsync(
                request.RoomTypeId, cancellationToken);

            if (!roomTypeExists)
                throw new ArgumentException("Invalid RoomTypeId.");

            var unitCode = request.UnitCode.Trim();

            var unitCodeExists = await _repository.UnitCodeExistsAsync(
                request.RoomTypeId,
                unitCode,
                id,
                cancellationToken);

            if (unitCodeExists)
                throw new ArgumentException(
                    "UnitCode already exists for this RoomType.");

            entity.RoomTypeId = request.RoomTypeId;
            entity.UnitCode = unitCode;
            entity.UnitName = request.UnitName.Trim();
            entity.FloorOrZone = string.IsNullOrWhiteSpace(request.FloorOrZone)
                ? null
                : request.FloorOrZone.Trim();
            entity.PhysicalStatus =
                request.PhysicalStatus.Trim().ToUpperInvariant();

            await _repository.SaveChangesAsync(cancellationToken);

            return MapToDto(entity);
        }

        public async Task<bool> UpdateStatusAsync(
            long id,
            bool isActive,
            CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(
                id, cancellationToken);

            if (entity == null)
                return false;

            entity.IsActive = isActive;

            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }

        private static void ValidateRequest(
            InventoryUnitRequest request)
        {
            if (request.RoomTypeId <= 0)
                throw new ArgumentException("Valid RoomTypeId is required.");

            if (string.IsNullOrWhiteSpace(request.UnitCode))
                throw new ArgumentException("UnitCode is required.");

            if (request.UnitCode.Trim().Length > 50)
                throw new ArgumentException(
                    "UnitCode cannot exceed 50 characters.");

            if (string.IsNullOrWhiteSpace(request.UnitName))
                throw new ArgumentException("UnitName is required.");

            if (request.UnitName.Trim().Length > 100)
                throw new ArgumentException(
                    "UnitName cannot exceed 100 characters.");

            if (request.FloorOrZone?.Length > 50)
                throw new ArgumentException(
                    "FloorOrZone cannot exceed 50 characters.");

            var status = request.PhysicalStatus.Trim().ToUpperInvariant();

            if (status != "AVAILABLE" &&
                status != "MAINTENANCE" &&
                status != "OUT_OF_SERVICE")
            {
                throw new ArgumentException(
                    "PhysicalStatus must be AVAILABLE, MAINTENANCE or OUT_OF_SERVICE.");
            }
        }

        private static InventoryUnitDto MapToDto(InventoryUnit entity)
        {
            return new InventoryUnitDto
            {
                Id = entity.Id,
                RoomTypeId = entity.RoomTypeId,
                UnitCode = entity.UnitCode,
                UnitName = entity.UnitName,
                FloorOrZone = entity.FloorOrZone,
                PhysicalStatus = entity.PhysicalStatus,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreatedAt
            };
        }
    }
}
