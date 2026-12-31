using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;
using Application.Interface.Repository.Inventory;
using Application.Interface.Services.Inventory;
using Domain.Entity.Model.Inventory;

namespace Infrastructure.Services.Inventory
{
    public class InventoryBlockService : IInventoryBlockService
    {
        private readonly IInventoryBlockRepository _repository;

        public InventoryBlockService(
            IInventoryBlockRepository repository)
        {
            _repository = repository;
        }

        private static InventoryBlockDto MapToDto(InventoryBlock entity)
        {
            return new InventoryBlockDto
            {
                Id = entity.Id,
                RoomTypeId = entity.RoomTypeId,
                InventoryUnitId = entity.InventoryUnitId,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                Quantity = entity.Quantity,
                BlockReason = entity.BlockReason,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreatedAt
            };
        }

        public async Task<List<InventoryBlockDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();

            return entities.Select(MapToDto).ToList();
        }

        public async Task<List<InventoryBlockDto>> GetByRoomTypeIdAsync(
            long roomTypeId)
        {
            if (roomTypeId <= 0)
            {
                throw new ArgumentException("Valid RoomTypeId is required.");
            }

            var entities = await _repository.GetByRoomTypeIdAsync(roomTypeId);

            return entities.Select(MapToDto).ToList();
        }

        public async Task<InventoryBlockDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Valid Id is required.");
            }

            var entity = await _repository.GetByIdAsync(id);

            return entity == null ? null : MapToDto(entity);
        }

        public async Task<InventoryBlockDto> CreateAsync(
            InventoryBlockRequest request)
        {
            ValidateRequest(request);

            var roomTypeExists = await _repository.RoomTypeExistsAsync(
                request.RoomTypeId);

            if (!roomTypeExists)
            {
                throw new ArgumentException(
                    "Room type does not exist or is inactive.");
            }

            if (request.InventoryUnitId.HasValue)
            {
                var unitExists = await _repository.InventoryUnitExistsAsync(
                    request.InventoryUnitId.Value,
                    request.RoomTypeId);

                if (!unitExists)
                {
                    throw new ArgumentException(
                        "Inventory unit does not exist, is inactive, or does not belong to this RoomType.");
                }
            }

            var entity = new InventoryBlock
            {
                RoomTypeId = request.RoomTypeId,
                InventoryUnitId = request.InventoryUnitId,
                StartDate = request.StartDate.Date,
                EndDate = request.EndDate.Date,
                Quantity = request.Quantity,
                BlockReason = request.BlockReason.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();

            return MapToDto(entity);
        }

        public async Task<InventoryBlockDto> UpdateAsync(
            long id,
            InventoryBlockRequest request)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Valid Id is required.");
            }

            ValidateRequest(request);

            var entity = await _repository.GetByIdAsync(id);

            if (entity == null)
            {
                throw new ArgumentException("Inventory block not found.");
            }

            var roomTypeExists = await _repository.RoomTypeExistsAsync(
                request.RoomTypeId);

            if (!roomTypeExists)
            {
                throw new ArgumentException(
                    "Room type does not exist or is inactive.");
            }

            if (request.InventoryUnitId.HasValue)
            {
                var unitExists = await _repository.InventoryUnitExistsAsync(
                    request.InventoryUnitId.Value,
                    request.RoomTypeId);

                if (!unitExists)
                {
                    throw new ArgumentException(
                        "Inventory unit does not exist, is inactive, or does not belong to this RoomType.");
                }
            }

            entity.RoomTypeId = request.RoomTypeId;
            entity.InventoryUnitId = request.InventoryUnitId;
            entity.StartDate = request.StartDate.Date;
            entity.EndDate = request.EndDate.Date;
            entity.Quantity = request.Quantity;
            entity.BlockReason = request.BlockReason.Trim();

            await _repository.SaveChangesAsync();

            return MapToDto(entity);
        }

        public async Task<bool> UpdateStatusAsync(long id, bool isActive)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Valid Id is required.");
            }

            var entity = await _repository.GetByIdAsync(id);

            if (entity == null)
            {
                throw new ArgumentException("Inventory block not found.");
            }

            entity.IsActive = isActive;

            await _repository.SaveChangesAsync();

            return true;
        }

        private static void ValidateRequest(InventoryBlockRequest request)
        {
            if (request == null)
            {
                throw new ArgumentException("Request is required.");
            }

            if (request.RoomTypeId <= 0)
            {
                throw new ArgumentException("Valid RoomTypeId is required.");
            }

            if (request.StartDate == default)
            {
                throw new ArgumentException("StartDate is required.");
            }

            if (request.EndDate == default)
            {
                throw new ArgumentException("EndDate is required.");
            }

            if (request.EndDate.Date <= request.StartDate.Date)
            {
                throw new ArgumentException(
                    "EndDate must be greater than StartDate.");
            }

            if (request.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Quantity must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(request.BlockReason))
            {
                throw new ArgumentException("BlockReason is required.");
            }

            if (request.BlockReason.Trim().Length > 250)
            {
                throw new ArgumentException(
                    "BlockReason cannot exceed 250 characters.");
            }
        }
    }
}