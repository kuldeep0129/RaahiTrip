using Application.Common.Exceptions;
using Application.Interface;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.DestinationMedia
{
    public record UpdateDestinationMediaCommand(int Id, DestinationMediaRequest Data) : IRequest;

    public class UpdateDestinationMediaHandler : IRequestHandler<UpdateDestinationMediaCommand>
    {
        private readonly IApplicationDbContext _db;
        private readonly IValidator<DestinationMediaRequest> _validator;

        public UpdateDestinationMediaHandler(IApplicationDbContext db, IValidator<DestinationMediaRequest> validator)
        {
            _db = db;
            _validator = validator;
        }

        public async Task Handle(UpdateDestinationMediaCommand request, CancellationToken ct)
        {
            await _validator.ValidateAndThrowAsync(request.Data, ct);
            var data = request.Data;

            var media = await _db.DestinationMedia
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive, ct)
                ?? throw new NotFoundException("Destination media not found.");

            var destinationExists = await _db.Destinations
                .AnyAsync(x => x.Id == data.DestinationId && x.IsActive, ct);
            if (!destinationExists)
                throw new NotFoundException("Selected destination does not exist or is inactive.");

            media.DestinationId = data.DestinationId;
            media.MediaType = data.MediaType.Trim();
            media.DestinationName = string.IsNullOrWhiteSpace(data.DestinationName) ? null : data.DestinationName.Trim();
            media.FilePath = data.FilePath.Trim();
            media.DisplayOrder = data.DisplayOrder ?? 0;

            await _db.SaveChangesAsync(ct);
        }
    }
}
