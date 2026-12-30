using Application.Dtos.Common;
using Application.Interface.Repository.Property;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Property;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Property
{
    public class PropertyPolicyRepository : IPropertyPolicyRepository
    {
        private readonly ApplicationDbContext _context;

        public PropertyPolicyRepository(ApplicationDbContext context) => _context = context;

        public Task<Properties?> GetPropertyAsync(int propertyId, CancellationToken ct = default) =>
            _context.Properties.AsNoTracking().FirstOrDefaultAsync(x => x.Id == propertyId, ct);

        public Task<PropertyPolicies?> GetByIdAsync(int id, CancellationToken ct = default) =>
            _context.PropertyPolicies.Include(x => x.Properties).FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<bool> DuplicateAsync(int propertyId, string policyType, string policyTitle, int excludeId, CancellationToken ct = default) =>
            _context.PropertyPolicies.AnyAsync(x => x.Id != excludeId && x.PropertyId == propertyId
                && x.PolicyType == policyType && x.PolicyTitle == policyTitle, ct);

        public async Task CreateAsync(PropertyPolicies policy, CancellationToken ct = default) =>
            await _context.PropertyPolicies.AddAsync(policy, ct);

        public async Task<PagedResult<PropertyPolicies>> GetListAsync(PaginationRequestDto dto, string userId, int? propertyId, string? policyType, string? search, CancellationToken ct = default)
        {
            var query = _context.PropertyPolicies.AsNoTracking()
                .Include(x => x.Properties)
                .Where(x => x.Properties != null && x.Properties.userId == userId);

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            if (propertyId.HasValue)
                query = query.Where(x => x.PropertyId == propertyId.Value);

            if (!string.IsNullOrWhiteSpace(policyType))
            {
                var type = policyType.Trim();
                query = query.Where(x => x.PolicyType == type);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x =>
                    (x.PolicyTitle != null && x.PolicyTitle.Contains(term)) ||
                    (x.PolicyDescription != null && x.PolicyDescription.Contains(term)));
            }

            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
            var items = await query.OrderByDescending(x => x.Id).Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<PropertyPolicies> { Items = items, TotalRecords = total };
        }

        // Customer ko sirf approved + active property (aur active vendor) dikhti hai
        public Task<bool> IsPublicPropertyAsync(int propertyId, CancellationToken ct = default)
        {
            var approved = ApprovalStatusType.Accept.ToString();

            return _context.Properties.AnyAsync(p => p.Id == propertyId && p.IsActive && p.ApprovalStatus == approved
                && _context.Vendors.Any(v => v.userId == p.userId && v.IsActive), ct);
        }

        public Task<List<PropertyPolicies>> GetActiveByPropertyIdAsync(int propertyId, CancellationToken ct = default) =>
            _context.PropertyPolicies.AsNoTracking()
                .Where(x => x.PropertyId == propertyId && x.IsActive)
                .OrderBy(x => x.PolicyType).ThenBy(x => x.Id)
                .ToListAsync(ct);

        #region Property Contact
        public Task<PropertyContacts?> GetByIdContactAsync(int id, CancellationToken ct = default) =>
            _context.PropertyContacts.Include(x => x.Properties).FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<bool> DuplicateContactAsync(int propertyId, string contactType, string phone, int excludeId, CancellationToken ct = default) =>
            _context.PropertyContacts.AnyAsync(x => x.Id != excludeId && x.IsActive && x.PropertyId == propertyId
                && x.ContactType == contactType && x.Phone == phone, ct);

        public async Task CreateContactAsync(PropertyContacts contact, CancellationToken ct = default) =>
            await _context.PropertyContacts.AddAsync(contact, ct);

        public Task<List<PropertyContacts>> GetActiveContactsForUpdateAsync(int propertyId, CancellationToken ct = default) =>
            _context.PropertyContacts.Where(x => x.PropertyId == propertyId && x.IsActive)
                .OrderBy(x => x.Id).ToListAsync(ct);

        public async Task<PagedResult<PropertyContacts>> GetListContactAsync(PaginationRequestDto dto, string userId, int? propertyId, string? contactType, string? search, CancellationToken ct = default)
        {
            var query = _context.PropertyContacts.AsNoTracking()
                .Include(x => x.Properties)
                .Where(x => x.Properties != null && x.Properties.userId == userId);

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            if (propertyId.HasValue)
                query = query.Where(x => x.PropertyId == propertyId.Value);

            if (!string.IsNullOrWhiteSpace(contactType))
            {
                var type = contactType.Trim();
                query = query.Where(x => x.ContactType == type);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x =>
                    (x.ContactName != null && x.ContactName.Contains(term)) ||
                    (x.Phone != null && x.Phone.Contains(term)) ||
                    (x.Email != null && x.Email.Contains(term)));
            }

            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
            var items = await query.OrderByDescending(x => x.Id).Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<PropertyContacts> { Items = items, TotalRecords = total };
        }

        public Task<List<PropertyContacts>> GetPublicContactsAsync(int propertyId, CancellationToken ct = default) =>
            _context.PropertyContacts.AsNoTracking()
                .Where(x => x.PropertyId == propertyId && x.IsActive)
                .OrderByDescending(x => x.IsPrimary).ThenBy(x => x.Id)
                .ToListAsync(ct);

        public Task<PropertyContacts?> GetPrimaryContactAsync(int propertyId, CancellationToken ct = default) =>
            _context.PropertyContacts.AsNoTracking()
                .FirstOrDefaultAsync(x => x.PropertyId == propertyId && x.IsPrimary && x.IsActive, ct);
        #endregion   
    }
}
