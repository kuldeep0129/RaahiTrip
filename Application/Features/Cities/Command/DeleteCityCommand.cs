using Application.Common.Exceptions;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Cities
{
    public record DeleteCityCommand(int Id) : IRequest;

    public class DeleteCityHandler : IRequestHandler<DeleteCityCommand>
    {
        private readonly IApplicationDbContext _db;

        public DeleteCityHandler(IApplicationDbContext db) => _db = db;

        public async Task Handle(DeleteCityCommand request, CancellationToken ct)
        {
            var city = await _db.Cities
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive, ct)
                ?? throw new NotFoundException("City not found.");

            var hasDestinations = await _db.Destinations
                .AnyAsync(x => x.CityId == request.Id && x.IsActive, ct);
            if (hasDestinations)
                throw new ConflictException("City has active destinations. Delete them first.");

            city.IsActive = false; // soft delete
            await _db.SaveChangesAsync(ct);
        }
    }
}
