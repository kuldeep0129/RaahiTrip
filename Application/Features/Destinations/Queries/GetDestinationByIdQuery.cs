using Application.Common.Exceptions;
using Application.Dtos.Geography;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Destinations
{
    public record GetDestinationByIdQuery(int Id) : IRequest<DestinationDto>;

    public class GetDestinationByIdHandler : IRequestHandler<GetDestinationByIdQuery, DestinationDto>
    {
        private readonly IApplicationDbContext _db;

        public GetDestinationByIdHandler(IApplicationDbContext db) => _db = db;

        public async Task<DestinationDto> Handle(GetDestinationByIdQuery request, CancellationToken ct)
        {
            var dto = await _db.Destinations
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.IsActive)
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
                .FirstOrDefaultAsync(ct);

            return dto ?? throw new NotFoundException("Destination not found.");
        }
    }
}
