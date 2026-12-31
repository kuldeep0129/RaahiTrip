using Application.Dtos.Booking;
using Application.Dtos.Common;
using Application.Interface.Repository.Booking;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Booking;
using Domain.Entity.Model.Master.Events;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Booking
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _context;

        public BookingRepository(ApplicationDbContext context) => _context = context;

        private IQueryable<Bookings> OwnedByVendor(IQueryable<Bookings> query, string vendorId)
        {
            return query.Where(b => b.BookingItems.Any(i => i.IsActive && i.Property!.userId == vendorId));
        }

        public Task<Bookings?> GetAsync(int? id, string? number, string? customerId, string? vendorId, CancellationToken ct)
        {
            IQueryable<Bookings> query = _context.Set<Bookings>();

            if (id != null) query = query.Where(x => x.Id == id);
            if (number != null) query = query.Where(x => x.BookingNumber == number);
            if (customerId != null) query = query.Where(x => x.UserId == customerId && x.IsActive);
            if (vendorId != null) query = OwnedByVendor(query.Where(x => x.IsActive), vendorId);

            return query.Include(x => x.BookingItems).FirstOrDefaultAsync(ct);
        }

        public async Task<PagedResult<Bookings>> GetListAsync(PaginationRequestDto dto, BookingFilterDto filter, string? vendorId, bool activeOnly, CancellationToken ct)
        {
            IQueryable<Bookings> query = _context.Set<Bookings>().AsNoTracking();

            if (activeOnly) query = query.Where(x => x.IsActive);
            else query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            if (vendorId != null) query = OwnedByVendor(query, vendorId);
            if (!string.IsNullOrWhiteSpace(filter.UserId)) query = query.Where(x => x.UserId == filter.UserId);
            if (filter.Status is { } s)
            {
                var status = s.ToString();
                query = query.Where(x => x.BookingStatus == status);
            }
            if (filter.FromDate is { } from) query = query.Where(x => x.CheckInDate >= from.Date);
            if (filter.ToDate is { } to) query = query.Where(x => x.CheckInDate <= to.Date);
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var term = filter.Search.Trim();
                query = query.Where(x => x.BookingNumber.Contains(term));
            }

            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
            var items = await query.OrderByDescending(x => x.Id).Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<Bookings> { Items = items, TotalRecords = total };
        }

        public Task<bool> EventExistsAsync(long id, CancellationToken ct) =>
            _context.Set<Event>().AnyAsync(x => x.Id == id && x.IsActive, ct);

        public async Task<(long RoomTypeId, long PropertyId)?> GetRatePlanRoomAsync(int ratePlanId, CancellationToken ct)
        {
            var room = await (from plan in _context.RatePlans
                              join type in _context.RoomTypes on plan.RoomTypeId equals type.Id
                              where plan.Id == ratePlanId
                              select new { type.Id, type.PropertyId }).FirstOrDefaultAsync(ct);

            return room == null ? null : (room.Id, room.PropertyId);
        }

        public async Task CreateAsync(Bookings booking, CancellationToken ct) =>
            await _context.Set<Bookings>().AddAsync(booking, ct);

        public Task SaveChangesAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);

    }
}
