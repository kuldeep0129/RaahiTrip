using Application.Dtos.Booking;
using Application.Interface.Repository.Booking;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Booking;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Booking
{
    public class BookingItemRepository : IBookingItemRepository
    {
        private readonly ApplicationDbContext _context;

        public BookingItemRepository(ApplicationDbContext context) => _context = context;

        public Task<bool> BookingExistsAsync(int bookingId, string? customerId, CancellationToken ct) =>
            _context.Bookings.AnyAsync(b => b.Id == bookingId &&
                (customerId == null || (b.UserId == customerId && b.IsActive)), ct);

        public Task<List<BookingItemResponseDto>> GetListAsync(int bookingId, string? customerId, string? vendorId, CancellationToken ct) =>
            Scoped(customerId, vendorId)
                .Where(i => i.BookingId == bookingId)
                .OrderBy(i => i.Id)
                .Select(i => new BookingItemResponseDto
                {
                    Id = i.Id,
                    BookingId = i.BookingId,
                    PropertyId = i.PropertyId,
                    PropertyName = i.Property!.PropertyName,
                    RoomTypeId = i.RoomTypeId,
                    RoomTypeName = i.RoomType!.RoomTypeName,
                    RatePlanId = i.RatePlanId,
                    RatePlanName = i.ratePlan!.RatePlanName,
                    MealPlan = i.ratePlan!.MealPlan,
                    Quantity = i.Quantity,
                    Adults = i.Adults,
                    Children = i.Children,
                    CheckInDate = i.CheckInDate,
                    CheckOutDate = i.CheckOutDate,
                    UnitPrice = i.UnitPrice,
                    TaxAmount = i.TaxAmount,
                    TotalAmount = i.TotalAmount,
                    ItemStatus = i.ItemStatus,
                    IsActive = i.IsActive
                })
                .ToListAsync(ct);

        public Task<BookingItemDetailDto?> GetByIdAsync(int id, string? customerId, string? vendorId, CancellationToken ct)
        {
            var isVendor = vendorId != null;
            var visible = BookingGuestRules.VendorVisibleStatuses;

            return Scoped(customerId, vendorId)
                .Where(i => i.Id == id)
                .Select(i => new BookingItemDetailDto
                {
                    Id = i.Id,
                    BookingId = i.BookingId,
                    PropertyId = i.PropertyId,
                    PropertyName = i.Property!.PropertyName,
                    RoomTypeId = i.RoomTypeId,
                    RoomTypeName = i.RoomType!.RoomTypeName,
                    RatePlanId = i.RatePlanId,
                    RatePlanName = i.ratePlan!.RatePlanName,
                    MealPlan = i.ratePlan!.MealPlan,
                    Quantity = i.Quantity,
                    Adults = i.Adults,
                    Children = i.Children,
                    CheckInDate = i.CheckInDate,
                    CheckOutDate = i.CheckOutDate,
                    UnitPrice = i.UnitPrice,
                    TaxAmount = i.TaxAmount,
                    TotalAmount = i.TotalAmount,
                    ItemStatus = i.ItemStatus,
                    IsActive = i.IsActive,
                    Nights = i.Nights
                        .Where(n => n.IsActive)
                        .OrderBy(n => n.StayDate)
                        .Select(n => new BookingItemNightDto
                        {
                            StayDate = n.StayDate,
                            BasePrice = n.BasePrice,
                            ExtraAdultPrice = n.ExtraAdultPrice,
                            ExtraChildPrice = n.ExtraChildPrice,
                            TaxPercentage = n.TaxPercentage,
                            TaxAmount = n.TaxAmount,
                            TotalAmount = n.TotalAmount
                        }).ToList(),
                    Guests = i.Guests
                        .Where(g => g.IsActive && (!isVendor || visible.Contains(i.Booking!.BookingStatus)))
                        .OrderBy(g => g.Id)
                        .Select(g => new BookingItemGuestDto
                        {
                            Id = g.Id,
                            GuestName = g.GuestName,
                            GuestType = g.GuestType,
                            Age = g.Age,
                            Gender = g.Gender,
                            Phone = !isVendor || g.GuestType == nameof(BookingGuestType.PrimaryGuest) ? g.Phone : null
                        }).ToList(),
                    Allocations = i.Allocations
                        .Where(a => a.IsActive)
                        .OrderBy(a => a.AssignedFrom)
                        .Select(a => new BookingItemAllocationDto
                        {
                            InventoryUnitId = a.InventoryUnitId,
                            UnitCode = a.InventoryUnit!.UnitCode,
                            UnitName = a.InventoryUnit!.UnitName,
                            AssignedFrom = a.AssignedFrom,
                            AssignedTo = a.AssignedTo
                        }).ToList()
                })
                .AsSplitQuery()
                .FirstOrDefaultAsync(ct);
        }

        // Saari ownership security ek hi jagah
        private IQueryable<BookingItem> Scoped(string? customerId, string? vendorId)
        {
            IQueryable<BookingItem> query = _context.BookingItems.AsNoTracking();

            if (customerId != null)
                query = query.Where(i => i.IsActive && i.Booking!.IsActive && i.Booking.UserId == customerId);

            if (vendorId != null)
                query = query.Where(i => i.IsActive && i.Booking!.IsActive && i.Property!.userId == vendorId);

            return query;
        }
    }
}
