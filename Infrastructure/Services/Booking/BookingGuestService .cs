using Application.Common.SystemMessage;
using Application.Dtos.Booking;
using Application.Dtos.Common;
using Application.Interface.Repository.Booking;
using Application.Interface.Services.Booking;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Booking;
using Infrastructure.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Booking
{
    public class BookingGuestService : IBookingGuestService
    {
        private readonly IBookingGuestRepository _repo;
        private readonly AccountNumberProtector _protector;   // AES-GCM

        public BookingGuestService(IBookingGuestRepository repo, AccountNumberProtector protector)
        {
            _repo = repo;
            _protector = protector;
        }

        public Task<ApiResponse<object>> CreateAsync(CreateBookingGuestDto dto, string userId, CancellationToken ct) =>
            _repo.ExecuteSerializableAsync(async () =>
            {
                var item = await _repo.GetItemAsync(dto.BookingItemId, userId, null, ct);
                if (item == null) return Fail(404, AppMessages.RecordNotFound);
                if (!CanModify(item)) return Fail(409, AppMessages.GuestsCannotBeChanged);

                var guest = new BookingGuests { BookingItemId = item.Id, IsActive = true, CreateBy = userId };

                var error = await ApplyAsync(guest, item, dto, ct);
                if (error != null) return error;

                await _repo.AddAsync(guest, ct);
                await _repo.SaveChangesAsync(ct);
                return Ok(ToDto(guest), AppMessages.RecordCreated, 201);
            }, ct);

        public Task<ApiResponse<object>> UpdateAsync(int id, UpdateBookingGuestDto dto, string userId, CancellationToken ct) =>
            _repo.ExecuteSerializableAsync(async () =>
            {
                var guest = await _repo.GetGuestAsync(id, userId, ct);
                if (guest == null) return Fail(404, AppMessages.RecordNotFound);

                var item = await _repo.GetItemAsync(guest.BookingItemId, userId, null, ct);
                if (item == null) return Fail(404, AppMessages.RecordNotFound);
                if (!CanModify(item)) return Fail(409, AppMessages.GuestsCannotBeChanged);

                var error = await ApplyAsync(guest, item, dto, ct);
                if (error != null) return error;

                guest.UpdateBy = userId;
                await _repo.SaveChangesAsync(ct);
                return Ok(ToDto(guest), AppMessages.RecordUpdated);
            }, ct);

        public async Task<ApiResponse<object>> DeleteAsync(int id, string userId, CancellationToken ct)
        {
            var guest = await _repo.GetGuestAsync(id, userId, ct);
            if (guest == null) return Fail(404, AppMessages.RecordNotFound);

            var item = await _repo.GetItemAsync(guest.BookingItemId, userId, null, ct);
            if (item == null) return Fail(404, AppMessages.RecordNotFound);
            if (!CanModify(item)) return Fail(409, AppMessages.GuestsCannotBeChanged);

            guest.IsActive = false;   // soft delete
            guest.UpdateBy = userId;
            await _repo.SaveChangesAsync(ct);
            return new() { Success = true, StatusCode = 200, Message = AppMessages.RecordDeleted };
        }

        public async Task<ApiResponse<object>> GetListAsync(int bookingItemId, string? customerId, string? vendorId, CancellationToken ct)
        {
            if (bookingItemId <= 0) return Fail(400, AppMessages.InvalidId);

            var item = await _repo.GetItemAsync(bookingItemId, customerId, vendorId, ct);
            if (item == null) return Fail(404, AppMessages.RecordNotFound);

            var isVendor = vendorId != null;
            if (isVendor && !BookingGuestRules.VendorVisibleStatuses.Contains(item.Booking!.BookingStatus))
                return Fail(403, AppMessages.GuestDetailsNotAvailable);

            var isAdmin = customerId == null && vendorId == null;
            var guests = await _repo.GetGuestsAsync(bookingItemId, activeOnly: !isAdmin, ct);
            var data = guests.Select(ToDto).ToList();

            // Vendor ko sirf primary guest ka phone
            if (isVendor)
                data.Where(g => g.GuestType != nameof(BookingGuestType.PrimaryGuest)).ToList()
                    .ForEach(g => g.Phone = null);

            return Ok(data, AppMessages.RecordFetchSuccess);
        }

        // Validate karke values entity me set karta hai; null = sab sahi
        private async Task<ApiResponse<object>?> ApplyAsync(BookingGuests guest, BookingItem item, UpdateBookingGuestDto dto, CancellationToken ct)
        {
            var name = dto.GuestName.Trim();
            var type = dto.GuestType!.Value;
            var phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();

            var ageOk = dto.Age == null || type switch
            {
                BookingGuestType.Infant => dto.Age < 2,
                BookingGuestType.Child => dto.Age is >= 2 and < 18,
                _ => dto.Age >= 18
            };

            if (name.Length < 2 || !ageOk || (type == BookingGuestType.PrimaryGuest && phone == null))
                return Fail(400, AppMessages.InvalidGuestData);

            var others = (await _repo.GetGuestsAsync(item.Id, true, ct)).Where(g => g.Id != guest.Id).ToList();
            int Count(params BookingGuestType[] types) => others.Count(g => types.Any(t => g.GuestType == t.ToString()));

            if (type == BookingGuestType.PrimaryGuest && Count(BookingGuestType.PrimaryGuest) > 0)
                return Fail(409, AppMessages.PrimaryGuestExists);

            var full = type switch
            {
                BookingGuestType.Child => Count(BookingGuestType.Child) >= item.Children,
                BookingGuestType.Infant => Count(BookingGuestType.Infant) >= item.Quantity * 2,
                _ => Count(BookingGuestType.PrimaryGuest, BookingGuestType.Adult) >= item.Adults
            };
            if (full) return Fail(409, AppMessages.GuestLimitReached);

            var number = dto.IDNumber?.Replace(" ", "").Replace("-", "").ToUpperInvariant();
            if (string.IsNullOrEmpty(number)) number = null;

            if (dto.IDType != null || number != null)
            {
                var idTypeOk = dto.IDType is BookingDocumentType.AadhaarCard or BookingDocumentType.Passport
                    or BookingDocumentType.DrivingLicense or BookingDocumentType.VoterId
                    or BookingDocumentType.PANCard or BookingDocumentType.GovernmentId;

                // Same IDType ke saath number na bhejein to purana number rahega
                var keepOld = number == null && guest.IDNumberEncrypted != null && guest.IDType == dto.IDType?.ToString();

                if (!idTypeOk || (!keepOld && (number == null || number.Length is < 4 or > 20 || !number.All(char.IsAsciiLetterOrDigit))))
                    return Fail(400, AppMessages.InvalidGuestId);

                if (number != null)
                {
                    guest.IDType = dto.IDType!.Value.ToString();
                    guest.IDNumberEncrypted = _protector.Encrypt(number);
                }
            }

            guest.GuestName = name;
            guest.GuestType = type.ToString();
            guest.Age = dto.Age;
            guest.Gender = dto.Gender?.ToString();
            guest.Phone = phone;
            return null;
        }

        private static bool CanModify(BookingItem item) =>
            item.CheckOutDate >= DateTime.UtcNow.Date &&
            item.Booking!.BookingStatus is not (nameof(BookingStatus.Cancelled) or nameof(BookingStatus.Completed)
                or nameof(BookingStatus.Failed) or nameof(BookingStatus.Expired) or nameof(BookingStatus.NoShow)) &&
            item.ItemStatus is not (nameof(BookingItemStatus.Cancelled) or nameof(BookingItemStatus.Rejected)
                or nameof(BookingItemStatus.CheckedIn) or nameof(BookingItemStatus.CheckedOut)
                or nameof(BookingItemStatus.NoShow) or nameof(BookingItemStatus.Completed));

        private BookingGuestResponseDto ToDto(BookingGuests g) => new()
        {
            Id = g.Id,
            BookingItemId = g.BookingItemId,
            GuestName = g.GuestName,
            GuestType = g.GuestType,
            Age = g.Age,
            Gender = g.Gender,
            Phone = g.Phone,
            IDType = g.IDType,
            IDNumberMasked = Mask(g.IDNumberEncrypted),
            IsActive = g.IsActive
        };

        private string? Mask(string? encrypted)
        {
            if (string.IsNullOrEmpty(encrypted)) return null;
            var value = _protector.Decrypt(encrypted);
            var visible = Math.Min(4, value.Length / 2);
            return new string('X', value.Length - visible) + value[^visible..];
        }

        private static ApiResponse<object> Ok(object data, string message, int code = 200) =>
            new() { Success = true, StatusCode = code, Message = message, Data = data };

        private static ApiResponse<object> Fail(int code, string message) =>
            new() { Success = false, StatusCode = code, Message = message };
    }
}
