using Application.Common.Exceptions;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Destinations
{
    public record DeleteDestinationCommand(int Id) : IRequest;

    public class DeleteDestinationHandler : IRequestHandler<DeleteDestinationCommand>
    {
        private readonly IApplicationDbContext _db;

        public DeleteDestinationHandler(IApplicationDbContext db) => _db = db;

        public async Task Handle(DeleteDestinationCommand request, CancellationToken ct)
        {
            var destination = await _db.Destinations
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive, ct)
                ?? throw new NotFoundException("Destination not found.");

            var hasChildren = await _db.Destinations
                .AnyAsync(x => x.ParentDestinationId == request.Id && x.IsActive, ct);
            if (hasChildren)
                throw new ConflictException("Destination has active child destinations. Delete them first.");

            var hasMedia = await _db.DestinationMedia
                .AnyAsync(x => x.DestinationId == request.Id && x.IsActive, ct);
            if (hasMedia)
                throw new ConflictException("Destination has active media. Delete it first.");

            destination.IsActive = false; // soft delete
            await _db.SaveChangesAsync(ct);
        }
    }
}
