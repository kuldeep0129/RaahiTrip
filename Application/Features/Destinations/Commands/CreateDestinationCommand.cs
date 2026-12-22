using Application.Common.Exceptions;
using Application.Interface;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using DestinationEntity = Domain.Entity.Model.Master.Geography.Destinations;

namespace Application.Features.Destinations
{
    public record CreateDestinationCommand(DestinationRequest Data) : IRequest<int>;

    public class CreateDestinationHandler : IRequestHandler<CreateDestinationCommand, int>
    {
        private readonly IApplicationDbContext _db;
        private readonly IValidator<DestinationRequest> _validator;

        public CreateDestinationHandler(IApplicationDbContext db, IValidator<DestinationRequest> validator)
        {
            _db = db;
            _validator = validator;
        }

        public async Task<int> Handle(CreateDestinationCommand request, CancellationToken ct)
        {
            await _validator.ValidateAndThrowAsync(request.Data, ct);
            var data = request.Data;

            var cityExists = await _db.Cities.AnyAsync(x => x.Id == data.CityId && x.IsActive, ct);
            if (!cityExists)
                throw new NotFoundException("Selected city does not exist or is inactive.");

            if (data.ParentDestinationId.HasValue)
            {
                var parentExists = await _db.Destinations.AnyAsync(x =>
                    x.Id == data.ParentDestinationId.Value && x.IsActive && x.CityId == data.CityId, ct);
                if (!parentExists)
                    throw new NotFoundException("Parent destination not found in the selected city.");
            }

            var name = data.DestinationName.Trim();

            var duplicate = await _db.Destinations.AnyAsync(x =>
                x.IsActive && x.CityId == data.CityId &&
                x.ParentDestinationId == data.ParentDestinationId &&
                x.DestinationName == name, ct);
            if (duplicate)
                throw new ConflictException("Destination with this name already exists here.");

            var destination = new DestinationEntity
            {
                CityId = data.CityId,
                ParentDestinationId = data.ParentDestinationId,
                DestinationName = name,
                IsActive = true
            };

            _db.Destinations.Add(destination);
            await _db.SaveChangesAsync(ct);
            return destination.Id;
        }
    }
}
