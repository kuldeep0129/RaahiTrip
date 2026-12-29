using Application.Common.Model;
using Application.Dtos.Common;
using Application.Dtos.Profile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Porfile
{
    public interface IProfileUserServices
    {
        #region UserDetails
        Task<ApiResponse<object>> UpdateUserDetailsAsync(UpdateUserDetailsDto dto, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusUserDetailsAsync(int id, string userId, bool isSuperAdmin, ClientInfo client, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdUserDetailsAsync(int id, string userId, bool isAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> GetMyUserDetailsAsync(string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListUserDetailsAsync(PaginationRequestDto request, string? search, CancellationToken ct = default);
        #endregion

        #region UserAddress
        Task<ApiResponse<object>> CreateUserAddressAsync(CreateUserAddressDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateUserAddressAsync(UpdateUserAddressDto dto, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusUserAddressAsync(int id, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdUserAddressAsync(int id, string userId, bool isAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListUserAddressAsync(PaginationRequestDto request, string? ownerId, string userId, bool isAdmin, CancellationToken ct = default);
        #endregion
    }
}
