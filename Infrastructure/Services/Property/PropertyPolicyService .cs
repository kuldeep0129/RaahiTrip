using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Property;
using Application.Interface.Repository.Common;
using Application.Interface.Repository.Property;
using Application.Interface.Services.Property;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Property;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastructure.Services.Property
{
    public class PropertyPolicyService : IPropertyPolicyService
    {
        private const int MaxTypeLength = 50;
        private const int MaxTitleLength = 150;
        private const int MaxDescriptionLength = 4000;

        private readonly IPropertyPolicyRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public PropertyPolicyService(IPropertyPolicyRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        #region Vendor
        public async Task<ApiResponse<object>> CreatePropertyPolicyAsync(CreatePropertyPolicyDto dto, string userId, CancellationToken ct = default)
        {
            if (dto == null) return Fail(AppMessages.RequestBodyNull);
            if (dto.PropertyId <= 0) return Fail(AppMessages.InvalidId);

            var type = Clean(dto.PolicyType);
            var title = Clean(dto.PolicyTitle);
            var description = Clean(dto.PolicyDescription);
            if (!IsValid(type, title, description)) return Fail(AppMessages.InvalidPropertyPolicy);

            var property = await _repository.GetPropertyAsync(dto.PropertyId, ct);
            if (property == null || !property.IsActive || property.userId != userId)
                return NotFound(AppMessages.PropertyNotFound);

            if (await _repository.DuplicateAsync(dto.PropertyId, type!, title!, 0, ct))
                return Fail(AppMessages.PropertyPolicyAlreadyExists);

            var policy = new PropertyPolicies
            {
                PropertyId = dto.PropertyId,
                PolicyType = type,
                PolicyTitle = title,
                PolicyDescription = description,
                IsActive = true,
                CreateAt = DateTime.UtcNow,
                CreateBy = userId
            };

            await _repository.CreateAsync(policy, ct);
            if (!await TrySaveAsync(ct)) return Fail(AppMessages.PropertyPolicyAlreadyExists);

            return Success(AppMessages.RecordCreated, new { policy.Id }, ApiStausCode.Created);
        }

        public async Task<ApiResponse<object>> UpdatePropertyPolicyAsync(UpdatePropertyPolicyDto dto, string userId, CancellationToken ct = default)
        {
            if (dto == null) return Fail(AppMessages.RequestBodyNull);
            if (dto.Id <= 0) return Fail(AppMessages.InvalidId);

            var type = Clean(dto.PolicyType);
            var title = Clean(dto.PolicyTitle);
            var description = Clean(dto.PolicyDescription);
            if (!IsValid(type, title, description)) return Fail(AppMessages.InvalidPropertyPolicy);

            var policy = await _repository.GetByIdAsync(dto.Id, ct);
            if (!IsOwner(policy, userId)) return NotFound(AppMessages.RecordNotFound);

            if (await _repository.DuplicateAsync(policy!.PropertyId!.Value, type!, title!, policy.Id, ct))
                return Fail(AppMessages.PropertyPolicyAlreadyExists);

            policy.PolicyType = type;
            policy.PolicyTitle = title;
            policy.PolicyDescription = description;
            policy.UpdateAt = DateTime.UtcNow;
            policy.UpdateBy = userId;

            if (!await TrySaveAsync(ct)) return Fail(AppMessages.PropertyPolicyAlreadyExists);

            return Success(AppMessages.RecordUpdated, new { policy.Id });
        }

        public async Task<ApiResponse<object>> UpdateStatusPropertyPolicyAsync(int id, string userId, CancellationToken ct = default)
        {
            if (id <= 0) return Fail(AppMessages.InvalidId);

            var policy = await _repository.GetByIdAsync(id, ct);
            if (!IsOwner(policy, userId)) return NotFound(AppMessages.RecordNotFound);

            policy!.IsActive = !policy.IsActive;
            policy.UpdateAt = DateTime.UtcNow;
            policy.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            return Success(AppMessages.RecordUpdated, new { policy.Id, policy.IsActive });
        }

        public async Task<ApiResponse<object>> GetByIdPropertyPolicyAsync(int id, string userId, CancellationToken ct = default)
        {
            if (id <= 0) return Fail(AppMessages.InvalidId);

            var policy = await _repository.GetByIdAsync(id, ct);
            if (!IsOwner(policy, userId)) return NotFound(AppMessages.RecordNotFound);

            return Success(AppMessages.RecordFetchSuccess, ToDto(policy!));
        }

        public async Task<ApiResponse<object>> GetListPropertyPolicyAsync(PaginationRequestDto request, int? propertyId, string? policyType, string? search, string userId, CancellationToken ct = default)
        {
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
                return Fail(AppMessages.InvalidPaginationParemeters);
            if (propertyId <= 0) return Fail(AppMessages.InvalidId);

            var result = await _repository.GetListAsync(request, userId, propertyId, policyType, search, ct);

            var response = Success(AppMessages.RecordFetchSuccess, result.Items.Select(ToDto).ToList());
            response.Pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);
            return response;
        }
        #endregion

        #region Customer
        public async Task<ApiResponse<object>> GetPublicPropertyPoliciesAsync(int propertyId, CancellationToken ct = default)
        {
            if (propertyId <= 0) return Fail(AppMessages.InvalidId);

            if (!await _repository.IsPublicPropertyAsync(propertyId, ct))
                return NotFound(AppMessages.PropertyNotAvailableForCustomer);

            var policies = await _repository.GetActiveByPropertyIdAsync(propertyId, ct);
            var data = policies.Select(x => new CustomerPropertyPolicyDto
            {
                Id = x.Id,
                PolicyType = x.PolicyType,
                PolicyTitle = x.PolicyTitle,
                PolicyDescription = x.PolicyDescription
            }).ToList();

            return Success(AppMessages.RecordFetchSuccess, data);
        }
        #endregion

        #region Property Contact
        public async Task<ApiResponse<object>> CreatePropertyContactAsync(CreatePropertyContactDto dto, string userId, CancellationToken ct = default)
        {
            if (dto == null) return Fail(AppMessages.RequestBodyNull);
            if (dto.PropertyId <= 0) return Fail(AppMessages.InvalidId);

            var name = Clean(dto.ContactName);
            var phone = Clean(dto.Phone);
            var email = Clean(dto.Email)?.ToLowerInvariant();
            var type = ParseContactType(dto.ContactType.ToString());
            if (!IsValidContact(name, phone, email, type)) return Fail(AppMessages.InvalidPropertyContact);

            var property = await _repository.GetPropertyAsync(dto.PropertyId, ct);
            if (property == null || !property.IsActive || property.userId != userId)
                return NotFound(AppMessages.PropertyNotFound);

            if (await _repository.DuplicateContactAsync(dto.PropertyId, type!, phone!, 0, ct))
                return Fail(AppMessages.PropertyContactAlreadyExists);

            var existing = await _repository.GetActiveContactsForUpdateAsync(dto.PropertyId, ct);
            var makePrimary = dto.IsPrimary || !existing.Any(x => x.IsPrimary);
            if (makePrimary) existing.ForEach(x => x.IsPrimary = false);

            var contact = new PropertyContacts
            {
                PropertyId = dto.PropertyId,
                ContactName = name,
                Phone = phone,
                Email = email,
                ContactType = type,
                IsPrimary = makePrimary,
                IsActive = true,
                CreateAt = DateTime.UtcNow,
                CreateBy = userId
            };

            if (!await SaveInStepsAsync(() => _repository.CreateContactAsync(contact, ct), ct))
                return Fail(AppMessages.PropertyContactConflict);

            return Success(AppMessages.RecordCreated, new { contact.Id }, ApiStausCode.Created);
        }

        public async Task<ApiResponse<object>> UpdatePropertyContactAsync(UpdatePropertyContactDto dto, string userId, CancellationToken ct = default)
        {
            if (dto == null) return Fail(AppMessages.RequestBodyNull);
            if (dto.Id <= 0) return Fail(AppMessages.InvalidId);

            var name = Clean(dto.ContactName);
            var phone = Clean(dto.Phone);
            var email = Clean(dto.Email)?.ToLowerInvariant();
            var type = ParseContactType(dto.ContactType.ToString());
            if (!IsValidContact(name, phone, email, type)) return Fail(AppMessages.InvalidPropertyContact);

            var contact = await _repository.GetByIdContactAsync(dto.Id, ct);
            if (!IsContactOwner(contact, userId)) return NotFound(AppMessages.RecordNotFound);

            var propertyId = contact!.PropertyId!.Value;
            if (await _repository.DuplicateContactAsync(propertyId, type!, phone!, contact.Id, ct))
                return Fail(AppMessages.PropertyContactAlreadyExists);

            contact.ContactName = name;
            contact.Phone = phone;
            contact.Email = email;
            contact.ContactType = type;
            contact.UpdateAt = DateTime.UtcNow;
            contact.UpdateBy = userId;

            var makePrimary = dto.IsPrimary == true && !contact.IsPrimary;
            if (makePrimary)
            {
                var others = await _repository.GetActiveContactsForUpdateAsync(propertyId, ct);
                others.ForEach(x => x.IsPrimary = false);
            }

            var saved = await SaveInStepsAsync(() =>
            {
                if (makePrimary) contact.IsPrimary = true;
                return Task.CompletedTask;
            }, ct);
            if (!saved) return Fail(AppMessages.PropertyContactConflict);

            return Success(AppMessages.RecordUpdated, new { contact.Id });
        }

        public async Task<ApiResponse<object>> DeletePropertyContactAsync(int id, string userId, CancellationToken ct = default)
        {
            if (id <= 0) return Fail(AppMessages.InvalidId);

            var contact = await _repository.GetByIdContactAsync(id, ct);
            if (!IsContactOwner(contact, userId)) return NotFound(AppMessages.RecordNotFound);

            var next = contact!.IsPrimary
                ? (await _repository.GetActiveContactsForUpdateAsync(contact.PropertyId!.Value, ct)).FirstOrDefault(x => x.Id != id)
                : null;

            contact.IsActive = false; // soft delete
            contact.IsPrimary = false;
            contact.UpdateAt = DateTime.UtcNow;
            contact.UpdateBy = userId;

            var saved = await SaveInStepsAsync(() =>
            {
                if (next != null)
                {
                    next.IsPrimary = true;
                    next.UpdateAt = DateTime.UtcNow;
                    next.UpdateBy = userId;
                }
                return Task.CompletedTask;
            }, ct);
            if (!saved) return Fail(AppMessages.PropertyContactConflict);

            return Success(AppMessages.RecordDeleted);
        }

        public async Task<ApiResponse<object>> GetListPropertyContactAsync(PaginationRequestDto request, int? propertyId, string? contactType, string? search, string userId, CancellationToken ct = default)
        {
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
                return Fail(AppMessages.InvalidPaginationParemeters);
            if (propertyId <= 0) return Fail(AppMessages.InvalidId);

            var result = await _repository.GetListContactAsync(request, userId, propertyId, contactType, search, ct);

            var response = Success(AppMessages.RecordFetchSuccess, result.Items.Select(ToContactDto).ToList());
            response.Pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);
            return response;
        }

        public async Task<ApiResponse<object>> GetPublicPropertyContactsAsync(int propertyId, CancellationToken ct = default)
        {
            if (propertyId <= 0) return Fail(AppMessages.InvalidId);

            if (!await _repository.IsPublicPropertyAsync(propertyId, ct))
                return NotFound(AppMessages.PropertyNotAvailableForCustomer);

            var contacts = await _repository.GetPublicContactsAsync(propertyId, ct);
            return Success(AppMessages.RecordFetchSuccess, contacts.Select(ToCustomerContactDto).ToList());
        }

        public async Task<ApiResponse<object>> GetPrimaryPropertyContactAsync(int propertyId, CancellationToken ct = default)
        {
            if (propertyId <= 0) return Fail(AppMessages.InvalidId);

            if (!await _repository.IsPublicPropertyAsync(propertyId, ct))
                return NotFound(AppMessages.PropertyNotAvailableForCustomer);

            var contact = await _repository.GetPrimaryContactAsync(propertyId, ct);
            if (contact == null) return NotFound(AppMessages.PrimaryContactNotFound);

            return Success(AppMessages.RecordFetchSuccess, ToCustomerContactDto(contact));
        }

        // Pehle purana primary release hota hai, phir naya set; dono ek transaction me
        private async Task<bool> SaveInStepsAsync(Func<Task> secondStep, CancellationToken ct)
        {
            await _unitOfWork.BeginTransactionAsync(ct);
            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
                await secondStep();
                await _unitOfWork.SaveChangesAsync(ct);
                await _unitOfWork.CommitTransactionAsync(ct);
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                await _unitOfWork.RollbackTransactionAsync(ct);
                return false;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(CancellationToken.None);
                throw;
            }
        }

        private static string? ParseContactType(string? value) =>
            Enum.GetNames<PropertyContactType>()
                .FirstOrDefault(x => x.Equals(value?.Trim(), StringComparison.OrdinalIgnoreCase));

        private static bool IsValidContact(string? name, string? phone, string? email, string? type) =>
            name != null && name.Length <= 100
            && phone != null && Regex.IsMatch(phone, @"^\+[1-9]\d{7,14}\z")
            && (email == null || (email.Length <= 256 && MailAddress.TryCreate(email, out var parsed) && parsed.Address == email))
            && type != null;

        private static bool IsContactOwner(PropertyContacts? contact, string userId) =>
            contact != null && contact.IsActive && contact.Properties != null && contact.Properties.userId == userId;

        private static PropertyContactDto ToContactDto(PropertyContacts x) => new()
        {
            Id = x.Id,
            PropertyId = x.PropertyId,
            PropertyName = x.Properties?.PropertyName,
            ContactName = x.ContactName,
            Phone = x.Phone,
            Email = x.Email,
            ContactType = x.ContactType,
            IsPrimary = x.IsPrimary,
            IsActive = x.IsActive,
            CreateAt = x.CreateAt,
            UpdateAt = x.UpdateAt
        };

        private static CustomerPropertyContactDto ToCustomerContactDto(PropertyContacts x) => new()
        {
            Id = x.Id,
            ContactName = x.ContactName,
            Phone = x.Phone,
            Email = x.Email,
            ContactType = x.ContactType,
            IsPrimary = x.IsPrimary
        };
        #endregion

        #region Common

        private async Task<bool> TrySaveAsync(CancellationToken ct)
        {
            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                return false;
            }
        }

        private static bool IsOwner(PropertyPolicies? policy, string userId) =>
            policy?.Properties != null && policy.Properties.userId == userId;

        private static bool IsValid(string? type, string? title, string? description) =>
            type != null && type.Length <= MaxTypeLength
            && title != null && title.Length <= MaxTitleLength
            && description != null && description.Length <= MaxDescriptionLength;

        private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static PropertyPolicyDto ToDto(PropertyPolicies x) => new()
        {
            Id = x.Id,
            PropertyId = x.PropertyId,
            PropertyName = x.Properties?.PropertyName,
            PolicyType = x.PolicyType,
            PolicyTitle = x.PolicyTitle,
            PolicyDescription = x.PolicyDescription,
            IsActive = x.IsActive,
            CreateAt = x.CreateAt,
            UpdateAt = x.UpdateAt
        };

        private static ApiResponse<object> Success(string message, object? data = null, ApiStausCode code = ApiStausCode.Ok) =>
            new() { Success = true, Message = message, StatusCode = (int)code, Data = data };

        private static ApiResponse<object> Fail(string message) =>
            new() { Success = false, Message = message, StatusCode = (int)ApiStausCode.BadRequest };

        private static ApiResponse<object> NotFound(string message) =>
            new() { Success = false, Message = message, StatusCode = (int)ApiStausCode.NotFound };
        #endregion
    }
}
