using Application.Common.Pagination;
using Application.Dtos.Geography;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Destinations
{
    public record GetDestinationsQuery(
        PagedRequest Request,
        int? CityId,
        int? ParentDestinationId,
        bool RootOnly) : IRequest<PagedResponse<DestinationDto>>;

    public class GetDestinationsHandler : IRequestHandler<GetDestinationsQuery, PagedResponse<DestinationDto>>
    {
        private readonly IApplicationDbContext _db;

        public GetDestinationsHandler(IApplicationDbContext db) => _db = db;

        public async Task<PagedResponse<DestinationDto>> Handle(GetDestinationsQuery request, CancellationToken ct)
        {
            var paging = request.Request;
            var query = _db.Destinations.AsNoTracking().Where(x => x.IsActive);

            if (request.CityId.HasValue)
                query = query.Where(x => x.CityId == request.CityId.Value);

            if (request.RootOnly)
                query = query.Where(x => x.ParentDestinationId == null);
            else if (request.ParentDestinationId.HasValue)
                query = query.Where(x => x.ParentDestinationId == request.ParentDestinationId.Value);

            if (!string.IsNullOrWhiteSpace(paging.Search))
            {
                var search = paging.Search.Trim();
                query = query.Where(x => x.DestinationName != null && x.DestinationName.Contains(search));
            }

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.DestinationName).ThenBy(x => x.Id)
                .Skip((paging.PageNumber - 1) * paging.PageSize)
                .Take(paging.PageSize)
                .Select(x => new DestinationDto
                {
                    Id = x.Id,
                    CityId = x.CityId,
                    CityName = x.City != null ? x.City.CityName : null,
                    ParentDestinationId = x.ParentDestinationId,
                    ParentDestinationName = x.Destination != null ? x.Destination.DestinationName : null,
                    DestinationName = x.DestinationName,
                    IsActive = x.IsActive
                })
                .ToListAsync(ct);

            return new PagedResponse<DestinationDto>(items, total, paging.PageNumber, paging.PageSize);
        }
    }
}
