using Application.Common.Model;
using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Profile;
using Application.Interface.Repository.Common;
using Application.Interface.Repository.Profile;
using Application.Interface.Services;
using Application.Interface.Services.Common;
using Application.Interface.Services.Porfile;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Vendor;
using Infrastructure.Security;
using Microsoft.Identity.Client.Extensions.Msal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastructure.Services.Profile
{
    public class ProfileVendorServices : IProfileVendorService
    {

        private const string BusinessNamePattern = @"^[\p{L}\p{M}\p{N}][\p{L}\p{M}\p{N}' .,&()\-]*\z";
        private const int MaxActiveBankAccounts = 3;
        private const string DocumentFolder = "vendor-documents";

        private readonly IProfileVendorRepository _repository;
        private readonly IProfileUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokens;
        private readonly IFileStorage _storage;
        private readonly AccountNumberProtector _protector;


        public ProfileVendorServices(IProfileVendorRepository repository, IFileStorage storage, AccountNumberProtector protector, IProfileUserRepository userRepository, IUnitOfWork unitOfWork, ITokenService tokens)
        {
            {
                _repository = repository;
                _userRepository = userRepository;
                _unitOfWork = unitOfWork;
                _tokens = tokens;
                _storage = storage;
                _protector = protector;
            }
        }


        #region Vendor
        public async Task<ApiResponse<object>> UpdateVendorAsync(UpdateVendorDto dto, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (dto == null)
            {
                response.Message = AppMessages.RequestBodyNull;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }
            if (dto.Id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var vendorName = dto.VendorName?.Trim();
            var mobileNo = Clean(dto.MobileNo);
            var language = Clean(dto.PreferredLanguage) ?? "en";
            var countryCode = Clean(dto.CountryCode)?.ToUpperInvariant() ?? "IN";
            var gstNumber = Clean(dto.GSTNumber)?.ToUpperInvariant();
            var businessAddress = Clean(dto.BusinessAddress);
            if (string.IsNullOrEmpty(vendorName) || vendorName.Length > 100 || !Regex.IsMatch(vendorName, BusinessNamePattern)
                || (mobileNo != null && !Regex.IsMatch(mobileNo, @"^\+[1-9]\d{7,14}\z"))
                || !dto.BusinessType.HasValue || !Enum.IsDefined(dto.BusinessType.Value)
                || !Regex.IsMatch(language, @"^[a-z]{2}(-[A-Za-z]{2})?\z")
                || !Regex.IsMatch(countryCode, @"^[A-Z]{2}\z")
                || (gstNumber != null && !Regex.IsMatch(gstNumber, @"^\d{2}[A-Z]{5}\d{4}[A-Z][1-9A-Z]Z[0-9A-Z]\z"))
                || businessAddress?.Length > 500
                || (dto.Gender.HasValue && !Enum.IsDefined(dto.Gender.Value)))
            {
                response.Message = AppMessages.InvalidVendorData;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (dto.DateOfBirth > today || dto.DateOfBirth < today.AddYears(-120))
            {
                response.Message = AppMessages.InvalidDateOfBirth;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var vendor = dto.Id.HasValue
                ? await _repository.GetByIdVendorAsync(dto.Id.Value, ct)
                : await _repository.GetByUserIdVendorAsync(userId, ct);

            if (vendor == null || !await CanManageAsync(vendor.userId, userId, isAdmin, isSuperAdmin, ct))
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            vendor.VendorName = vendorName;
            vendor.MobileNo = mobileNo ?? vendor.MobileNo;
            vendor.BusinessType = dto.BusinessType.Value.ToString();
            vendor.DateOfBirth = dto.DateOfBirth?.ToDateTime(TimeOnly.MinValue);
            vendor.Gender = dto.Gender ?? Gender.NotSpecified;
            vendor.CountryCode = countryCode;
            vendor.PreferredLanguage = language;
            vendor.GSTNumber = gstNumber;
            vendor.BusinessAddress = businessAddress;
            vendor.UpdateAt = DateTime.UtcNow;
            vendor.UpdateBy = userId;

            if (mobileNo != null && vendor.user != null && vendor.user.PhoneNumber != mobileNo)
            {
                vendor.user.PhoneNumber = mobileNo;
                vendor.user.PhoneNumberConfirmed = false;
            }

            await _unitOfWork.SaveChangesAsync(ct);

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateStatusVendorAsync(int id, string userId, bool isSuperAdmin, ClientInfo client, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var vendor = await _repository.GetByIdVendorAsync(id, ct);
            if (vendor?.userId == null || vendor.user == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            if (vendor.userId == userId)
            {
                response.Message = AppMessages.CannotChangeOwnStatus;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (!await CanManageAsync(vendor.userId, userId, true, isSuperAdmin, ct))
            {
                response.Message = AppMessages.Unauthorized;
                response.StatusCode = (int)ApiStausCode.Forbidden;
                response.Success = false;
                return response;
            }

            vendor.user.IsActive = !vendor.user.IsActive;
            vendor.IsActive = vendor.user.IsActive;
            vendor.UpdateAt = DateTime.UtcNow;
            vendor.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            if (!vendor.user.IsActive)
                await _tokens.RevokeAllForUserAsync(vendor.userId, RevokeReasons.UserDisabled, client, ct);

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> GetByIdVendorAsync(int id, string userId, bool isAdmin, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var res = await _repository.GetByIdVendorAsync(id, ct);
            if (res == null || (res.userId != userId && !isAdmin))
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = ToDto(res);
            return response;
        }

        public async Task<ApiResponse<object>> GetMyVendorAsync(string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            var res = await _repository.GetByUserIdVendorAsync(userId, ct);
            if (res == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = ToDto(res);
            return response;
        }

        public async Task<ApiResponse<object>> GetListVendorAsync(PaginationRequestDto request, string? search, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
            {
                response.Message = AppMessages.InvalidPaginationParemeters;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var result = await _repository.GetListVendorAsync(request, search, ct);

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = result.Items.Select(ToDto).ToList();
            response.Pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);
            return response;
        }

        #endregion


        #region VendorDocument
        public async Task<ApiResponse<object>> UpdateVendorDocumentAsync(UpdateVendorDocumentDto dto, Stream? file, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default)
        {
            if (dto == null) return Fail(AppMessages.RequestBodyNull);
            if (dto.Id <= 0) return Fail(AppMessages.InvalidId);
            if (!dto.DocumentType.HasValue || !Enum.IsDefined(dto.DocumentType.Value)
                || (dto.VerificationStatus.HasValue && !Enum.IsDefined(dto.VerificationStatus.Value)))
                return Fail(AppMessages.InvalidVendorDocument);

            var documentType = dto.DocumentType.Value.ToString();
            VendorDocuments? document;

            if (dto.Id.HasValue)
            {
                document = await _repository.GetByIdVendorDocumentAsync(dto.Id.Value, ct);
                if (document == null || !await CanManageAsync(document.UserId, userId, isAdmin, isSuperAdmin, ct))
                    return NotFound();
            }
            else
            {
                if (await _repository.GetByUserIdVendorAsync(userId, ct) == null) return NotFound();
                document = await _repository.GetReusableVendorDocumentAsync(userId, documentType, ct);
            }

            var isNew = document == null;
            document ??= new VendorDocuments { UserId = userId, IsActive = true, CreateAt = DateTime.UtcNow, CreateBy = userId };

            if (file == null && document.FilePath == null) return Fail(AppMessages.DocumentFileRequired);

            if (file != null)
            {
                var kind = await _storage.DetectAsync(file, ct);
                if (kind is not (FileKind.Image or FileKind.Pdf)) return Fail(AppMessages.InvalidDocumentFile);
            }

            // File ya type badla to dobara verification hoga
            if (file != null || document.DocumentType != documentType)
                SetVerification(document, ApprovalStatusType.Pending, userId);

            if (isAdmin && dto.VerificationStatus.HasValue)
                SetVerification(document, dto.VerificationStatus.Value, userId);

            document.DocumentType = documentType;
            if (!isNew)
            {
                document.UpdateAt = DateTime.UtcNow;
                document.UpdateBy = userId;
            }

            async Task SaveAsync()
            {
                if (isNew) await _repository.CreateVendorDocumentAsync(document, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }

            if (file == null)
            {
                await SaveAsync();
            }
            else
            {
                var oldKind = Enum.TryParse<FileKind>(document.FileType, out var k) ? k : FileKind.Image;
                await _storage.ReplaceAsync(file, DocumentFolder, document.PublicId, oldKind, async stored =>
                {
                    document.FilePath = stored.Url;
                    document.PublicId = stored.PublicId;
                    document.FileType = stored.Kind.ToString();
                    await SaveAsync();
                }, ct);
            }

            return Ok(AppMessages.RecordUpdated, new { document.Id });
        }

        public async Task<ApiResponse<object>> UpdateStatusVendorDocumentAsync(int id, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default)
        {
            if (id <= 0) return Fail(AppMessages.InvalidId);

            var document = await _repository.GetByIdVendorDocumentAsync(id, ct);
            if (document == null || !await CanManageAsync(document.UserId, userId, isAdmin, isSuperAdmin, ct))
                return NotFound();

            document.IsActive = !document.IsActive;
            document.UpdateAt = DateTime.UtcNow;
            document.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            return Ok(AppMessages.RecordUpdated);
        }

        public async Task<ApiResponse<object>> GetByIdVendorDocumentAsync(int id, string userId, bool isAdmin, CancellationToken ct = default)
        {
            if (id <= 0) return Fail(AppMessages.InvalidId);

            var res = await _repository.GetByIdVendorDocumentAsync(id, ct);
            if (res == null || (res.UserId != userId && !isAdmin)) return NotFound();

            return Ok(AppMessages.RecordFetchSuccess, ToDto(res));
        }

        public async Task<ApiResponse<object>> GetListVendorDocumentAsync(PaginationRequestDto request, string? ownerId, string? verificationStatus, string userId, bool isAdmin, CancellationToken ct = default)
        {
            if (!IsValidPage(request)) return Fail(AppMessages.InvalidPaginationParemeters);

            var owner = isAdmin ? ownerId : userId;
            var result = await _repository.GetListVendorDocumentAsync(request, owner, verificationStatus, ct);

            return Paged(result.Items.Select(ToDto).ToList(), request, result.TotalRecords);
        }

        #region VendorDocumentApproval

        public async Task<ApiResponse<object>> GetPendingVendorDocumentsAsync(PaginationRequestDto request, CancellationToken ct = default)
        {
            if (!IsValidPage(request))
                return Fail(AppMessages.InvalidPaginationParemeters);

            var result = await _repository.GetPendingVendorDocumentsAsync(request, ct);

            return Paged(result.Items, request, result.TotalRecords);
        }


        public async Task<ApiResponse<object>> UpdateVendorDocumentApprovalAsync(VendorDocumentApprovalDto dto,string userId,CancellationToken ct = default)
        {
            if (dto == null)
                return Fail(AppMessages.RequestBodyNull);

            if (dto.Id <= 0)
                return Fail(AppMessages.InvalidId);

            if (!Enum.IsDefined(dto.Status)|| dto.Status == ApprovalStatusType.Pending)
                return Fail(AppMessages.InvalidDocumentApproval);

            var document = await _repository.GetPendingVendorDocumentByIdAsync(dto.Id, ct);

            if (document == null)
                return NotFound();

            SetVerification(document, dto.Status, userId);

            document.UpdateAt = DateTime.UtcNow;
            document.UpdateBy = userId;

            await _unitOfWork.SaveChangesAsync(ct);

            return Ok(AppMessages.DocumentApprovalUpdated);
        }

        #endregion


        #endregion

        #region VendorBankAccount
        public async Task<ApiResponse<object>> UpdateVendorBankAccountAsync(UpdateVendorBankAccountDto dto, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default)
        {
            if (dto == null) return Fail(AppMessages.RequestBodyNull);
            if (dto.Id <= 0) return Fail(AppMessages.InvalidId);

            var holder = Clean(dto.AccountHolderName);
            var number = Clean(dto.AccountNumber);
            var ifsc = Clean(dto.IFSCCode)?.ToUpperInvariant();
            var bankName = Clean(dto.BankName);
            if (holder == null || holder.Length > 150 || bankName == null || bankName.Length > 150
                || ifsc == null || !Regex.IsMatch(ifsc, @"^[A-Z]{4}0[A-Z0-9]{6}\z")
                || (number != null && !Regex.IsMatch(number, @"^[0-9]{9,18}\z")))
                return Fail(AppMessages.InvalidBankData);

            VendorBankAccounts? account = null;
            if (dto.Id.HasValue)
            {
                account = await _repository.GetByIdVendorBankAccountAsync(dto.Id.Value, ct);
                if (account == null || !await CanManageAsync(account.UserId, userId, isAdmin, isSuperAdmin, ct))
                    return NotFound();
            }
            else if (await _repository.GetByUserIdVendorAsync(userId, ct) == null)
            {
                return NotFound();
            }

            var ownerId = account?.UserId ?? userId;
            var all = await _repository.GetByUserIdVendorBankAccountAsync(ownerId, ct);
            account ??= all.FirstOrDefault(x => x.AccountNumberEncrypted == null);

            var isNew = account == null;
            account ??= new VendorBankAccounts { UserId = ownerId, IsActive = true, CreateAt = DateTime.UtcNow, CreateBy = userId };

            if (number == null && account.AccountNumberEncrypted == null) return Fail(AppMessages.InvalidBankData);

            // Naya account add karte waqt hi limit lagegi
            if (account.AccountNumberEncrypted == null && ActiveAccounts(all) >= MaxActiveBankAccounts)
                return Fail(AppMessages.BankAccountLimitReached);

            var changed = account.AccountHolderName != holder || account.IFSCCode != ifsc || account.BankName != bankName
                || (number != null && (account.AccountNumberEncrypted == null || _protector.Decrypt(account.AccountNumberEncrypted) != number));

            account.AccountHolderName = holder;
            account.IFSCCode = ifsc;
            account.BankName = bankName;
            if (number != null && changed) account.AccountNumberEncrypted = _protector.Encrypt(number);

            if (changed) account.IsVerified = false;
            if (isAdmin && dto.IsVerified.HasValue) account.IsVerified = dto.IsVerified.Value;

            // Ek vendor ka ek hi primary account
            var others = all.Where(x => x != account).ToList();
            if (account.IsActive && (dto.IsPrimary == true || !others.Any(x => x.IsActive && x.IsPrimaryBankName == true)))
            {
                others.ForEach(x => x.IsPrimaryBankName = false);
                account.IsPrimaryBankName = true;
            }

            if (isNew)
            {
                await _repository.CreateVendorBankAccountAsync(account, ct);
            }
            else
            {
                account.UpdateAt = DateTime.UtcNow;
                account.UpdateBy = userId;
            }

            await _unitOfWork.SaveChangesAsync(ct);
            return Ok(AppMessages.RecordUpdated, new { account.Id });
        }

        public async Task<ApiResponse<object>> UpdateStatusVendorBankAccountAsync(int id, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default)
        {
            if (id <= 0) return Fail(AppMessages.InvalidId);

            var account = await _repository.GetByIdVendorBankAccountAsync(id, ct);
            if (account?.UserId == null || !await CanManageAsync(account.UserId, userId, isAdmin, isSuperAdmin, ct))
                return NotFound();

            if (!account.IsActive && ActiveAccounts(await _repository.GetByUserIdVendorBankAccountAsync(account.UserId, ct)) >= MaxActiveBankAccounts)
                return Fail(AppMessages.BankAccountLimitReached);

            account.IsActive = !account.IsActive;
            if (!account.IsActive) account.IsPrimaryBankName = false;
            account.UpdateAt = DateTime.UtcNow;
            account.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            return Ok(AppMessages.RecordUpdated);
        }

        public async Task<ApiResponse<object>> GetByIdVendorBankAccountAsync(int id, string userId, bool isAdmin, CancellationToken ct = default)
        {
            if (id <= 0) return Fail(AppMessages.InvalidId);

            var res = await _repository.GetByIdVendorBankAccountAsync(id, ct);
            if (res == null || (res.UserId != userId && !isAdmin)) return NotFound();

            return Ok(AppMessages.RecordFetchSuccess, ToDto(res));
        }

        public async Task<ApiResponse<object>> GetListVendorBankAccountAsync(PaginationRequestDto request, string? ownerId, string userId, bool isAdmin, CancellationToken ct = default)
        {
            if (!IsValidPage(request)) return Fail(AppMessages.InvalidPaginationParemeters);

            var owner = isAdmin ? ownerId : userId;
            var result = await _repository.GetListVendorBankAccountAsync(request, owner, ct);

            return Paged(result.Items.Select(ToDto).ToList(), request, result.TotalRecords);
        }

        #region VendorBankDetailsApproval

        public async Task<ApiResponse<object>> GetPendingVendorBankDetailsAsync(PaginationRequestDto request, CancellationToken ct = default)
        {
            if (!IsValidPage(request))
                return Fail(AppMessages.InvalidPaginationParemeters);

            var result = await _repository.GetPendingVendorBankDetailsAsync(request, ct);

            return Paged(result.Items,request,result.TotalRecords);
        }

        public async Task<ApiResponse<object>> UpdateVendorBankDetailsApprovalAsync(VendorBankDetailsApprovalDto dto,string userId,CancellationToken ct = default)
        {
            if (dto == null)
                return Fail(AppMessages.RequestBodyNull);

            if (dto.Id <= 0)
                return Fail(AppMessages.InvalidId);

            var bank = await _repository.GetPendingVendorBankDetailsByIdAsync(dto.Id, ct);

            if (bank == null)
                return NotFound();
           
           bank.IsVerified = !bank.IsVerified;

            bank.UpdateAt = DateTime.UtcNow;
            bank.UpdateBy = userId;

            await _unitOfWork.SaveChangesAsync(ct);

            return Ok(AppMessages.DocumentApprovalUpdated);
        }

        #endregion
        #endregion

        #region VendorCommission
        // Create/Update/Status sirf Admin (controller me role check)
        public async Task<ApiResponse<object>> UpdateVendorCommissionAsync(UpdateVendorCommissionDto dto, string userId, CancellationToken ct = default)
        {
            if (dto == null) return Fail(AppMessages.RequestBodyNull);
            if (dto.Id <= 0) return Fail(AppMessages.InvalidId);

            var from = dto.EffectiveFrom?.Date;
            var to = dto.EffectiveTo?.Date;
            if (!dto.CommissionType.HasValue || !Enum.IsDefined(dto.CommissionType.Value)
                || dto.CommissionValue is not > 0 || dto.CommissionValue > 1_000_000
                || (dto.CommissionType == CommissionKind.Percentage && dto.CommissionValue > 100)
                || from == null || to < from)
                return Fail(AppMessages.InvalidCommissionData);

            VendorCommissionSettings? commission;
            if (dto.Id.HasValue)
            {
                commission = await _repository.GetByIdVendorCommissionAsync(dto.Id.Value, ct);
                if (commission == null) return NotFound();
            }
            else
            {
                if (string.IsNullOrWhiteSpace(dto.UserId) || await _repository.GetByUserIdVendorAsync(dto.UserId, ct) == null)
                    return NotFound();
                commission = await _repository.GetBlankVendorCommissionAsync(dto.UserId, ct);
            }

            var isNew = commission == null;
            commission ??= new VendorCommissionSettings { UserId = dto.UserId, IsActive = true, CreateAt = DateTime.UtcNow, CreateBy = userId };

            if (commission.IsActive && await _repository.HasOverlapVendorCommissionAsync(commission.UserId!, commission.Id, from.Value, to, ct))
                return Fail(AppMessages.CommissionOverlap);

            commission.CommissionType = dto.CommissionType.Value.ToString();
            commission.CommissionValue = dto.CommissionValue;
            commission.EffectiveFrom = from;
            commission.EffectiveTo = to;

            if (isNew)
            {
                await _repository.CreateVendorCommissionAsync(commission, ct);
            }
            else
            {
                commission.UpdateAt = DateTime.UtcNow;
                commission.UpdateBy = userId;
            }

            await _unitOfWork.SaveChangesAsync(ct);
            return Ok(AppMessages.RecordUpdated, new { commission.Id });
        }

        public async Task<ApiResponse<object>> UpdateStatusVendorCommissionAsync(int id, string userId, CancellationToken ct = default)
        {
            if (id <= 0) return Fail(AppMessages.InvalidId);

            var commission = await _repository.GetByIdVendorCommissionAsync(id, ct);
            if (commission?.UserId == null) return NotFound();

            if (!commission.IsActive && commission.EffectiveFrom.HasValue
                && await _repository.HasOverlapVendorCommissionAsync(commission.UserId, commission.Id, commission.EffectiveFrom.Value, commission.EffectiveTo, ct))
                return Fail(AppMessages.CommissionOverlap);

            commission.IsActive = !commission.IsActive;
            commission.UpdateAt = DateTime.UtcNow;
            commission.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            return Ok(AppMessages.RecordUpdated);
        }

        public async Task<ApiResponse<object>> GetByIdVendorCommissionAsync(int id, string userId, bool isAdmin, CancellationToken ct = default)
        {
            if (id <= 0) return Fail(AppMessages.InvalidId);

            var res = await _repository.GetByIdVendorCommissionAsync(id, ct);
            if (res == null || (res.UserId != userId && !isAdmin)) return NotFound();

            return Ok(AppMessages.RecordFetchSuccess, ToDto(res));
        }

        public async Task<ApiResponse<object>> GetListVendorCommissionAsync(PaginationRequestDto request, string? ownerId, string userId, bool isAdmin, CancellationToken ct = default)
        {
            if (!IsValidPage(request)) return Fail(AppMessages.InvalidPaginationParemeters);

            var owner = isAdmin ? ownerId : userId;
            var result = await _repository.GetListVendorCommissionAsync(request, owner, ct);

            return Paged(result.Items.Select(ToDto).ToList(), request, result.TotalRecords);
        }
        #endregion

        #region Common
        private async Task<bool> CanManageAsync(string? ownerId, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct)
        {
            if (ownerId == null) return false;
            if (ownerId == userId || isSuperAdmin) return true;
            return isAdmin && !await _userRepository.IsAdminAccountAsync(ownerId, ct);
        }

        private static void SetVerification(VendorDocuments document, ApprovalStatusType status, string userId)
        {
            var verified = status == ApprovalStatusType.Accept;
            document.VerificationStatus = status.ToString();
            document.VerifiedBy = verified ? userId : null;
            document.VerifiedAt = verified ? DateTime.UtcNow : null;
        }

        private static int ActiveAccounts(IEnumerable<VendorBankAccounts> accounts) =>
            accounts.Count(x => x.IsActive && x.AccountNumberEncrypted != null);

        private static bool IsValidPage(PaginationRequestDto r) => r.Page >= 1 && r.PageSize >= 1 && r.PageSize <= 100;

        private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static ApiResponse<object> Ok(string message, object? data = null) =>
            new() { Success = true, Message = message, StatusCode = (int)ApiStausCode.Ok, Data = data };

        private static ApiResponse<object> Fail(string message) =>
            new() { Success = false, Message = message, StatusCode = (int)ApiStausCode.BadRequest };

        private static ApiResponse<object> NotFound() =>
            new() { Success = false, Message = AppMessages.RecordNotFound, StatusCode = (int)ApiStausCode.NotFound };

        private static ApiResponse<object> Paged(object data, PaginationRequestDto request, long total)
        {
            var response = Ok(AppMessages.RecordFetchSuccess, data);
            response.Pagination = new PaginationDto(request.Page, request.PageSize, total);
            return response;
        }

        private static VendorDocumentDto ToDto(VendorDocuments x) => new()
        {
            Id = x.Id,
            UserId = x.UserId,
            DocumentType = x.DocumentType,
            FilePath = x.FilePath,
            VerificationStatus = x.VerificationStatus,
            VerifiedBy = x.VerifiedBy,
            VerifiedAt = x.VerifiedAt,
            IsActive = x.IsActive
        };

        // Account number hamesha masked jata hai
        private VendorBankAccountDto ToDto(VendorBankAccounts x)
        {
            string? masked = null;
            if (x.AccountNumberEncrypted != null)
            {
                var number = _protector.Decrypt(x.AccountNumberEncrypted);
                masked = "XXXXXX" + number[^4..];
            }

            return new()
            {
                Id = x.Id,
                UserId = x.UserId,
                AccountHolderName = x.AccountHolderName,
                AccountNumber = masked,
                IFSCCode = x.IFSCCode,
                BankName = x.BankName,
                IsPrimary = x.IsPrimaryBankName,
                IsVerified = x.IsVerified,
                IsActive = x.IsActive
            };
        }

        private static VendorCommissionDto ToDto(VendorCommissionSettings x) => new()
        {
            Id = x.Id,
            UserId = x.UserId,
            CommissionType = x.CommissionType,
            CommissionValue = x.CommissionValue,
            EffectiveFrom = x.EffectiveFrom,
            EffectiveTo = x.EffectiveTo,
            IsActive = x.IsActive
        };   
        private static VendorDto ToDto(Vendors x) => new()
        {
            Id = x.Id,
            UserId = x.userId,
            Email = x.user?.Email,
            VendorCode = x.VendorCode,
            VendorName = x.VendorName,
            MobileNo = x.MobileNo,
            BusinessType = x.BusinessType,
            DateOfBirth = x.DateOfBirth.HasValue ? DateOnly.FromDateTime(x.DateOfBirth.Value) : null,
            Gender = x.Gender,
            CountryCode = x.CountryCode,
            PreferredLanguage = x.PreferredLanguage,
            GSTNumber = x.GSTNumber,
            BusinessAddress = x.BusinessAddress,
            ApprovalStatus = x.ApprovalStatus,
            IsActive = x.IsActive
        };

      
        #endregion
    }
}
