using Application.Common.Exceptions;
using Application.Dtos.Geography;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.States
{
    public record GetStateByIdQuery(int Id) : IRequest<StateDto>;

    public class GetStateByIdHandler : IRequestHandler<GetStateByIdQuery, StateDto>
    {
        private readonly IApplicationDbContext _db;

        public GetStateByIdHandler(IApplicationDbContext db) => _db = db;

        public async Task<StateDto> Handle(GetStateByIdQuery request, CancellationToken ct)
        {
            var dto = await _db.States
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.IsActive)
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
                .FirstOrDefaultAsync(ct);

            return dto ?? throw new NotFoundException("State not found.");
        }
    }
}
