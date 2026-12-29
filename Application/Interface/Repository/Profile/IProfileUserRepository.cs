using Application.Dtos.Common;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Profile
{
    public interface IProfileUserRepository
    {
        Task<UserDetails?> GetByIdUserDetailsAsync(int id, CancellationToken ct = default);
        Task<UserDetails?> GetByUserIdUserDetailsAsync(string userId, CancellationToken ct = default);
        Task CreateUserDetailsAsync(UserDetails details, CancellationToken ct = default);
        Task<PagedResult<UserDetails>> GetListUserDetailsAsync(PaginationRequestDto dto, string? search, CancellationToken ct = default);

        Task<ApplicationUser?> GetUserAsync(string userId, CancellationToken ct = default);
        Task<bool> IsAdminAccountAsync(string userId, CancellationToken ct = default);

        Task<UserAddresses?> GetByIdUserAddressAsync(int id, CancellationToken ct = default);
        Task<UserAddresses?> GetBlankUserAddressAsync(string userId, CancellationToken ct = default);
        Task<int> CountActiveUserAddressAsync(string userId, CancellationToken ct = default);
        Task CreateUserAddressAsync(UserAddresses address, CancellationToken ct = default);
        Task<PagedResult<UserAddresses>> GetListUserAddressAsync(PaginationRequestDto dto, string? userId, CancellationToken ct = default);
        Task<bool> IsValidLocationAsync(int countryId, int stateId, int cityId, CancellationToken ct = default);
    }
}
