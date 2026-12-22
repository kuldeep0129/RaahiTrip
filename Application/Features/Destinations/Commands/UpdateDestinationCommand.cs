using Application.Common.Exceptions;
using Application.Interface;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Destinations
{
    public record UpdateDestinationCommand(int Id, DestinationRequest Data) : IRequest;

    public class UpdateDestinationHandler : IRequestHandler<UpdateDestinationCommand>
    {
        private readonly IApplicationDbContext _db;
        private readonly IValidator<DestinationRequest> _validator;

        public UpdateDestinationHandler(IApplicationDbContext db, IValidator<DestinationRequest> validator)
        {
            _db = db;
            _validator = validator;
        }

        public async Task Handle(UpdateDestinationCommand request, CancellationToken ct)
        {
            await _validator.ValidateAndThrowAsync(request.Data, ct);
            var data = request.Data;

            var destination = await _db.Destinations
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive, ct)
                ?? throw new NotFoundException("Destination not found.");

            var cityExists = await _db.Cities.AnyAsync(x => x.Id == data.CityId && x.IsActive, ct);
            if (!cityExists)
                throw new NotFoundException("Selected city does not exist or is inactive.");

            if (data.ParentDestinationId.HasValue)
            {
                var parentExists = await _db.Destinations.AnyAsync(x =>
                    x.Id == data.ParentDestinationId.Value && x.IsActive && x.CityId == data.CityId, ct);
                if (!parentExists)
                    throw new NotFoundException("Parent destination not found in the selected city.");

                // loop check: destination apne hi child/khud ka parent nahi ban sakta
                var currentParentId = data.ParentDestinationId;
                while (currentParentId.HasValue)
                {
                    if (currentParentId.Value == request.Id)
                        throw new ConflictException("A destination cannot be its own parent or descendant.");

                    var pid = currentParentId.Value;
                    currentParentId = await _db.Destinations
                        .Where(x => x.Id == pid)
                        .Select(x => x.ParentDestinationId)
                        .FirstOrDefaultAsync(ct);
                }
            }

            var name = data.DestinationName.Trim();

            var duplicate = await _db.Destinations.AnyAsync(x =>
                x.IsActive && x.Id != request.Id && x.CityId == data.CityId &&
                x.ParentDestinationId == data.ParentDestinationId &&
                x.DestinationName == name, ct);
            if (duplicate)
                throw new ConflictException("Destination with this name already exists here.");

            destination.CityId = data.CityId;
            destination.ParentDestinationId = data.ParentDestinationId;
            destination.DestinationName = name;

            await _db.SaveChangesAsync(ct);
        }
    }
}
