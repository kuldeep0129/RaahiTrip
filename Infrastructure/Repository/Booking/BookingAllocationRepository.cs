using Application.Dtos.Booking;
using Application.Interface.Repository.Booking;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Booking;
using Domain.Entity.Model.Inventory;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Booking
{
    public class BookingAllocationRepository : BookingRepositoryBase, IBookingAllocationRepository
    {
        public BookingAllocationRepository(ApplicationDbContext context) : base(context) { }

        public Task<BookingItem?> GetItemAsync(int bookingItemId, BookingScope scope, CancellationToken ct) =>
            _context.BookingItems.AsNoTracking().ForScope(scope)
                .Include(i => i.Booking)
                .FirstOrDefaultAsync(i => i.Id == bookingItemId, ct);

        public Task<InventoryUnit?> GetUnitAsync(long unitId, CancellationToken ct) =>
            _context.InventoryUnits.AsNoTracking().FirstOrDefaultAsync(u => u.Id == unitId, ct);

        // Kisi aur active allocation ya maintenance block se takrao
        public async Task<bool> IsUnitBusyAsync(long unitId, DateTime from, DateTime to, CancellationToken ct)
        {
            var allocated = await _context.Set<BookingItemAllocations>().AnyAsync(a =>
                a.IsActive && a.InventoryUnitId == unitId &&
                a.AssignedFrom < to && a.AssignedTo > from &&
                a.BookingItem!.ItemStatus != nameof(BookingItemStatus.Cancelled), ct);

            return allocated || await _context.InventoryBlocks.AnyAsync(b =>
                b.IsActive && b.InventoryUnitId == unitId && b.StartDate < to && b.EndDate > from, ct);
        }

        public Task<int> CountOverlapAsync(int bookingItemId, DateTime from, DateTime to, CancellationToken ct) =>
            _context.Set<BookingItemAllocations>().CountAsync(a =>
                a.IsActive && a.BookingItemId == bookingItemId && a.AssignedFrom < to && a.AssignedTo > from, ct);

        public Task<List<BookingAllocationResponseDto>> GetListAsync(int bookingItemId, bool activeOnly, CancellationToken ct) =>
            _context.Set<BookingItemAllocations>().AsNoTracking()
                .Where(a => a.BookingItemId == bookingItemId && (!activeOnly || a.IsActive))
                .OrderBy(a => a.AssignedFrom).ThenBy(a => a.Id)
                .Select(a => new BookingAllocationResponseDto
                {
                    Id = a.Id,
                    BookingItemId = a.BookingItemId,
                    InventoryUnitId = a.InventoryUnitId,
                    UnitCode = a.InventoryUnit!.UnitCode,
                    UnitName = a.InventoryUnit!.UnitName,
                    FloorOrZone = a.InventoryUnit!.FloorOrZone,
                    AssignedFrom = a.AssignedFrom,
                    AssignedTo = a.AssignedTo,
                    // Entity me status column nahi hai, isliye derive hota hai
                    AllocationStatus = a.BookingItem!.ItemStatus == nameof(BookingItemStatus.Cancelled)
                        ? nameof(BookingAllocationStatus.Cancelled)
                        : a.IsActive ? nameof(BookingAllocationStatus.Assigned) : nameof(BookingAllocationStatus.Released),
                    IsActive = a.IsActive
                })
                .ToListAsync(ct);

        public Task<BookingItemAllocations?> GetAsync(int id, BookingScope scope, CancellationToken ct)
        {
            var items = _context.BookingItems.ForScope(scope);
            return _context.Set<BookingItemAllocations>()
                .Include(a => a.BookingItem)
                .FirstOrDefaultAsync(a => a.Id == id && a.IsActive && items.Any(i => i.Id == a.BookingItemId), ct);
        }

        public async Task AddAsync(BookingItemAllocations allocation, CancellationToken ct) =>
            await _context.Set<BookingItemAllocations>().AddAsync(allocation, ct);
    }
}
