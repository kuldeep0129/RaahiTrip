using Application.Dtos.Common;
using Application.Interface.Repository.Profile;
using Domain.Common.Constants;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.User;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Profile
{
    public class ProfileUserRepository : IProfileUserRepository
    {
        private readonly ApplicationDbContext _context;

        public ProfileUserRepository(ApplicationDbContext context) => _context = context;

        public Task<UserDetails?> GetByIdUserDetailsAsync(int id, CancellationToken ct = default) =>
            _context.UserDetails.Include(x => x.User).FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<UserDetails?> GetByUserIdUserDetailsAsync(string userId, CancellationToken ct = default) =>
            _context.UserDetails.Include(x => x.User).FirstOrDefaultAsync(x => x.UserId == userId, ct);

        public async Task CreateUserDetailsAsync(UserDetails details, CancellationToken ct = default) =>
            await _context.UserDetails.AddAsync(details, ct);

        public async Task<PagedResult<UserDetails>> GetListUserDetailsAsync(PaginationRequestDto dto, string? search, CancellationToken ct = default)
        {
            IQueryable<UserDetails> query = _context.UserDetails.AsNoTracking().Include(x => x.User);

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x =>
                    x.FirstName.Contains(term) ||
                    (x.LastName != null && x.LastName.Contains(term)) ||
                    (x.User != null && x.User.Email != null && x.User.Email.Contains(term)));
            }

            var total = await query.LongCountAsync(ct);
            var items = await query.OrderByDescending(x => x.Id)
                .Skip(Skip(dto)).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<UserDetails> { Items = items, TotalRecords = total };
        }

        public Task<ApplicationUser?> GetUserAsync(string userId, CancellationToken ct = default) =>
            _context.Users.FirstOrDefaultAsync(x => x.Id == userId, ct);

        public Task<bool> IsAdminAccountAsync(string userId, CancellationToken ct = default) =>
            (from userRole in _context.UserRoles
             join role in _context.Roles on userRole.RoleId equals role.Id
             where userRole.UserId == userId &&
                   (role.Name == AppRoles.Admin || role.Name == AppRoles.SuperAdmin)
             select userRole).AnyAsync(ct);

        public Task<UserAddresses?> GetByIdUserAddressAsync(int id, CancellationToken ct = default) =>
            Addresses().FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<UserAddresses?> GetBlankUserAddressAsync(string userId, CancellationToken ct = default) =>
            _context.UserAddresses.FirstOrDefaultAsync(x => x.UserId == userId && x.AddressLine1 == null, ct);

        public Task<int> CountActiveUserAddressAsync(string userId, CancellationToken ct = default) =>
            _context.UserAddresses.CountAsync(x => x.UserId == userId && x.IsActive && x.AddressLine1 != null, ct);

        public async Task CreateUserAddressAsync(UserAddresses address, CancellationToken ct = default) =>
            await _context.UserAddresses.AddAsync(address, ct);

        public async Task<PagedResult<UserAddresses>> GetListUserAddressAsync(PaginationRequestDto dto, string? userId, CancellationToken ct = default)
        {
            var query = Addresses().AsNoTracking().Where(x => x.AddressLine1 != null);

            if (!string.IsNullOrWhiteSpace(userId))
                query = query.Where(x => x.UserId == userId);

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            var total = await query.LongCountAsync(ct);
            var items = await query.OrderBy(x => x.Id)
                .Skip(Skip(dto)).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<UserAddresses> { Items = items, TotalRecords = total };
        }

        public Task<bool> IsValidLocationAsync(int countryId, int stateId, int cityId, CancellationToken ct = default) =>
            _context.Cities.AnyAsync(x =>
                x.Id == cityId && x.IsActive &&
                x.StateId == stateId && x.State!.IsActive &&
                x.State.CountryId == countryId && x.State.Country!.IsActive, ct);

        private IQueryable<UserAddresses> Addresses() =>
            _context.UserAddresses
                .Include(x => x.Country)
                .Include(x => x.State)
                .Include(x => x.City);

        private static int Skip(PaginationRequestDto dto) =>
            (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
    }
}
