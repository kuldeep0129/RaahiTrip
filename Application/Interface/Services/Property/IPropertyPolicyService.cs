using Application.Dtos.Common;
using Application.Dtos.Property;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Property
{
    public interface IPropertyPolicyService
    {
        Task<ApiResponse<object>> CreatePropertyPolicyAsync(CreatePropertyPolicyDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdatePropertyPolicyAsync(UpdatePropertyPolicyDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusPropertyPolicyAsync(int id, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdPropertyPolicyAsync(int id, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListPropertyPolicyAsync(PaginationRequestDto request, int? propertyId, string? policyType, string? search, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetPublicPropertyPoliciesAsync(int propertyId, CancellationToken ct = default);

        #region Property Contact
        Task<ApiResponse<object>> CreatePropertyContactAsync(CreatePropertyContactDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdatePropertyContactAsync(UpdatePropertyContactDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> DeletePropertyContactAsync(int id, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListPropertyContactAsync(PaginationRequestDto request, int? propertyId, string? contactType, string? search, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetPublicPropertyContactsAsync(int propertyId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetPrimaryPropertyContactAsync(int propertyId, CancellationToken ct = default);
        #endregion
    }
}
