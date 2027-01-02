using Application.Common.SystemMessage;
using Application.Dtos.Booking;
using Application.Dtos.Common;
using Application.Interface.Repository.Booking;
using Application.Interface.Services.Booking;
using Application.Interface.Services.Finance;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Booking
{
    public class BookingCancellationService : BaseService, IBookingCancellationService
    {
        private readonly IBookingCancellationRepository _repo;
        private readonly IRefundService _refunds;
        public BookingCancellationService(IBookingCancellationRepository repo, IRefundService refunds)
        {
            _repo = repo;
            _refunds = refunds;
        }

        public Task<ApiResponse<object>> CreateAsync(CreateCancellationDto dto, string userId, CancellationToken ct) =>
            _repo.ExecuteSerializableAsync(async () =>
            {
                var scope = BookingScope.Customer(userId);
                var booking = await _repo.GetBookingAsync(dto.BookingId, scope, ct);
                if (booking == null) return Fail(404, AppMessages.RecordNotFound);

                if (!CanCancel(booking)) return Fail(409, AppMessages.BookingCannotBeCancelled);
                if (await _repo.HasOpenRequestAsync(booking.Id, ct)) return Fail(409, AppMessages.CancellationAlreadyExists);

                var remarks = dto.Remarks?.Trim();
                var cancellation = new BookingCancellations
                {
                    BookingId = booking.Id,
                    CancellationNumber = $"CN{DateTime.UtcNow:yyMMdd}{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}",
                    RequestedBy = userId,
                    CancellationReason = string.IsNullOrEmpty(remarks) ? dto.Reason!.Value.ToString() : $"{dto.Reason}: {remarks}",
                    RefundEligibleAmount = CalculateRefund(booking),
                    CancellationStatus = nameof(BookingCancellationStatus.Requested),
                    CreateBy = userId
                };
                await _repo.AddAsync(cancellation, ct);
                await _repo.SaveChangesAsync(ct);

                var data = await _repo.GetAsync(cancellation.Id, scope, ct);
                return Ok(data, AppMessages.CancellationRequested, 201);
            }, ct);

        public async Task<ApiResponse<object>> GetAsync(int id, BookingScope scope, CancellationToken ct)
        {
            var data = await _repo.GetAsync(id, scope, ct);
            return data == null ? Fail(404, AppMessages.RecordNotFound) : Ok(data);
        }

        public async Task<ApiResponse<object>> GetListAsync(PaginationRequestDto dto, BookingCancellationStatus? status, BookingScope scope, CancellationToken ct)
        {
            if (dto.Page <= 0 || dto.PageSize is <= 0 or > 100)
                return Fail(400, AppMessages.InvalidPaginationParemeters);

            return Ok(await _repo.GetListAsync(dto, status?.ToString(), scope, ct));
        }

        public Task<ApiResponse<object>> ProcessAsync(int id, ProcessCancellationDto dto, string userId, CancellationToken ct) =>
            _repo.ExecuteSerializableAsync(async () =>
            {
                var cancellation = await _repo.GetForUpdateAsync(id, ct);
                if (cancellation == null) return Fail(404, AppMessages.RecordNotFound);

                var next = dto.Status!.Value;
                if (!Enum.TryParse<BookingCancellationStatus>(cancellation.CancellationStatus, out var current) ||
                    !NextStatuses(current).Contains(next))
                    return Fail(409, AppMessages.InvalidCancellationStatusChange);

                if (next == BookingCancellationStatus.Approved)
                {
                    var booking = await _repo.GetBookingAsync(cancellation.BookingId, BookingScope.Admin, ct);
                    if (booking == null || !CanCancel(booking, ignoreDate: true))
                        return Fail(409, AppMessages.BookingCannotBeCancelled);

                    if (dto.RefundAmount is { } amount)
                    {
                        if (amount > booking.PaidAmount) return Fail(400, AppMessages.InvalidRefundAmount);
                        cancellation.RefundEligibleAmount = amount;
                    }

                    CancelBooking(booking, userId, dto.Remarks?.Trim());
                }

                cancellation.CancellationStatus = next.ToString();
                cancellation.UpdateBy = userId;
                if (next is BookingCancellationStatus.Approved or BookingCancellationStatus.Rejected
                    or BookingCancellationStatus.Refunded)
                    cancellation.ProcessedAt = DateTime.UtcNow;

                await _repo.SaveChangesAsync(ct);
                if (next == BookingCancellationStatus.Approved)
                    await _refunds.CreateForCancellationAsync(cancellation.Id, userId, ct);
                var data = await _repo.GetAsync(id, BookingScope.Admin, ct);
                return Ok(data, AppMessages.CancellationProcessed);
            }, ct);

        private static bool CanCancel(Bookings b, bool ignoreDate = false) =>
            (ignoreDate || b.CheckInDate >= DateTime.UtcNow.Date) &&
            b.BookingStatus is nameof(BookingStatus.Pending) or nameof(BookingStatus.PaymentPending)
                or nameof(BookingStatus.Confirmed) or nameof(BookingStatus.PartiallyConfirmed) or nameof(BookingStatus.OnHold);

        private static void CancelBooking(Bookings booking, string userId, string? remarks)
        {
            var oldStatus = booking.BookingStatus;
            booking.BookingStatus = nameof(BookingStatus.Cancelled);
            booking.UpdateBy = userId;

            foreach (var item in booking.BookingItems.Where(i => i.IsActive))
            {
                item.ItemStatus = nameof(BookingItemStatus.Cancelled);
                foreach (var allocation in item.Allocations.Where(a => a.IsActive))
                    allocation.IsActive = false;
            }

            booking.StatusHistories.Add(new BookingStatusHistory
            {
                OldStatus = oldStatus,
                NewStatus = booking.BookingStatus,
                ChangedBy = userId,
                ChangedAt = DateTime.UtcNow,
                Remarks = remarks
            });
        }

        // Rate plan ki cancellation policy se refund. Paid amount se zyada kabhi nahi.
        private static decimal CalculateRefund(Bookings booking)
        {
            // CheckInDate IST midnight maan kar UTC
            var hoursLeft = (booking.CheckInDate.Date.AddHours(-5.5) - DateTime.UtcNow).TotalHours;
            decimal total = 0;

            foreach (var item in booking.BookingItems.Where(i => i.IsActive))
            {
                if (item.ratePlan is not { Refundable: true, CancellationPolicy: { } policy }) continue;

                var rule = policy.Rules
                    .Where(r => r.IsActive && hoursLeft >= r.HoursBeforeCheckIn)
                    .OrderByDescending(r => r.HoursBeforeCheckIn).ThenBy(r => r.RulePriority)
                    .FirstOrDefault();

                if (rule != null)
                    total += Math.Max(0, item.TotalAmount * rule.RefundPercentage / 100 - rule.FixedPenalty);
            }

            return Math.Round(Math.Min(total, booking.PaidAmount), 2, MidpointRounding.AwayFromZero);
        }

        private static BookingCancellationStatus[] NextStatuses(BookingCancellationStatus s) => s switch
        {
            BookingCancellationStatus.Requested => new[] { BookingCancellationStatus.UnderReview, BookingCancellationStatus.Approved, BookingCancellationStatus.Rejected },
            BookingCancellationStatus.UnderReview => new[] { BookingCancellationStatus.Approved, BookingCancellationStatus.Rejected },
            BookingCancellationStatus.Approved => new[] { BookingCancellationStatus.RefundPending, BookingCancellationStatus.Closed },
            BookingCancellationStatus.RefundPending => new[] { BookingCancellationStatus.Refunded },
            BookingCancellationStatus.Refunded => new[] { BookingCancellationStatus.Closed },
            BookingCancellationStatus.Rejected => new[] { BookingCancellationStatus.Closed },
            _ => Array.Empty<BookingCancellationStatus>()
        };
    }
}
