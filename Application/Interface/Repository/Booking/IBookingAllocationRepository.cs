using Application.Dtos.Booking;
using Domain.Entity.Model.Booking;
using Domain.Entity.Model.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Booking
{
    public interface IBookingAllocationRepository : IBookingUnitOfWork
    {
        Task<BookingItem?> GetItemAsync(int bookingItemId, BookingScope scope, CancellationToken ct);
        Task<InventoryUnit?> GetUnitAsync(long unitId, CancellationToken ct);
        Task<bool> IsUnitBusyAsync(long unitId, DateTime from, DateTime to, CancellationToken ct);
        Task<int> CountOverlapAsync(int bookingItemId, DateTime from, DateTime to, CancellationToken ct);
        Task<List<BookingAllocationResponseDto>> GetListAsync(int bookingItemId, bool activeOnly, CancellationToken ct);
        Task<BookingItemAllocations?> GetAsync(int id, BookingScope scope, CancellationToken ct);
        Task AddAsync(BookingItemAllocations allocation, CancellationToken ct);
    }
}
