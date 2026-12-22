using Application.Common.Pagination;
using Application.Dtos.Geography;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Countries
{
    public record GetCountriesQuery(PagedRequest Request) : IRequest<PagedResponse<CountryDto>>;

    public class GetCountriesHandler : IRequestHandler<GetCountriesQuery, PagedResponse<CountryDto>>
    {
        private readonly IApplicationDbContext _db;

        public GetCountriesHandler(IApplicationDbContext db) => _db = db;

        public async Task<PagedResponse<CountryDto>> Handle(GetCountriesQuery request, CancellationToken ct)
        {
            var paging = request.Request;
            var query = _db.Countries.AsNoTracking().Where(x => x.IsActive);

            if (!string.IsNullOrWhiteSpace(paging.Search))
            {
                var search = paging.Search.Trim();
                query = query.Where(x =>
                    (x.CountryName != null && x.CountryName.Contains(search)) ||
                    (x.CountryCode != null && x.CountryCode.Contains(search)));
            }

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.CountryName).ThenBy(x => x.Id)
                .Skip((paging.PageNumber - 1) * paging.PageSize)
                .Take(paging.PageSize)
                .Select(x => new CountryDto
                {
                    Id = x.Id,
                    CountryCode = x.CountryCode,
                    CountryName = x.CountryName,
                    CurrencyCode = x.CurrencyCode,
                    Description = x.Description,
                    IsActive = x.IsActive
                })
                .ToListAsync(ct);

            return new PagedResponse<CountryDto>(items, total, paging.PageNumber, paging.PageSize);
        }
    }
}
