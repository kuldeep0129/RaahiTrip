using Application.Common.Exceptions;
using Application.Dtos.Geography;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.DestinationMedia
{
    public record GetDestinationMediaByIdQuery(int Id) : IRequest<DestinationMediaDto>;

    public class GetDestinationMediaByIdHandler
        : IRequestHandler<GetDestinationMediaByIdQuery, DestinationMediaDto>
    {
        private readonly IApplicationDbContext _db;

        public GetDestinationMediaByIdHandler(IApplicationDbContext db) => _db = db;

        public async Task<DestinationMediaDto> Handle(GetDestinationMediaByIdQuery request, CancellationToken ct)
        {
            var dto = await _db.DestinationMedia
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.IsActive)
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
                .FirstOrDefaultAsync(ct);

            return dto ?? throw new NotFoundException("Destination media not found.");
        }
    }
}
