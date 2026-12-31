using Application.Dtos.Booking;
using Application.Dtos.Common;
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
    public class BookingCancellationRepository : BookingRepositoryBase, IBookingCancellationRepository
    {
        public BookingCancellationRepository(ApplicationDbContext context) : base(context) { }

        public Task<Bookings?> GetBookingAsync(int bookingId, BookingScope scope, CancellationToken ct) =>
            _context.Bookings.ForScope(scope)
                .Include(b => b.BookingItems).ThenInclude(i => i.Allocations)
                .Include(b => b.BookingItems).ThenInclude(i => i.ratePlan!)
                    .ThenInclude(r => r.CancellationPolicy!).ThenInclude(p => p.Rules)
                .AsSplitQuery()
                .FirstOrDefaultAsync(b => b.Id == bookingId, ct);

        public Task<bool> HasOpenRequestAsync(int bookingId, CancellationToken ct) =>
            _context.Set<BookingCancellations>().AnyAsync(c => c.BookingId == bookingId && c.IsActive &&
                c.CancellationStatus != nameof(BookingCancellationStatus.Rejected) &&
                c.CancellationStatus != nameof(BookingCancellationStatus.Closed), ct);

        public Task<BookingCancellations?> GetForUpdateAsync(int id, CancellationToken ct) =>
            _context.Set<BookingCancellations>().FirstOrDefaultAsync(c => c.Id == id && c.IsActive, ct);

        public Task<CancellationResponseDto?> GetAsync(int id, BookingScope scope, CancellationToken ct) =>
            Project(Scoped(scope).Where(c => c.Id == id), scope).FirstOrDefaultAsync(ct);

        public async Task<PagedResult<CancellationResponseDto>> GetListAsync(PaginationRequestDto dto, string? status, BookingScope scope, CancellationToken ct)
        {
            var query = Scoped(scope);
            if (status != null) query = query.Where(c => c.CancellationStatus == status);

            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
            var items = await Project(query.OrderByDescending(c => c.Id).Skip(skip).Take(dto.PageSize), scope).ToListAsync(ct);

            return new PagedResult<CancellationResponseDto> { Items = items, TotalRecords = total };
        }

        public async Task AddAsync(BookingCancellations cancellation, CancellationToken ct) =>
            await _context.Set<BookingCancellations>().AddAsync(cancellation, ct);

        private IQueryable<BookingCancellations> Scoped(BookingScope scope)
        {
            var bookings = _context.Bookings.ForScope(scope);
            return _context.Set<BookingCancellations>().AsNoTracking()
                .Where(c => c.IsActive && bookings.Any(b => b.Id == c.BookingId));
        }

        private static IQueryable<CancellationResponseDto> Project(IQueryable<BookingCancellations> query, BookingScope scope)
        {
            var hideUser = scope.VendorId != null;
            return query.Select(c => new CancellationResponseDto
            {
                Id = c.Id,
                BookingId = c.BookingId,
                BookingNumber = c.Booking!.BookingNumber,
                CancellationNumber = c.CancellationNumber,
                RequestedBy = hideUser ? null : c.RequestedBy,
                CancellationReason = c.CancellationReason,
                RefundEligibleAmount = c.RefundEligibleAmount,
                CancellationStatus = c.CancellationStatus,
                RequestedAt = c.CreateAt,
                ProcessedAt = c.ProcessedAt
            });
        }
    }
}
