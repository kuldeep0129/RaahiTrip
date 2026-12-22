using Application.Common.Exceptions;
using Application.Dtos.Geography;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Cities
{
    public record GetCityByIdQuery(int Id) : IRequest<CityDto>;

    public class GetCityByIdHandler : IRequestHandler<GetCityByIdQuery, CityDto>
    {
        private readonly IApplicationDbContext _db;

        public GetCityByIdHandler(IApplicationDbContext db) => _db = db;

        public async Task<CityDto> Handle(GetCityByIdQuery request, CancellationToken ct)
        {
            var dto = await _db.Cities
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.IsActive)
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
                .FirstOrDefaultAsync(ct);

            return dto ?? throw new NotFoundException("City not found.");
        }
    }
}
