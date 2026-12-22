using Application.Common.Exceptions;
using Application.Interface;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using DestinationMediaEntity = Domain.Entity.Model.Master.Geography.DestinationMedia;

namespace Application.Features.DestinationMedia
{
    public record CreateDestinationMediaCommand(DestinationMediaRequest Data) : IRequest<int>;

    public class CreateDestinationMediaHandler : IRequestHandler<CreateDestinationMediaCommand, int>
    {
        private readonly IApplicationDbContext _db;
        private readonly IValidator<DestinationMediaRequest> _validator;

        public CreateDestinationMediaHandler(IApplicationDbContext db, IValidator<DestinationMediaRequest> validator)
        {
            _db = db;
            _validator = validator;
        }

        public async Task<int> Handle(CreateDestinationMediaCommand request, CancellationToken ct)
        {
            await _validator.ValidateAndThrowAsync(request.Data, ct);
            var data = request.Data;

            var destinationExists = await _db.Destinations
                .AnyAsync(x => x.Id == data.DestinationId && x.IsActive, ct);
            if (!destinationExists)
                throw new NotFoundException("Selected destination does not exist or is inactive.");

            var media = new DestinationMediaEntity
            {
                DestinationId = data.DestinationId,
                MediaType = data.MediaType.Trim(),
                DestinationName = string.IsNullOrWhiteSpace(data.DestinationName) ? null : data.DestinationName.Trim(),
                FilePath = data.FilePath.Trim(),
                DisplayOrder = data.DisplayOrder ?? 0,
                IsActive = true
            };

            _db.DestinationMedia.Add(media);
            await _db.SaveChangesAsync(ct);
            return media.Id;
        }
    }
}
