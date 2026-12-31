using Application.Common.SystemMessage;
using Application.Dtos.Booking;
using Application.Dtos.Common;
using Application.Dtos.Price;
using Application.Interface.Repository.Booking;
using Application.Interface.Services.Booking;
using Application.Interface.Services.Price;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Booking
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _repo;
        private readonly IRatePlanDailyPriceService _pricing;

        public BookingService(IBookingRepository repo, IRatePlanDailyPriceService pricing)
        {
            _repo = repo;
            _pricing = pricing;
        }

        public async Task<ApiResponse<object>> CreateAsync(CreateBookingDto dto, string userId, CancellationToken ct)
        {
            if (dto == null) return Fail(400, AppMessages.RequestBodyNull);

            var requests = dto.SpecialRequests?.Trim();
            if (requests?.Length > 1000 ||
                dto.Source is not (BookingSource.Website or BookingSource.AndroidApp or BookingSource.IOSApp))
                return Fail(400, AppMessages.InvalidBookingData);

            if (dto.EventId is { } eventId && !await _repo.EventExistsAsync(eventId, ct))
                return Fail(400, AppMessages.InvalidBookingData);

            // Price, dates, guests aur availability rules pricing service check karti hai
            var quote = await _pricing.CalculateAsync(dto.RatePlanId, dto.CheckInDate, dto.CheckOutDate, dto.Adults, dto.Children, ct);
            if (quote.Data is not StayPriceDto price) return quote;

            var room = await _repo.GetRatePlanRoomAsync(dto.RatePlanId, ct);
            if (room == null) return Fail(404, AppMessages.RecordNotFound);
            var stay = room.Value;

            var booking = new Bookings
            {
                BookingNumber = $"BK{DateTime.UtcNow:yyMMdd}{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}",
                UserId = userId,
                EventId = dto.EventId,
                BookingSource = dto.Source.ToString(),
                BookingStatus = BookingStatus.Pending.ToString(),
                CurrencyCode = "INR",
                CheckInDate = dto.CheckInDate.Date,
                CheckOutDate = dto.CheckOutDate.Date,
                TotalGuests = (short)(dto.Adults + dto.Children),
                SubTotal = price.SubTotal,
                DiscountAmount = 0,
                TaxAmount = price.TaxTotal,
                GrandTotal = price.GrandTotal,
                PaidAmount = 0,
                SpecialRequests = requests,
                IsActive = true
            };
            var item = new BookingItem
            {
                PropertyId = (int)stay.PropertyId,
                RoomTypeId = stay.RoomTypeId,
                RatePlanId = dto.RatePlanId,
                Quantity = 1,
                Adults = (short)dto.Adults,
                Children = (short)dto.Children,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                UnitPrice = price.SubTotal,
                TaxAmount = price.TaxTotal,
                TotalAmount = price.GrandTotal,
                ItemStatus = BookingItemStatus.Pending.ToString(),
                CreateBy = userId,
                Nights = price.Breakup.Select(n => new BookingItemNights
                {
                    StayDate = n.Date.Date,
                    BasePrice = n.BasePrice,
                    ExtraAdultPrice = n.ExtraAdultPrice,
                    ExtraChildPrice = n.ExtraChildPrice,
                    TaxPercentage = n.TaxPercentage,
                    TaxAmount = n.Tax,
                    TotalAmount = n.Total
                }).ToList()
            };
            booking.BookingItems.Add(item);
            booking.StatusHistories.Add(History(null, booking.BookingStatus, userId));

            await _repo.CreateAsync(booking, ct);
            await _repo.SaveChangesAsync(ct);

            return Ok(ToDto(booking), AppMessages.RecordCreated, 201);
        }

        public async Task<ApiResponse<object>> GetAsync(int? id, string? number, string? customerId, string? vendorId, CancellationToken ct)
        {
            if (id == null && string.IsNullOrWhiteSpace(number)) return Fail(400, AppMessages.InvalidId);

            var booking = await _repo.GetAsync(id, number?.Trim(), customerId, vendorId, ct);
            return booking == null
                ? Fail(404, AppMessages.RecordNotFound)
                : Ok(ToDto(booking), AppMessages.RecordFetchSuccess);
        }

        public async Task<ApiResponse<object>> GetListAsync(PaginationRequestDto dto, BookingFilterDto filter, string? vendorId, bool activeOnly, CancellationToken ct)
        {
            if (dto.Page <= 0 || dto.PageSize is <= 0 or > 100)
                return Fail(400, AppMessages.InvalidPaginationParemeters);

            var result = await _repo.GetListAsync(dto, filter, vendorId, activeOnly, ct);
            var data = new PagedResult<BookingResponseDto>
            {
                Items = result.Items.Select(ToDto).ToList(),
                TotalRecords = result.TotalRecords
            };
            return Ok(data, AppMessages.RecordFetchSuccess);
        }

        public async Task<ApiResponse<object>> UpdateSpecialRequestAsync(int id, UpdateSpecialRequestDto dto, string userId, CancellationToken ct)
        {
            if (dto == null || dto.SpecialRequests?.Trim().Length > 1000)
                return Fail(400, AppMessages.InvalidBookingData);

            var booking = await _repo.GetAsync(id, null, userId, null, ct);
            if (booking == null) return Fail(404, AppMessages.RecordNotFound);

            if (!Enum.TryParse<BookingStatus>(booking.BookingStatus, out var status) || NextStatuses(status).Length == 0)
                return Fail(409, AppMessages.BookingCannotBeChanged);

            booking.SpecialRequests = dto.SpecialRequests?.Trim();
            await _repo.SaveChangesAsync(ct);
            return Ok(ToDto(booking), AppMessages.RecordUpdated);
        }

        public async Task<ApiResponse<object>> UpdateStatusAsync(int id, UpdateBookingStatusDto dto, string userId, CancellationToken ct)
        {
            if (dto == null) return Fail(400, AppMessages.RequestBodyNull);

            var booking = await _repo.GetAsync(id, null, null, null, ct);
            if (booking == null || !booking.IsActive) return Fail(404, AppMessages.RecordNotFound);

            if (!Enum.TryParse<BookingStatus>(booking.BookingStatus, out var current) ||
                !NextStatuses(current).Contains(dto.Status))
                return Fail(409, AppMessages.InvalidStatusChange);

            booking.StatusHistories.Add(History(booking.BookingStatus, dto.Status.ToString(), userId));
            booking.BookingStatus = dto.Status.ToString();
            SyncItems(booking, dto.Status);
            if (dto.Status == BookingStatus.Confirmed) booking.ConfirmedAt = DateTime.UtcNow;

            await _repo.SaveChangesAsync(ct);
            return Ok(ToDto(booking), AppMessages.RecordUpdated);
        }

        public async Task<ApiResponse<object>> UpdateActiveStatusAsync(int id, CancellationToken ct)
        {
            var booking = await _repo.GetAsync(id, null, null, null, ct);
            if (booking == null) return Fail(404, AppMessages.RecordNotFound);

            booking.IsActive = !booking.IsActive;   // soft delete / restore
            await _repo.SaveChangesAsync(ct);
            return Ok(ToDto(booking), AppMessages.RecordUpdated);
        }

        private static BookingStatusHistory History(string? oldStatus, string newStatus, string userId) => new()
        {
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedBy = userId,
            ChangedAt = DateTime.UtcNow
        };

        private static void SyncItems(Bookings booking, BookingStatus status)
        {
            BookingItemStatus? itemStatus = status switch
            {
                BookingStatus.Confirmed => BookingItemStatus.Confirmed,
                BookingStatus.Cancelled or BookingStatus.Failed or BookingStatus.Expired => BookingItemStatus.Cancelled,
                BookingStatus.Completed => BookingItemStatus.Completed,
                BookingStatus.NoShow => BookingItemStatus.NoShow,
                _ => null
            };
            if (itemStatus == null) return;

            foreach (var item in booking.BookingItems.Where(i => i.IsActive))
                item.ItemStatus = itemStatus.Value.ToString();
        }

        // Kis status se kis status me ja sakte hain (khali = final status)
        private static BookingStatus[] NextStatuses(BookingStatus s) => s switch
        {
            BookingStatus.Pending => new[] { BookingStatus.PaymentPending, BookingStatus.Confirmed, BookingStatus.OnHold, BookingStatus.Failed, BookingStatus.Cancelled, BookingStatus.Expired },
            BookingStatus.PaymentPending => new[] { BookingStatus.Confirmed, BookingStatus.PartiallyConfirmed, BookingStatus.OnHold, BookingStatus.Failed, BookingStatus.Cancelled, BookingStatus.Expired },
            BookingStatus.OnHold => new[] { BookingStatus.PaymentPending, BookingStatus.Confirmed, BookingStatus.Cancelled, BookingStatus.Expired },
            BookingStatus.PartiallyConfirmed => new[] { BookingStatus.Confirmed, BookingStatus.Cancelled },
            BookingStatus.Confirmed => new[] { BookingStatus.Completed, BookingStatus.NoShow, BookingStatus.Cancelled },
            _ => Array.Empty<BookingStatus>()
        };

        private static BookingResponseDto ToDto(Bookings b) => new()
        {
            Id = b.Id,
            BookingNumber = b.BookingNumber,
            UserId = b.UserId,
            EventId = b.EventId,
            BookingSource = b.BookingSource,
            BookingStatus = b.BookingStatus,
            CurrencyCode = b.CurrencyCode,
            CheckInDate = b.CheckInDate,
            CheckOutDate = b.CheckOutDate,
            TotalGuests = b.TotalGuests,
            SubTotal = b.SubTotal,
            DiscountAmount = b.DiscountAmount,
            TaxAmount = b.TaxAmount,
            GrandTotal = b.GrandTotal,
            PaidAmount = b.PaidAmount,
            SpecialRequests = b.SpecialRequests,
            ConfirmedAt = b.ConfirmedAt,
            IsActive = b.IsActive
        };

        private static ApiResponse<object> Ok(object data, string message, int code = 200) =>
            new() { Success = true, StatusCode = code, Message = message, Data = data };

        private static ApiResponse<object> Fail(int code, string message) =>
            new() { Success = false, StatusCode = code, Message = message };
    }
}
