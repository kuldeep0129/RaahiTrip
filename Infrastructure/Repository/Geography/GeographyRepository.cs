using Application.Dtos.Common;
using Application.Dtos.Geography;
using Application.Interface.Repository.GeoGraphy;
using Domain.Common.ConstrantEnums;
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

        public Task<bool> CountryExistsAsync(int countryId, CancellationToken ct = default) =>
             _context.Countries.AnyAsync(x => x.Id == countryId && x.IsActive, ct);

        public async Task CreateCountryAsync(Country dto, CancellationToken ct = default)
        {
            await _context.Countries.AddAsync(dto, ct);
        }

        public async Task CreateStateAsync(State dto, CancellationToken ct = default) =>
               await _context.States.AddAsync(dto, ct);

        public async Task<Country?> GetByIdCountryAsync(int Id, CancellationToken ct = default)
        {
            return await _context.Countries.FirstOrDefaultAsync(x => x.Id == Id, ct);
        }

        public Task<State?> GetByIdStateAsync(int Id, CancellationToken ct = default) =>
                _context.States.Include(x => x.Country).FirstOrDefaultAsync(x => x.Id == Id, ct);

        public Task<bool> CountryDuplicateAsync(string code, string name, int excludeId, CancellationToken ct = default) =>
            _context.Countries.AnyAsync(x => x.Id != excludeId && (x.CountryCode == code || x.CountryName == name), ct);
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

        public async Task<PagedResult<State>> GetListStateAsync(PaginationRequestDto dto, int? countryId, CancellationToken ct = default)
        {
            IQueryable<State> query = _context.States.AsNoTracking().Include(x => x.Country);

            if (countryId.HasValue)
                query = query.Where(x => x.CountryId == countryId);

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
            var items = await query.OrderBy(x => x.Id).Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<State> { Items = items, TotalRecords = total };
        }

        public Task<bool> StateExistsAsync(int countryId, string code, string name, int excludeId, CancellationToken ct = default) =>
             _context.States.AnyAsync(x => x.CountryId == countryId && x.Id != excludeId && (x.StateCode == code || x.StateName == name), ct);

        public async Task CreateCityAsync(Citys city, CancellationToken ct = default) =>
            await _context.Cities.AddAsync(city, ct);


        public Task<Citys?> GetByIdCityAsync(int id, CancellationToken ct = default) =>
            _context.Cities.Include(x => x.State).FirstOrDefaultAsync(x => x.Id == id, ct);


        public async Task<PagedResult<Citys>> GetListCityAsync(PaginationRequestDto dto, int? stateId, string? search, CancellationToken ct = default)
        {

            IQueryable<Citys> query = _context.Cities.AsNoTracking().Include(x => x.State);

            if (stateId.HasValue)
                query = query.Where(x => x.StateId == stateId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = search.Trim();
                query = query.Where(x => x.CityName!.Contains(text) || x.CityCode!.Contains(text));
            }

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
            var items = await query.OrderBy(x => x.CityName).ThenBy(x => x.Id)
                .Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<Citys> { Items = items, TotalRecords = total };
        }

        public Task<bool> StateExistsAsync(int stateId, CancellationToken ct = default) =>
            _context.States.AnyAsync(x => x.Id == stateId && x.IsActive, ct);


        public Task<bool> DuplicateCityAsync(int stateId, string code, string name, int excludeId, CancellationToken ct = default) =>
            _context.Cities.AnyAsync(x => x.StateId == stateId && x.Id != excludeId && (x.CityCode == code || x.CityName == name), ct);

        public async Task CreateDestinationAsync(Destinations destination, CancellationToken ct = default) =>
              await _context.Destinations.AddAsync(destination, ct);

        public Task<Destinations?> GetByIdDestinationAsync(int id, CancellationToken ct = default) =>
              _context.Destinations.Include(x => x.City).Include(x => x.Destination).FirstOrDefaultAsync(x => x.Id == id, ct);

        public async Task<PagedResult<Destinations>> GetListDestinationAsync(PaginationRequestDto dto, int? cityId, int? parentId, string? search, CancellationToken ct = default)
        {
            IQueryable<Destinations> query = _context.Destinations.AsNoTracking()
                .Include(x => x.City).Include(x => x.Destination);

            if (cityId.HasValue) query = query.Where(x => x.CityId == cityId);
            if (parentId.HasValue) query = query.Where(x => x.ParentDestinationId == parentId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = search.Trim();
                query = query.Where(x => x.DestinationName!.Contains(text));
            }

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
            var items = await query.OrderBy(x => x.DestinationName).ThenBy(x => x.Id)
                .Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<Destinations> { Items = items, TotalRecords = total };
        }

        public Task<bool> CityExistsDestinationAsync(int cityId, CancellationToken ct = default) =>
              _context.Cities.AnyAsync(x => x.Id == cityId && x.IsActive, ct);

        public async Task<bool> ValidParentDestinationAsync(int parentId, int currentId, CancellationToken ct = default)
        {
            if (!await _context.Destinations.AnyAsync(x => x.Id == parentId && x.IsActive, ct))
                return false;

            var visited = new HashSet<int>();
            int? id = parentId;
            while (id.HasValue)
            {
                if (id == currentId || !visited.Add(id.Value)) return false;

                var value = id.Value;
                id = await _context.Destinations.Where(x => x.Id == value).Select(x => x.ParentDestinationId).FirstOrDefaultAsync(ct);
            }
            return true;
        }

        public Task<bool> DuplicateDestinationAsync(int cityId, string name, int excludeId, CancellationToken ct = default) =>
            _context.Destinations.AnyAsync(x => x.CityId == cityId && x.Id != excludeId && x.DestinationName == name, ct);

        public async Task CreateDestinationMediaAsync(DestinationMedia media, CancellationToken ct = default) =>
            await _context.DestinationMedia.AddAsync(media, ct);


        public void DestinationMediaRemove(DestinationMedia media) => _context.DestinationMedia.Remove(media);

        public Task<DestinationMedia?> GetByIdDestinationMediaAsync(int id, CancellationToken ct = default) => 
            _context.DestinationMedia.FirstOrDefaultAsync(x => x.Id == id, ct);


        public Task<Destinations?> GetDestinationAsync(int destinationId, CancellationToken ct = default) =>
            _context.Destinations.FirstOrDefaultAsync(x => x.Id == destinationId && x.IsActive, ct);


        public async Task<int> NextOrderDestinationMediaAsync(int destinationId, CancellationToken ct = default) =>   
            (await _context.DestinationMedia.Where(x => x.DestinationId == destinationId).MaxAsync(x => x.DisplayOrder, ct) ?? 0) + 1;

        public async Task<PagedResult<DestinationMedia>> GetListDestinationMediaAsync(PaginationRequestDto dto, int? destinationId, string? mediaType, CancellationToken ct = default)
        {
            IQueryable<DestinationMedia> query = _context.DestinationMedia.AsNoTracking();

            if (destinationId.HasValue) query = query.Where(x => x.DestinationId == destinationId);
            if (!string.IsNullOrWhiteSpace(mediaType)) query = query.Where(x => x.MediaType == mediaType);

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
            var items = await query.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
                .Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<DestinationMedia> { Items = items, TotalRecords = total };
        }
    }
}

