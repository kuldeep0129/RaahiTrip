using Application.Common.Pagination;
using Application.Dtos.Geography;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Cities
{
    public record GetCitiesQuery(PagedRequest Request, int? StateId)
        : IRequest<PagedResponse<CityDto>>;

    public class GetCitiesHandler : IRequestHandler<GetCitiesQuery, PagedResponse<CityDto>>
    {
        private readonly IApplicationDbContext _db;

        public GetCitiesHandler(IApplicationDbContext db) => _db = db;

        public async Task<PagedResponse<CityDto>> Handle(GetCitiesQuery request, CancellationToken ct)
        {
            var paging = request.Request;
            var query = _db.Cities.AsNoTracking().Where(x => x.IsActive);

            if (request.StateId.HasValue)
                query = query.Where(x => x.StateId == request.StateId.Value);

            if (!string.IsNullOrWhiteSpace(paging.Search))
            {
                var search = paging.Search.Trim();
                query = query.Where(x =>
                    (x.CityName != null && x.CityName.Contains(search)) ||
                    (x.CityCode != null && x.CityCode.Contains(search)) ||
                    (x.Pincode != null && x.Pincode.Contains(search)));
            }

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.CityName).ThenBy(x => x.Id)
                .Skip((paging.PageNumber - 1) * paging.PageSize)
                .Take(paging.PageSize)
                .Select(x => new CityDto
                {
                    Id = x.Id,
                    CityCode = x.CityCode,
                    CityName = x.CityName,
                    Pincode = x.Pincode,
                    Description = x.Description,
                    StateId = x.StateId,
                    StateName = x.State != null ? x.State.StateName : null,
                    Latitude = x.Latitude,
                    Longitude = x.Longitude,
                    IsActive = x.IsActive
                })
                .ToListAsync(ct);

            return new PagedResponse<CityDto>(items, total, paging.PageNumber, paging.PageSize);
        }
    }
}
