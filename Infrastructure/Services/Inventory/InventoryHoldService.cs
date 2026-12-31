using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;
using Application.Interface.Repository.Inventory;
using Application.Interface.Services.Inventory;
using Domain.Entity.Model.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class InventoryHoldService : IInventoryHoldService
    {
        private readonly IInventoryHoldRepository _repository;

        public InventoryHoldService(
            IInventoryHoldRepository repository)
        {
            _repository = repository;
        }

        // GET ALL
        public async Task<List<InventoryHoldDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var entities = await _repository.GetAllAsync(
                cancellationToken);

            return entities.Select(MapToDto).ToList();
        }

        // GET BY ROOM TYPE
        public async Task<List<InventoryHoldDto>> GetByRoomTypeIdAsync(
            long roomTypeId,
            CancellationToken cancellationToken)
        {
            if (roomTypeId <= 0)
            {
                throw new ArgumentException(
                    "Valid RoomTypeId is required.");
            }

            var entities = await _repository.GetByRoomTypeIdAsync(
                roomTypeId,
                cancellationToken);

            return entities.Select(MapToDto).ToList();
        }

        // GET BY ID
        public async Task<InventoryHoldDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    "Valid InventoryHold Id is required.");
            }

            var entity = await _repository.GetByIdAsync(
                id,
                cancellationToken);

            return entity == null ? null : MapToDto(entity);
        }

        // CREATE HOLD
        public async Task<InventoryHoldDto> CreateAsync(
            InventoryHoldRequest request,
            CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentException(
                    "Request is required.");
            }

            if (request.RoomTypeId <= 0)
            {
                throw new ArgumentException(
                    "Valid RoomTypeId is required.");
            }

            if (request.CheckInDate == default ||
                request.CheckOutDate == default)
            {
                throw new ArgumentException(
                    "CheckInDate and CheckOutDate are required.");
            }

            if (request.CheckOutDate.Date <= request.CheckInDate.Date)
            {
                throw new ArgumentException(
                    "CheckOutDate must be greater than CheckInDate.");
            }

            if (request.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Quantity must be greater than zero.");
            }

            if (request.ExpiresAt == default ||
                request.ExpiresAt <= DateTime.UtcNow)
            {
                throw new ArgumentException(
                    "ExpiresAt must be a future date and time.");
            }

            var roomTypeExists = await _repository.RoomTypeExistsAsync(
                request.RoomTypeId,
                cancellationToken);

            if (!roomTypeExists)
            {
                throw new ArgumentException(
                    "Room type does not exist or is inactive.");
            }

            var entity = new InventoryHold
            {
                BookingId = request.BookingId,
                RoomTypeId = request.RoomTypeId,
                CheckInDate = request.CheckInDate.Date,
                CheckOutDate = request.CheckOutDate.Date,
                Quantity = request.Quantity,
                ExpiresAt = request.ExpiresAt,
                HoldStatus = "ACTIVE",
                CreatedAt = DateTime.UtcNow
            };

            var createdEntity = await _repository.CreateHoldAsync(
                entity,
                cancellationToken);

            return MapToDto(createdEntity);
        }

        // UPDATE HOLD STATUS
        public async Task<InventoryHoldDto?> UpdateHoldStatusAsync(
            long id,
            string holdStatus,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    "Valid InventoryHold Id is required.");
            }

            if (string.IsNullOrWhiteSpace(holdStatus))
            {
                throw new ArgumentException(
                    "HoldStatus is required.");
            }

            holdStatus = holdStatus.Trim().ToUpperInvariant();

            if (holdStatus != "CONFIRMED" &&
                holdStatus != "RELEASED" &&
                holdStatus != "EXPIRED")
            {
                throw new ArgumentException(
                    "HoldStatus must be CONFIRMED, RELEASED or EXPIRED.");
            }

            var entity = await _repository.UpdateHoldStatusAsync(
                id,
                holdStatus,
                cancellationToken);

            return entity == null ? null : MapToDto(entity);
        }

        // ENTITY TO DTO
        private static InventoryHoldDto MapToDto(
            InventoryHold entity)
        {
            return new InventoryHoldDto
            {
                Id = entity.Id,
                BookingId = entity.BookingId,
                RoomTypeId = entity.RoomTypeId,
                CheckInDate = entity.CheckInDate,
                CheckOutDate = entity.CheckOutDate,
                Quantity = entity.Quantity,
                ExpiresAt = entity.ExpiresAt,
                HoldStatus = entity.HoldStatus,
                CreatedAt = entity.CreatedAt
            };
        }
    }
}