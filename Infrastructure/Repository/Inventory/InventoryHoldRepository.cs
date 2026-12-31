using Application.Interface.Repository.Inventory;
using Domain.Entity.Model.Inventory;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Inventory
{
    public class InventoryHoldRepository : IInventoryHoldRepository
    {
        private readonly ApplicationDbContext _context;

        public InventoryHoldRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public async Task<List<InventoryHold>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await _context.InventoryHolds
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        // GET BY ROOM TYPE
        public async Task<List<InventoryHold>> GetByRoomTypeIdAsync(
            long roomTypeId,
            CancellationToken cancellationToken)
        {
            return await _context.InventoryHolds
                .AsNoTracking()
                .Where(x => x.RoomTypeId == roomTypeId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        // GET BY ID
        public async Task<InventoryHold?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            return await _context.InventoryHolds
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }

        // CHECK ROOM TYPE
        public async Task<bool> RoomTypeExistsAsync(
            long roomTypeId,
            CancellationToken cancellationToken)
        {
            return await _context.RoomTypes
                .AnyAsync(
                    x => x.Id == roomTypeId && x.IsActive,
                    cancellationToken);
        }

        // CREATE HOLD WITH INVENTORY CHECK
        public async Task<InventoryHold> CreateHoldAsync(
            InventoryHold entity,
            CancellationToken cancellationToken)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (entity.CheckOutDate.Date <= entity.CheckInDate.Date)
                throw new ArgumentException(
                    "CheckOutDate must be greater than CheckInDate.");

            if (entity.Quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            if (entity.ExpiresAt <= DateTime.UtcNow)
                throw new ArgumentException(
                    "Hold expiry must be a future time.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                int requiredDays =
                    (entity.CheckOutDate.Date -
                     entity.CheckInDate.Date).Days;

                var dailyInventories = await _context.InventoryDailies
                    .Where(x =>
                        x.RoomTypeId == entity.RoomTypeId &&
                        x.InventoryDate >= entity.CheckInDate.Date &&
                        x.InventoryDate < entity.CheckOutDate.Date &&
                        x.IsActive)
                    .OrderBy(x => x.InventoryDate)
                    .ToListAsync(cancellationToken);

                // Every requested date must have an inventory record
                if (dailyInventories.Count != requiredDays)
                {
                    throw new InvalidOperationException(
                        "Inventory is not configured for all requested dates.");
                }

                // Check availability for every date
                foreach (var daily in dailyInventories)
                {
                    int availableUnits =
                        daily.TotalUnits -
                        daily.BlockedUnits -
                        daily.HeldUnits -
                        daily.BookedUnits;

                    if (availableUnits < entity.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient inventory for date {daily.InventoryDate:yyyy-MM-dd}.");
                    }
                }

                // Reserve inventory for all requested dates
                foreach (var daily in dailyInventories)
                {
                    daily.HeldUnits += entity.Quantity;
                }

                entity.HoldStatus = "ACTIVE";
                entity.CreatedAt = DateTime.UtcNow;

                await _context.InventoryHolds.AddAsync(
                    entity,
                    cancellationToken);

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return entity;
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync(cancellationToken);

                throw new InvalidOperationException(
                    "Inventory was modified by another request. Please try again.");
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        // UPDATE HOLD STATUS
        public async Task<InventoryHold?> UpdateHoldStatusAsync(
            long id,
            string holdStatus,
            CancellationToken cancellationToken)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                var hold = await _context.InventoryHolds
                    .FirstOrDefaultAsync(
                        x => x.Id == id,
                        cancellationToken);

                if (hold == null)
                    return null;

                if (hold.HoldStatus != "ACTIVE")
                {
                    throw new InvalidOperationException(
                        "Only ACTIVE holds can change their status.");
                }

                if (holdStatus != "CONFIRMED" &&
                    holdStatus != "RELEASED" &&
                    holdStatus != "EXPIRED")
                {
                    throw new ArgumentException(
                        "Invalid hold status.");
                }

                if (holdStatus == "CONFIRMED" &&
                    hold.ExpiresAt <= DateTime.UtcNow)
                {
                    throw new InvalidOperationException(
                        "Expired hold cannot be confirmed.");
                }

                if (holdStatus == "EXPIRED" &&
                    hold.ExpiresAt > DateTime.UtcNow)
                {
                    throw new InvalidOperationException(
                        "Hold expiry time has not been reached.");
                }

                var dailyInventories = await _context.InventoryDailies
                    .Where(x =>
                        x.RoomTypeId == hold.RoomTypeId &&
                        x.InventoryDate >= hold.CheckInDate.Date &&
                        x.InventoryDate < hold.CheckOutDate.Date)
                    .OrderBy(x => x.InventoryDate)
                    .ToListAsync(cancellationToken);

                int requiredDays =
                    (hold.CheckOutDate.Date -
                     hold.CheckInDate.Date).Days;

                if (dailyInventories.Count != requiredDays)
                {
                    throw new InvalidOperationException(
                        "Inventory records are missing for this hold.");
                }

                foreach (var daily in dailyInventories)
                {
                    if (daily.HeldUnits < hold.Quantity)
                    {
                        throw new InvalidOperationException(
                            "Held inventory quantity is inconsistent.");
                    }
                }

                // Release held inventory
                foreach (var daily in dailyInventories)
                {
                    daily.HeldUnits -= hold.Quantity;

                    // Confirmed inventory becomes booked inventory
                    if (holdStatus == "CONFIRMED")
                    {
                        daily.BookedUnits += hold.Quantity;
                    }
                }

                hold.HoldStatus = holdStatus;

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return hold;
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync(cancellationToken);

                throw new InvalidOperationException(
                    "Inventory was modified by another request. Please try again.");
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}