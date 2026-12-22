using Application.Common.Exceptions;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.States
{
    public record DeleteStateCommand(int Id) : IRequest;

    public class DeleteStateHandler : IRequestHandler<DeleteStateCommand>
    {
        private readonly IApplicationDbContext _db;

        public DeleteStateHandler(IApplicationDbContext db) => _db = db;

        public async Task Handle(DeleteStateCommand request, CancellationToken ct)
        {
            var state = await _db.States
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive, ct)
                ?? throw new NotFoundException("State not found.");

            var hasCities = await _db.Cities
                .AnyAsync(x => x.StateId == request.Id && x.IsActive, ct);
            if (hasCities)
                throw new ConflictException("State has active cities. Delete them first.");

            state.IsActive = false; // soft delete
            await _db.SaveChangesAsync(ct);
        }
    }
}
