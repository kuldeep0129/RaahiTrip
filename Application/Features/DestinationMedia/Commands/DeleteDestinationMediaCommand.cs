using Application.Common.Exceptions;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.DestinationMedia
{
    public record DeleteDestinationMediaCommand(int Id) : IRequest;

    public class DeleteDestinationMediaHandler : IRequestHandler<DeleteDestinationMediaCommand>
    {
        private readonly IApplicationDbContext _db;

        public DeleteDestinationMediaHandler(IApplicationDbContext db) => _db = db;

        public async Task Handle(DeleteDestinationMediaCommand request, CancellationToken ct)
        {
            var media = await _db.DestinationMedia
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive, ct)
                ?? throw new NotFoundException("Destination media not found.");

            media.IsActive = false; // soft delete
            await _db.SaveChangesAsync(ct);
        }
    }
}
