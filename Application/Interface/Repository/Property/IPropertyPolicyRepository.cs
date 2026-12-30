using Application.Dtos.Common;
using Domain.Entity.Model.Property;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Property
{
    public interface IPropertyPolicyRepository
    {
        Task<Properties?> GetPropertyAsync(int propertyId, CancellationToken ct = default);
        Task<PropertyPolicies?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<bool> DuplicateAsync(int propertyId, string policyType, string policyTitle, int excludeId, CancellationToken ct = default);
        Task CreateAsync(PropertyPolicies policy, CancellationToken ct = default);
        Task<PagedResult<PropertyPolicies>> GetListAsync(PaginationRequestDto dto, string userId, int? propertyId, string? policyType, string? search, CancellationToken ct = default);
        Task<bool> IsPublicPropertyAsync(int propertyId, CancellationToken ct = default);
        Task<List<PropertyPolicies>> GetActiveByPropertyIdAsync(int propertyId, CancellationToken ct = default);

        #region Property Contact
        Task<PropertyContacts?> GetByIdContactAsync(int id, CancellationToken ct = default);
        Task<bool> DuplicateContactAsync(int propertyId, string contactType, string phone, int excludeId, CancellationToken ct = default);
        Task CreateContactAsync(PropertyContacts contact, CancellationToken ct = default);
        Task<List<PropertyContacts>> GetActiveContactsForUpdateAsync(int propertyId, CancellationToken ct = default);
        Task<PagedResult<PropertyContacts>> GetListContactAsync(PaginationRequestDto dto, string userId, int? propertyId, string? contactType, string? search, CancellationToken ct = default);
        Task<List<PropertyContacts>> GetPublicContactsAsync(int propertyId, CancellationToken ct = default);
        Task<PropertyContacts?> GetPrimaryContactAsync(int propertyId, CancellationToken ct = default);
        #endregion
    }
}
