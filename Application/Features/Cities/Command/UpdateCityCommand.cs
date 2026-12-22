using Application.Common.Exceptions;
using Application.Interface;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Cities
{
    public record UpdateCityCommand(int Id, CityRequest Data) : IRequest;

    public class UpdateCityHandler : IRequestHandler<UpdateCityCommand>
    {
        private readonly IApplicationDbContext _db;
        private readonly IValidator<CityRequest> _validator;

        public UpdateCityHandler(IApplicationDbContext db, IValidator<CityRequest> validator)
        {
            _db = db;
            _validator = validator;
        }

        public async Task Handle(UpdateCityCommand request, CancellationToken ct)
        {
            await _validator.ValidateAndThrowAsync(request.Data, ct);

            var city = await _db.Cities
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive, ct)
                ?? throw new NotFoundException("City not found.");

            var stateExists = await _db.States
                .AnyAsync(x => x.Id == request.Data.StateId && x.IsActive, ct);
            if (!stateExists)
                throw new NotFoundException("Selected state does not exist or is inactive.");

            var code = string.IsNullOrWhiteSpace(request.Data.CityCode)
                ? null : request.Data.CityCode.Trim().ToUpperInvariant();

            if (code != null)
            {
                var duplicate = await _db.Cities.AnyAsync(x =>
                    x.IsActive && x.Id != request.Id &&
                    x.StateId == request.Data.StateId && x.CityCode == code, ct);
                if (duplicate)
                    throw new ConflictException($"City code '{code}' already exists in this state.");
            }

            city.CityCode = code;
            city.CityName = request.Data.CityName.Trim();
            city.Pincode = string.IsNullOrWhiteSpace(request.Data.Pincode) ? null : request.Data.Pincode.Trim();
            city.Description = string.IsNullOrWhiteSpace(request.Data.Description) ? null : request.Data.Description.Trim();
            city.StateId = request.Data.StateId;
            city.Latitude = request.Data.Latitude;
            city.Longitude = request.Data.Longitude;

            await _db.SaveChangesAsync(ct);
        }
    }
}
