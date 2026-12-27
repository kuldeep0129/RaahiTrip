using Application.Dtos.Common;
using Application.Dtos.Geography;
using Application.Interface.Repository.GeoGraphy;
using Domain.Entity.Model.Master.Geography;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Geography
{
    public class GeographyRepository : IGeographyRepository
    {
        private readonly ApplicationDbContext _context;
        public GeographyRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task CreateCountryAsync(Country dto, CancellationToken ct = default)
        {
            await _context.Countries.AddAsync(dto, ct);
        }


        public async Task<Country?> GetByIdCountryAsync(int Id, CancellationToken ct = default)
        {
            return await _context.Countries.FirstOrDefaultAsync(x => x.Id == Id, ct);
        }

        public async Task<PagedResult<Country>> GetListCountryAsync(PaginationRequestDto dto, CancellationToken ct = default)
        {
            // Step 1: Base query
            IQueryable<Country> query = _context.Countries.AsNoTracking().OrderBy(x => x.Id);

            query = dto.Type switch
            {
                Domain.Common.ConstrantEnums.EntityStatusType.Active => query.Where(x => x.IsActive),
                Domain.Common.ConstrantEnums.EntityStatusType.InActive => query.Where(x => x.IsActive == false),
                Domain.Common.ConstrantEnums.EntityStatusType.All => query,
                _ => throw new ArgumentOutOfRangeException(nameof(dto.Type), "Invalid country status type.")
            };
            // Step 2: Get total records
            var totalRecords = await query.LongCountAsync(ct);

            // Step 3: Calculate skip
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);

            // Step 4: Get paginated records
            var countries = await query.Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            // Step 5: Return result
            return new PagedResult<Country>
            {
                Items = countries,
                TotalRecords = totalRecords
            };
        }


    }
}

