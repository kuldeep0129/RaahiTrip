using Application.Dtos.Common;
using Application.Interface.Repository.Property;
using Domain.Entity.Model.Master.Geography;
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
    public class PropertiesRepository : IPropertiesRepository
    {
        private readonly ApplicationDbContext _context;
        public PropertiesRepository(ApplicationDbContext context)
        {
            _context = context;
        }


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

    }
}
