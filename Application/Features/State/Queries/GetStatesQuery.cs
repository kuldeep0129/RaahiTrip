using Application.Common.Pagination;
using Application.Dtos.Geography;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.States
{
    public record GetStatesQuery(PagedRequest Request, int? CountryId)
        : IRequest<PagedResponse<StateDto>>;

    public class GetStatesHandler : IRequestHandler<GetStatesQuery, PagedResponse<StateDto>>
    {
        private readonly IApplicationDbContext _db;

        public GetStatesHandler(IApplicationDbContext db) => _db = db;

        public async Task<PagedResponse<StateDto>> Handle(GetStatesQuery request, CancellationToken ct)
        {
            var paging = request.Request;
            var query = _db.States.AsNoTracking().Where(x => x.IsActive);

            if (request.CountryId.HasValue)
                query = query.Where(x => x.CountryId == request.CountryId.Value);

            if (!string.IsNullOrWhiteSpace(paging.Search))
            {
                var search = paging.Search.Trim();
                query = query.Where(x =>
                    (x.StateName != null && x.StateName.Contains(search)) ||
                    (x.StateCode != null && x.StateCode.Contains(search)));
            }

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.StateName).ThenBy(x => x.Id)
                .Skip((paging.PageNumber - 1) * paging.PageSize)
                .Take(paging.PageSize)
                .Select(x => new StateDto
                {
                    Id = x.Id,
                    StateCode = x.StateCode,
                    StateName = x.StateName,
                    Description = x.Description,
                    CountryId = x.CountryId,
                    CountryName = x.Country != null ? x.Country.CountryName : null,
                    IsActive = x.IsActive
                })
                .ToListAsync(ct);

            return new PagedResponse<StateDto>(items, total, paging.PageNumber, paging.PageSize);
        }
    }
}
