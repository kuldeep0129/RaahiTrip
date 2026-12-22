using Application.Common.Exceptions;
using Application.Interface;
using Domain.Entity.Model.Master.Geography;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Countries
{
    public record CreateCountryCommand(CountryRequest Data) : IRequest<int>;

    public class CreateCountryHandler : IRequestHandler<CreateCountryCommand, int>
    {
        private readonly IApplicationDbContext _db;
        private readonly IValidator<CountryRequest> _validator;

        public CreateCountryHandler(IApplicationDbContext db, IValidator<CountryRequest> validator)
        {
            _db = db;
            _validator = validator;
        }

        public async Task<int> Handle(CreateCountryCommand request, CancellationToken ct)
        {
            await _validator.ValidateAndThrowAsync(request.Data, ct);

            var code = request.Data.CountryCode.Trim().ToUpperInvariant();

            var exists = await _db.Countries
                .AnyAsync(x => x.IsActive && x.CountryCode == code, ct);
            if (exists)
                throw new ConflictException($"Country code '{code}' already exists.");

            var country = new Country
            {
                CountryCode = code,
                CountryName = request.Data.CountryName.Trim(),
                CurrencyCode = string.IsNullOrWhiteSpace(request.Data.CurrencyCode)
                    ? null : request.Data.CurrencyCode.Trim().ToUpperInvariant(),
                Description = string.IsNullOrWhiteSpace(request.Data.Description)
                    ? null : request.Data.Description.Trim(),
                IsActive = true
            };

            _db.Countries.Add(country);
            await _db.SaveChangesAsync(ct);
            return country.Id;
        }
    }
}
