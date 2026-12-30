using Application.Dtos.Common;
using Application.Dtos.Profile;
using Domain.Entity.Model.Vendor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Profile
{
    public interface IProfileVendorRepository
    {
        #region Vendor
        Task<Vendors?> GetByIdVendorAsync(int id, CancellationToken ct = default);
        Task<Vendors?> GetByUserIdVendorAsync(string userId, CancellationToken ct = default);
        Task<PagedResult<Vendors>> GetListVendorAsync(PaginationRequestDto dto, string? search, CancellationToken ct = default);
        #endregion


        #region Vendor Document
        Task<VendorDocuments?> GetByIdVendorDocumentAsync(int id, CancellationToken ct = default);
        Task<VendorDocuments?> GetReusableVendorDocumentAsync(string userId, string documentType, CancellationToken ct = default);
        Task CreateVendorDocumentAsync(VendorDocuments document, CancellationToken ct = default);
        Task<PagedResult<VendorDocuments>> GetListVendorDocumentAsync(PaginationRequestDto dto, string? userId, string? verificationStatus, CancellationToken ct = default);
        Task<PagedResult<GetVendorApproveDocumentDto>> GetPendingVendorDocumentsAsync( PaginationRequestDto dto, CancellationToken ct = default);

        Task<VendorDocuments?> GetPendingVendorDocumentByIdAsync(int id, CancellationToken ct = default);

        #endregion

        #region Vendor BankAccount
        Task<VendorBankAccounts?> GetByIdVendorBankAccountAsync(int id, CancellationToken ct = default);
        Task<List<VendorBankAccounts>> GetByUserIdVendorBankAccountAsync(string userId, CancellationToken ct = default);
        Task CreateVendorBankAccountAsync(VendorBankAccounts account, CancellationToken ct = default);
        Task<PagedResult<VendorBankAccounts>> GetListVendorBankAccountAsync(PaginationRequestDto dto, string? userId, CancellationToken ct = default);

        Task<PagedResult<GetVendorApproveBankDetialsDto>> GetPendingVendorBankDetailsAsync(PaginationRequestDto dto, CancellationToken ct = default);

        Task<VendorBankAccounts?> GetPendingVendorBankDetailsByIdAsync(int id, CancellationToken ct = default);


        #endregion
        Task<VendorCommissionSettings?> GetByIdVendorCommissionAsync(int id, CancellationToken ct = default);
        Task<VendorCommissionSettings?> GetBlankVendorCommissionAsync(string userId, CancellationToken ct = default);
        Task<bool> HasOverlapVendorCommissionAsync(string userId, int excludeId, DateTime from, DateTime? to, CancellationToken ct = default);
        Task CreateVendorCommissionAsync(VendorCommissionSettings commission, CancellationToken ct = default);
        Task<PagedResult<VendorCommissionSettings>> GetListVendorCommissionAsync(PaginationRequestDto dto, string? userId, CancellationToken ct = default);
    }
}
