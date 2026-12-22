using Application.Common.Exceptions;
using Application.Interface;
using Domain.Entity.Model.Master.Geography;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Cities
{
    public record CreateCityCommand(CityRequest Data) : IRequest<int>;

    public class CreateCityHandler : IRequestHandler<CreateCityCommand, int>
    {
        private readonly IApplicationDbContext _db;
        private readonly IValidator<CityRequest> _validator;

        public CreateCityHandler(IApplicationDbContext db, IValidator<CityRequest> validator)
        {
            _db = db;
            _validator = validator;
        }

        public async Task<int> Handle(CreateCityCommand request, CancellationToken ct)
        {
            await _validator.ValidateAndThrowAsync(request.Data, ct);

            var stateExists = await _db.States
                .AnyAsync(x => x.Id == request.Data.StateId && x.IsActive, ct);
            if (!stateExists)
                throw new NotFoundException("Selected state does not exist or is inactive.");

            var code = string.IsNullOrWhiteSpace(request.Data.CityCode)
                ? null : request.Data.CityCode.Trim().ToUpperInvariant();

            if (code != null)
            {
                var exists = await _db.Cities.AnyAsync(x =>
                    x.IsActive && x.StateId == request.Data.StateId && x.CityCode == code, ct);
                if (exists)
                    throw new ConflictException($"City code '{code}' already exists in this state.");
            }

            var city = new Citys
            {
                CityCode = code,
                CityName = request.Data.CityName.Trim(),
                Pincode = string.IsNullOrWhiteSpace(request.Data.Pincode) ? null : request.Data.Pincode.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Data.Description) ? null : request.Data.Description.Trim(),
                StateId = request.Data.StateId,
                Latitude = request.Data.Latitude,
                Longitude = request.Data.Longitude,
                IsActive = true
            };

            _db.Cities.Add(city);
            await _db.SaveChangesAsync(ct);
            return city.Id;
        }
    }
}
