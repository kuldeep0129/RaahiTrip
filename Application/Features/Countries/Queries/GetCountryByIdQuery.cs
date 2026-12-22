using Application.Common.Exceptions;
using Application.Dtos.Geography;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Countries
{
    public record GetCountryByIdQuery(int Id) : IRequest<CountryDto>;

    public class GetCountryByIdHandler : IRequestHandler<GetCountryByIdQuery, CountryDto>
    {
        private readonly IApplicationDbContext _db;

        public GetCountryByIdHandler(IApplicationDbContext db) => _db = db;

        public async Task<CountryDto> Handle(GetCountryByIdQuery request, CancellationToken ct)
        {
            var dto = await _db.Countries
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.IsActive)
                .Select(x => new CountryDto
                {
                    Id = x.Id,
                    CountryCode = x.CountryCode,
                    CountryName = x.CountryName,
                    CurrencyCode = x.CurrencyCode,
                    Description = x.Description,
                    IsActive = x.IsActive
                })
                .FirstOrDefaultAsync(ct);

            return dto ?? throw new NotFoundException("Country not found.");
        }
    }
}
