using Application.Common.Exceptions;
using Application.Interface;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Countries
{
    public record UpdateCountryCommand(int Id, CountryRequest Data) : IRequest;

    public class UpdateCountryHandler : IRequestHandler<UpdateCountryCommand>
    {
        private readonly IApplicationDbContext _db;
        private readonly IValidator<CountryRequest> _validator;

        public UpdateCountryHandler(IApplicationDbContext db, IValidator<CountryRequest> validator)
        {
            _db = db;
            _validator = validator;
        }

        public async Task Handle(UpdateCountryCommand request, CancellationToken ct)
        {
            await _validator.ValidateAndThrowAsync(request.Data, ct);

            var country = await _db.Countries
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive, ct)
                ?? throw new NotFoundException("Country not found.");

            var code = request.Data.CountryCode.Trim().ToUpperInvariant();

            var duplicate = await _db.Countries
                .AnyAsync(x => x.IsActive && x.Id != request.Id && x.CountryCode == code, ct);
            if (duplicate)
                throw new ConflictException($"Country code '{code}' already exists.");

            country.CountryCode = code;
            country.CountryName = request.Data.CountryName.Trim();
            country.CurrencyCode = string.IsNullOrWhiteSpace(request.Data.CurrencyCode)
                ? null : request.Data.CurrencyCode.Trim().ToUpperInvariant();
            country.Description = string.IsNullOrWhiteSpace(request.Data.Description)
                ? null : request.Data.Description.Trim();

            await _db.SaveChangesAsync(ct);
        }
    }
}
