
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;
using Application.Interface.Repository.Inventory;
using Application.Interface.Services.Inventory;
using Domain.Entity.Model.Inventory;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class InventoryDailyService : IInventoryDailyService
    {
        private readonly IInventoryDailyRepository _repository;

        public InventoryDailyService(
            IInventoryDailyRepository repository)
        {
            _repository = repository;
        }

        // GET ALL
        public async Task<List<InventoryDailyDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var entities = await _repository.GetAllAsync(
                cancellationToken);

            return entities.Select(MapToDto).ToList();
        }

        // GET BY ROOM TYPE
        public async Task<List<InventoryDailyDto>> GetByRoomTypeIdAsync(
            long roomTypeId,
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken)
        {
            if (roomTypeId <= 0)
                throw new ArgumentException("Valid RoomTypeId is required.");

            if (fromDate.Date > toDate.Date)
                throw new ArgumentException(
                    "FromDate cannot be greater than ToDate.");

            var entities = await _repository.GetByRoomTypeIdAsync(
                roomTypeId,
                fromDate.Date,
                toDate.Date,
                cancellationToken);

            return entities.Select(MapToDto).ToList();
        }

        // GET BY ID
        public async Task<InventoryDailyDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
                throw new ArgumentException("Valid inventory Id is required.");

            var entity = await _repository.GetByIdAsync(
                id,
                cancellationToken);

            return entity == null ? null : MapToDto(entity);
        }

        // CREATE
        public async Task<InventoryDailyDto> CreateAsync(
            InventoryDailyRequest request,
            CancellationToken cancellationToken)
        {
            if (request == null)
                throw new ArgumentException("Request is required.");

            if (request.RoomTypeId <= 0)
                throw new ArgumentException("Valid RoomTypeId is required.");

            if (request.InventoryDate == default)
                throw new ArgumentException("InventoryDate is required.");

            if (request.TotalUnits < 0)
                throw new ArgumentException("TotalUnits cannot be negative.");

            var roomTypeExists = await _repository.RoomTypeExistsAsync(
                request.RoomTypeId,
                cancellationToken);

            if (!roomTypeExists)
                throw new ArgumentException(
                    "Room type does not exist or is inactive.");

            var inventoryDate = request.InventoryDate.Date;

            var dateExists = await _repository.InventoryDateExistsAsync(
                request.RoomTypeId,
                inventoryDate,
                null,
                cancellationToken);

            if (dateExists)
                throw new ArgumentException(
                    "Inventory already exists for this RoomType and date.");

            var entity = new InventoryDaily
            {
                RoomTypeId = request.RoomTypeId,
                InventoryDate = inventoryDate,
                TotalUnits = request.TotalUnits,
                BlockedUnits = 0,
                HeldUnits = 0,
                BookedUnits = 0,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity, cancellationToken);

            await _repository.SaveChangesAsync(cancellationToken);

            return MapToDto(entity);
        }

        // UPDATE
        public async Task<InventoryDailyDto?> UpdateAsync(
            long id,
            InventoryDailyRequest request,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
                throw new ArgumentException("Valid inventory Id is required.");

            if (request == null)
                throw new ArgumentException("Request is required.");

            if (request.RoomTypeId <= 0)
                throw new ArgumentException("Valid RoomTypeId is required.");

            if (request.InventoryDate == default)
                throw new ArgumentException("InventoryDate is required.");

            if (request.TotalUnits < 0)
                throw new ArgumentException("TotalUnits cannot be negative.");

            if (string.IsNullOrWhiteSpace(request.Version))
                throw new ArgumentException("Inventory version is required.");

            var entity = await _repository.GetByIdAsync(
                id,
                cancellationToken);

            if (entity == null)
                return null;

            // RoomTypeId and InventoryDate cannot be changed
            if (entity.RoomTypeId != request.RoomTypeId ||
                entity.InventoryDate.Date != request.InventoryDate.Date)
            {
                throw new ArgumentException(
                    "RoomTypeId and InventoryDate cannot be changed for an existing inventory record.");
            }

            var roomTypeExists = await _repository.RoomTypeExistsAsync(
                request.RoomTypeId,
                cancellationToken);

            if (!roomTypeExists)
                throw new ArgumentException(
                    "Room type does not exist or is inactive.");

            int occupiedUnits =
                entity.BlockedUnits +
                entity.HeldUnits +
                entity.BookedUnits;

            if (request.TotalUnits < occupiedUnits)
                throw new ArgumentException(
                    "TotalUnits cannot be less than BlockedUnits + HeldUnits + BookedUnits.");

            byte[] versionBytes;

            try
            {
                versionBytes = Convert.FromBase64String(request.Version);
            }
            catch (FormatException)
            {
                throw new ArgumentException(
                    "Invalid inventory version format.");
            }

            if (versionBytes.Length != 8)
                throw new ArgumentException("Invalid inventory version.");

            _repository.SetOriginalVersion(entity, versionBytes);

            // Only TotalUnits can be updated
            entity.TotalUnits = request.TotalUnits;

            try
            {
                await _repository.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "Inventory record was modified by another user. Please refresh and try again.");
            }

            return MapToDto(entity);
        }

        // UPDATE STATUS
        public async Task<bool> UpdateStatusAsync(
            long id,
            bool isActive,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
                throw new ArgumentException("Valid inventory Id is required.");

            var entity = await _repository.GetByIdAsync(
                id,
                cancellationToken);

            if (entity == null)
                return false;

            entity.IsActive = isActive;

            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }

        // ENTITY TO DTO
        private static InventoryDailyDto MapToDto(
            InventoryDaily entity)
        {
            return new InventoryDailyDto
            {
                Id = entity.Id,
                RoomTypeId = entity.RoomTypeId,
                InventoryDate = entity.InventoryDate,
                TotalUnits = entity.TotalUnits,
                BlockedUnits = entity.BlockedUnits,
                HeldUnits = entity.HeldUnits,
                BookedUnits = entity.BookedUnits,

                AvailableUnits =
                    entity.TotalUnits -
                    entity.BlockedUnits -
                    entity.HeldUnits -
                    entity.BookedUnits,

                IsActive = entity.IsActive,
                Version = Convert.ToBase64String(entity.Version),
                CreatedAt = entity.CreatedAt
            };
        }
    }
}
