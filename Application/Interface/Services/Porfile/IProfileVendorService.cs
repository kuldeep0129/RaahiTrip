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
    public interface IProfileVendorService
    {
        Task<ApiResponse<object>> UpdateVendorAsync(UpdateVendorDto dto, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusVendorAsync(int id, string userId, bool isSuperAdmin, ClientInfo client, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdVendorAsync(int id, string userId, bool isAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> GetMyVendorAsync(string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListVendorAsync(PaginationRequestDto request, string? search, CancellationToken ct = default);


        #region VendorDocument
        Task<ApiResponse<object>> UpdateVendorDocumentAsync(UpdateVendorDocumentDto dto, Stream? file, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusVendorDocumentAsync(int id, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdVendorDocumentAsync(int id, string userId, bool isAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListVendorDocumentAsync(PaginationRequestDto request, string? ownerId, string? verificationStatus, string userId, bool isAdmin, CancellationToken ct = default);

        Task<ApiResponse<object>> GetPendingVendorDocumentsAsync(PaginationRequestDto request, CancellationToken ct = default);

        Task<ApiResponse<object>> UpdateVendorDocumentApprovalAsync( VendorDocumentApprovalDto dto, string userId, CancellationToken ct = default);
        #endregion

        #region VendorBankAccount
        Task<ApiResponse<object>> UpdateVendorBankAccountAsync(UpdateVendorBankAccountDto dto, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusVendorBankAccountAsync(int id, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdVendorBankAccountAsync(int id, string userId, bool isAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListVendorBankAccountAsync(PaginationRequestDto request, string? ownerId, string userId, bool isAdmin, CancellationToken ct = default);

        Task<ApiResponse<object>> GetPendingVendorBankDetailsAsync(PaginationRequestDto request, CancellationToken ct = default);

        Task<ApiResponse<object>> UpdateVendorBankDetailsApprovalAsync(VendorBankDetailsApprovalDto dto, string userId, CancellationToken ct = default);
        #endregion

        #region VendorCommission
        Task<ApiResponse<object>> UpdateVendorCommissionAsync(UpdateVendorCommissionDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusVendorCommissionAsync(int id, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdVendorCommissionAsync(int id, string userId, bool isAdmin, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListVendorCommissionAsync(PaginationRequestDto request, string? ownerId, string userId, bool isAdmin, CancellationToken ct = default);
        #endregion



    }
}
