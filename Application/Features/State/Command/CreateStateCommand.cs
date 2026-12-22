using Application.Common.Exceptions;
using Application.Interface;
using Domain.Entity.Model.Master.Geography;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.States
{
    public record CreateStateCommand(StateRequest Data) : IRequest<int>;

    public class CreateStateHandler : IRequestHandler<CreateStateCommand, int>
    {
        private readonly IApplicationDbContext _db;
        private readonly IValidator<StateRequest> _validator;

        public CreateStateHandler(IApplicationDbContext db, IValidator<StateRequest> validator)
        {
            _db = db;
            _validator = validator;
        }

        public async Task<int> Handle(CreateStateCommand request, CancellationToken ct)
        {
            await _validator.ValidateAndThrowAsync(request.Data, ct);

            var countryExists = await _db.Countries
                .AnyAsync(x => x.Id == request.Data.CountryId && x.IsActive, ct);
            if (!countryExists)
                throw new NotFoundException("Selected country does not exist or is inactive.");

            var code = request.Data.StateCode.Trim().ToUpperInvariant();

            var exists = await _db.States.AnyAsync(x =>
                x.IsActive && x.CountryId == request.Data.CountryId && x.StateCode == code, ct);
            if (exists)
                throw new ConflictException($"State code '{code}' already exists in this country.");

            var state = new State
            {
                StateCode = code,
                StateName = request.Data.StateName.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Data.Description)
                    ? null : request.Data.Description.Trim(),
                CountryId = request.Data.CountryId,
                IsActive = true
            };

            _db.States.Add(state);
            await _db.SaveChangesAsync(ct);
            return state.Id;
        }
    }
}
