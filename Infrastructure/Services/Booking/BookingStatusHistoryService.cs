using Application.Common.SystemMessage;
using Application.Dtos.Booking;
using Application.Dtos.Common;
using Application.Interface.Repository.Booking;
using Application.Interface.Services.Booking;
using Domain.Common.Constants;
using Domain.Common.ConstrantEnums;
using Infrastructure.Repository.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Booking
{
    public class BookingStatusHistoryService : BaseService, IBookingStatusHistoryService
    {
        private readonly IBookingStatusHistoryRepository _repo;

        public BookingStatusHistoryService(IBookingStatusHistoryRepository repo) => _repo = repo;

        public async Task<ApiResponse<object>> GetListAsync(int bookingId, BookingScope scope, CancellationToken ct)
        {
            var customerId = await _repo.GetBookingOwnerAsync(bookingId, scope, ct);
            if (customerId == null) return Fail(404, AppMessages.RecordNotFound);

            var history = await _repo.GetListAsync(bookingId, ct);
            var roles = await _repo.GetRolesAsync(history.Select(h => h.ChangedBy).Distinct().ToList(), ct);

            var data = history.Select(h => new BookingStatusHistoryDto
            {
                Id = h.Id,
                BookingId = h.BookingId,
                OldStatus = h.OldStatus,
                NewStatus = h.NewStatus,
                ActorType = ActorOf(h.ChangedBy, customerId, roles[h.ChangedBy]).ToString(),
                ChangedAt = h.ChangedAt,
                ChangedBy = scope.IsAdmin ? h.ChangedBy : null,
                Remarks = scope.IsAdmin ? h.Remarks : null
            }).ToList();

            return Ok(data);
        }

        // Entity me actor type save nahi hota, roles se nikalte hain
        private static BookingHistoryActorType ActorOf(string userId, string customerId, IEnumerable<string> roles)
        {
            if (userId == customerId) return BookingHistoryActorType.Customer;
            if (roles.Any(r => r is AppRoles.SuperAdmin or AppRoles.Admin or AppRoles.SupportExecutive))
                return BookingHistoryActorType.Admin;
            if (roles.Contains(AppRoles.PropertyOwner)) return BookingHistoryActorType.PropertyOwner;
            if (roles.Any(r => r is AppRoles.PropertyManager or AppRoles.Receptionist or AppRoles.Housekeeping))
                return BookingHistoryActorType.PropertyStaff;
            return BookingHistoryActorType.System;
        }

       
    }
}
