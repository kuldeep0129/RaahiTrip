using Application.Dtos.Common;
using Application.Interface.Repository.Property;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Master.Geography;
using Domain.Entity.Model.Property;
using Domain.Entity.Model.Vendor;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Property
{
    public class PropertiesRepository : IPropertiesRepository
    {
        private readonly ApplicationDbContext _context;
        public PropertiesRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        #region PropertyType
        public async Task CreatePropertiesAsync(PropertyType dto, CancellationToken ct = default) =>
            await _context.PropertyTypes.AddAsync(dto, ct);

        public async Task<PropertyType?> GetByIdPropertiesAsync(int Id, CancellationToken ct = default)
        {
            return await _context.PropertyTypes.FirstOrDefaultAsync(x => x.Id == Id, ct);
        }


        public async Task<PagedResult<PropertyType>> GetListPropertiesAsync(PaginationRequestDto dto, CancellationToken ct = default)
        {
            IQueryable<PropertyType> query = _context.PropertyTypes.AsNoTracking().OrderBy(x => x.Id);

            query = dto.Type switch
            {
                Domain.Common.ConstrantEnums.EntityStatusType.Active => query.Where(x => x.IsActive),
                Domain.Common.ConstrantEnums.EntityStatusType.InActive => query.Where(x => x.IsActive == false),
                Domain.Common.ConstrantEnums.EntityStatusType.All => query,
                _ => throw new ArgumentOutOfRangeException(nameof(dto.Type), "Invalid  status type.")
            };
            // Step 2: Get total records
            var totalRecords = await query.LongCountAsync(ct);

            // Step 3: Calculate skip
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);

            // Step 4: Get paginated records
            var countries = await query.Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            // Step 5: Return result
            return new PagedResult<PropertyType>
            {
                Items = countries,
                TotalRecords = totalRecords
            };
        }

        public Task<bool> PropertiesDuplicateAsync(string code, string name, int excludeId, CancellationToken ct = default) =>
               _context.PropertyTypes.AnyAsync(x => x.Id != excludeId && (x.Code == code || x.Name == name), ct);

        #endregion


        #region Properties

        public Task<Properties?> GetByIdAsync(int id, CancellationToken ct = default) =>
         _context.Properties.FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<Vendors?> GetVendorByUserIdAsync(string userId, CancellationToken ct = default) =>
            _context.Vendors.AsNoTracking().FirstOrDefaultAsync(x => x.userId == userId, ct);

        public Task<bool> PropertyTypeExistsAsync(int id, CancellationToken ct = default) =>
            _context.PropertyTypes.AnyAsync(x => x.Id == id && x.IsActive, ct);

        public Task<bool> DestinationExistsAsync(int id, CancellationToken ct = default) =>
            _context.Destinations.AnyAsync(x => x.Id == id && x.IsActive, ct);

        public Task<bool> NameExistsAsync(string userId, string name, int destinationId, int excludeId, CancellationToken ct = default) =>
            _context.Properties.AnyAsync(x => x.userId == userId && x.PropertyName == name && x.DestinationId == destinationId && x.Id != excludeId, ct);

        public async Task CreateAsync(Properties property, CancellationToken ct = default) =>
            await _context.Properties.AddAsync(property, ct);


        public async Task<PagedResult<Properties>> GetListAsync(PaginationRequestDto dto, string? userId, string? approvalStatus, string? search, CancellationToken ct = default)
        {
            var query = Filter(dto, approvalStatus);

            if (!string.IsNullOrWhiteSpace(userId))
                query = query.Where(x => x.userId == userId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.PropertyName.Contains(term) ||
                    (x.PropertyCode != null && x.PropertyCode.Contains(term)));
            }

            var total = await query.LongCountAsync(ct);
            var items = await query.OrderByDescending(x => x.Id).Skip(Skip(dto)).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<Properties> { Items = items, TotalRecords = total };
        }

        public async Task<PagedResult<Vendors>> GetVendorsHavingPropertiesAsync(PaginationRequestDto dto, string? approvalStatus, string? search, CancellationToken ct = default)
        {
            var properties = Filter(dto, approvalStatus);

            IQueryable<Vendors> query = _context.Vendors.AsNoTracking().Include(x => x.user).Where(v => properties.Any(p => p.userId == v.userId));

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => (x.VendorName != null && x.VendorName.Contains(term)) || (x.VendorCode != null && x.VendorCode.Contains(term)) || (x.MobileNo != null && x.MobileNo.Contains(term)));
            }

            var total = await query.LongCountAsync(ct);
            var items = await query.OrderByDescending(x => x.Id).Skip(Skip(dto)).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<Vendors> { Items = items, TotalRecords = total };
        }

        public Task<List<Properties>> GetByUserIdsAsync(List<string> userIds, PaginationRequestDto dto, string? approvalStatus, CancellationToken ct = default) =>
            Filter(dto, approvalStatus).Where(x => x.userId != null && userIds.Contains(x.userId)).OrderByDescending(x => x.Id).ToListAsync(ct);

        private IQueryable<Properties> Filter(PaginationRequestDto dto, string? approvalStatus)
        {
            IQueryable<Properties> query = _context.Set<Properties>().AsNoTracking();

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            if (!string.IsNullOrWhiteSpace(approvalStatus))
            {
                var status = approvalStatus.Trim();
                query = query.Where(x => x.ApprovalStatus == status);
            }

            return query;
        }


        private static int Skip(PaginationRequestDto dto) => (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
        #endregion


        #region Properties Media
        public Task<Properties?> GetPropertyMediaAsync(int propertyId, CancellationToken ct = default)
        {
            return _context.Properties.FirstOrDefaultAsync(x => x.Id == propertyId, ct);
        }

        public Task<PropertyMedia?> GetByIdPropertyMediaAsync(int id, CancellationToken ct = default)
        {
            return _context.PropertyMedias.Include(x => x.Property).FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public Task<List<PropertyMedia>> GetByPropertyMediaIdAsync(int propertyId, CancellationToken ct = default)
        {
            return _context.PropertyMedias.Where(x => x.PropertyId == propertyId && x.IsActive).OrderByDescending(x => x.IsPrimary).ThenBy(x => x.DisplayOrder).ToListAsync(ct);
        }

        public Task<PropertyMedia?> GetPrimaryPropertyMediaAsync(int propertyId, CancellationToken ct = default)
        {
            return _context.PropertyMedias.FirstOrDefaultAsync(x => x.PropertyId == propertyId && x.IsPrimary && x.IsActive, ct);
        }

        public Task<List<PropertyMedia>> GetAllPropertyMediaAsync(CancellationToken ct = default)
        {
            return _context.PropertyMedias.Include(x => x.Property).Where(x => x.IsActive).OrderBy(x => x.PropertyId).ThenBy(x => x.DisplayOrder).ToListAsync(ct);
        }

        public async Task CreatePropertyMediaAsync(PropertyMedia media,CancellationToken ct = default)
        {
            await _context.PropertyMedias.AddAsync(media, ct);
        }

        public Task<bool> PropertyMediaExistsAsync(int propertyId, int mediaId, CancellationToken ct = default)
        {
            return _context.PropertyMedias.AnyAsync(x => x.Id == mediaId && x.PropertyId == propertyId && x.IsActive, ct);
        }

        #endregion

    }
}
