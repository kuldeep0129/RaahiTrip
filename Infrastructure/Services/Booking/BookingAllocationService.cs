using Application.Common.SystemMessage;
using Application.Dtos.Booking;
using Application.Dtos.Common;
using Application.Interface.Repository.Booking;
using Application.Interface.Services.Booking;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Booking;
using Infrastructure.Repository.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Booking
{
    public class BookingAllocationService : BaseService, IBookingAllocationService 
    {
        private readonly IBookingAllocationRepository _repo;

        public BookingAllocationService(IBookingAllocationRepository repo) => _repo = repo;

        public Task<ApiResponse<object>> AssignAsync(AssignRoomDto dto, BookingScope scope, string userId, CancellationToken ct) =>
            _repo.ExecuteSerializableAsync(async () =>
            {
                var item = await _repo.GetItemAsync(dto.BookingItemId, scope, ct);
                if (item == null) return Fail(404, AppMessages.RecordNotFound);

                if (!item.IsActive ||
                    item.Booking!.BookingStatus is not (nameof(BookingStatus.Confirmed) or nameof(BookingStatus.PartiallyConfirmed)) ||
                    item.ItemStatus is nameof(BookingItemStatus.Cancelled) or nameof(BookingItemStatus.Rejected)
                        or nameof(BookingItemStatus.CheckedOut) or nameof(BookingItemStatus.NoShow) or nameof(BookingItemStatus.Completed))
                    return Fail(409, AppMessages.AllocationNotAllowed);

                var from = (dto.AssignedFrom ?? item.CheckInDate).Date;
                var to = (dto.AssignedTo ?? item.CheckOutDate).Date;
                if (from >= to || from < item.CheckInDate || to > item.CheckOutDate)
                    return Fail(400, AppMessages.InvalidAllocationDates);

                var unit = await _repo.GetUnitAsync(dto.InventoryUnitId, ct);
                if (unit == null || !unit.IsActive || unit.RoomTypeId != item.RoomTypeId ||
                    unit.PhysicalStatus != "AVAILABLE" || await _repo.IsUnitBusyAsync(unit.Id, from, to, ct))
                    return Fail(409, AppMessages.RoomUnitNotAvailable);

                if (await _repo.CountOverlapAsync(item.Id, from, to, ct) >= item.Quantity)
                    return Fail(409, AppMessages.AllocationLimitReached);

                var allocation = new BookingItemAllocations
                {
                    BookingItemId = item.Id,
                    InventoryUnitId = unit.Id,
                    AssignedFrom = from,
                    AssignedTo = to,
                    CreateBy = userId
                };
                await _repo.AddAsync(allocation, ct);
                await _repo.SaveChangesAsync(ct);

                return Ok(new BookingAllocationResponseDto
                {
                    Id = allocation.Id,
                    BookingItemId = item.Id,
                    InventoryUnitId = unit.Id,
                    UnitCode = unit.UnitCode,
                    UnitName = unit.UnitName,
                    FloorOrZone = unit.FloorOrZone,
                    AssignedFrom = from,
                    AssignedTo = to,
                    AllocationStatus = nameof(BookingAllocationStatus.Assigned),
                    IsActive = true
                }, AppMessages.RoomAssigned, 201);
            }, ct);

        public async Task<ApiResponse<object>> GetListAsync(int bookingItemId, BookingScope scope, CancellationToken ct)
        {
            if (await _repo.GetItemAsync(bookingItemId, scope, ct) == null)
                return Fail(404, AppMessages.RecordNotFound);

            return Ok(await _repo.GetListAsync(bookingItemId, activeOnly: !scope.IsAdmin, ct));
        }

        public async Task<ApiResponse<object>> RemoveAsync(int id, BookingScope scope, string userId, CancellationToken ct)
        {
            var allocation = await _repo.GetAsync(id, scope, ct);
            if (allocation == null) return Fail(404, AppMessages.RecordNotFound);

            if (allocation.BookingItem!.ItemStatus is nameof(BookingItemStatus.CheckedOut) or nameof(BookingItemStatus.Completed))
                return Fail(409, AppMessages.AllocationCannotBeRemoved);

            allocation.IsActive = false;
            allocation.UpdateBy = userId;
            await _repo.SaveChangesAsync(ct);
            return Ok(null, AppMessages.RecordDeleted);
        }
    }
}
