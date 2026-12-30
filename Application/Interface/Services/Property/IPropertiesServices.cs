using Application.Dtos.Common;
using Application.Dtos.Geography;
using Application.Dtos.Property;
using Domain.Entity.Model.Master.Geography;
using Domain.Entity.Model.Property;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Property
{
    public interface IPropertiesServices
    {
        #region Properties Type
        Task<ApiResponse<object>> CreatePropertiesAsync(PropertyTypeCreateDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdatePropertiesAsync(PropertyTypeUpdateDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusPropertiesAsync(int Id, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdPropertiesAsync(int Id, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListPropertiesAsync(PaginationRequestDto request, CancellationToken ct = default);
        #endregion

        #region Properties

        Task<ApiResponse<object>> CreatePropertiesAsync(CreatePropertyDto dto, string currentUserId, bool isAdmin, CancellationToken ct);
        Task<ApiResponse<object>> UpdatePropertiesAsync(UpdatePropertyDto dto, string currentUserId, bool isAdmin, CancellationToken ct);
        Task<ApiResponse<object>> UpdatePropertiesStatusAsync(int id, string currentUserId, bool isAdmin, CancellationToken ct);
        Task<ApiResponse<object>> GetByIdPropertiesAsync(int id, string currentUserId, bool isAdmin, CancellationToken ct);
        Task<ApiResponse<object>> GetListPropertiesAsync(PaginationRequestDto dto, string? userId, string? approvalStatus, string? search, string currentUserId, bool isAdmin, CancellationToken ct);
        Task<ApiResponse<object>> GetPendingPropertiesListAsync(PaginationRequestDto dto, string? userId, string? search, CancellationToken ct);
        Task<ApiResponse<object>> ApprovePropertiesAsync(ApprovePropertyDto dto, CancellationToken ct);
        Task<ApiResponse<object>> GetVendorWiseListPropertiesAsync(PaginationRequestDto dto, string? approvalStatus, string? search, CancellationToken ct);

        #endregion

        #region Properties Media

        Task<ApiResponse<object>> UploadPropertyMediaAsync(UploadPropertyMediaDto dto, string userId, bool isAdmin, CancellationToken ct = default);

        Task<ApiResponse<object>> UpdatePropertyMediaAsync(UpdatePropertyMediaDto dto, string userId, bool isAdmin, CancellationToken ct = default);

        Task<ApiResponse<object>> DeletePropertyMediaAsync(int id,string userId, bool isAdmin, CancellationToken ct = default);

        Task<ApiResponse<object>> UpdatePrimaryPropertyMediaAsync(UpdatePrimaryPropertyMediaDto dto, string userId, bool isAdmin, CancellationToken ct = default);

        Task<ApiResponse<object>> UpdatePropertyMediaOrderAsync(UpdatePropertyMediaOrderDto dto, string userId, bool isAdmin, CancellationToken ct = default);

        Task<ApiResponse<object>> GetPropertyMediaAsync(int propertyId, CancellationToken ct = default);

        Task<ApiResponse<object>> GetPrimaryPropertyMediaAsync(int propertyId, CancellationToken ct = default);

        Task<ApiResponse<object>> GetListPropertyMediaAsync(CancellationToken ct = default);

        #endregion

    }
}
