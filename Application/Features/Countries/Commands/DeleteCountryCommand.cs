using Application.Common.Exceptions;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Countries
{
    public record DeleteCountryCommand(int Id) : IRequest;

    public class DeleteCountryHandler : IRequestHandler<DeleteCountryCommand>
    {
        private readonly IApplicationDbContext _db;

        public DeleteCountryHandler(IApplicationDbContext db) => _db = db;

        public async Task Handle(DeleteCountryCommand request, CancellationToken ct)
        {
            var country = await _db.Countries
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive, ct)
                ?? throw new NotFoundException("Country not found.");

            var hasStates = await _db.States
                .AnyAsync(x => x.CountryId == request.Id && x.IsActive, ct);
            if (hasStates)
                throw new ConflictException("Country has active states. Delete them first.");

            country.IsActive = false; // soft delete
            await _db.SaveChangesAsync(ct);
        }
    }
}
