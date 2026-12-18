using Application.Common.Pagination;
using Application.Dtos.Geography;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.DestinationMedia
{
    public record GetDestinationMediaQuery(
        PagedRequest Request,
        int? DestinationId,
        string? MediaType) : IRequest<PagedResponse<DestinationMediaDto>>;

    public class GetDestinationMediaHandler
        : IRequestHandler<GetDestinationMediaQuery, PagedResponse<DestinationMediaDto>>
    {
        private readonly IApplicationDbContext _db;

        public GetDestinationMediaHandler(IApplicationDbContext db) => _db = db;

        public async Task<PagedResponse<DestinationMediaDto>> Handle(
            GetDestinationMediaQuery request, CancellationToken ct)
        {
            var paging = request.Request;
            var query = _db.DestinationMedia.AsNoTracking().Where(x => x.IsActive);

            if (request.DestinationId.HasValue)
                query = query.Where(x => x.DestinationId == request.DestinationId.Value);

            if (!string.IsNullOrWhiteSpace(request.MediaType))
            {
                var mediaType = request.MediaType.Trim();
                query = query.Where(x => x.MediaType == mediaType);
            }

            if (!string.IsNullOrWhiteSpace(paging.Search))
            {
                var search = paging.Search.Trim();
                query = query.Where(x =>
                    (x.DestinationName != null && x.DestinationName.Contains(search)) ||
                    (x.FilePath != null && x.FilePath.Contains(search)));
            }

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id)
                .Skip((paging.PageNumber - 1) * paging.PageSize)
                .Take(paging.PageSize)
                .Select(x => new DestinationMediaDto
                {
                    Id = x.Id,
                    DestinationId = x.DestinationId,
                    DestinationName = x.Destinations != null ? x.Destinations.DestinationName : null,
                    MediaType = x.MediaType,
                    FilePath = x.FilePath,
                    DisplayOrder = x.DisplayOrder,
                    IsActive = x.IsActive
                })
                .ToListAsync(ct);

            return new PagedResponse<DestinationMediaDto>(items, total, paging.PageNumber, paging.PageSize);
        }
    }
}
