using Application.Common.Exceptions;
using Application.Interface;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.States
{
    public record UpdateStateCommand(int Id, StateRequest Data) : IRequest;

    public class UpdateStateHandler : IRequestHandler<UpdateStateCommand>
    {
        private readonly IApplicationDbContext _db;
        private readonly IValidator<StateRequest> _validator;

        public UpdateStateHandler(IApplicationDbContext db, IValidator<StateRequest> validator)
        {
            _db = db;
            _validator = validator;
        }

        public async Task Handle(UpdateStateCommand request, CancellationToken ct)
        {
            await _validator.ValidateAndThrowAsync(request.Data, ct);

            var state = await _db.States
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive, ct)
                ?? throw new NotFoundException("State not found.");

            var countryExists = await _db.Countries
                .AnyAsync(x => x.Id == request.Data.CountryId && x.IsActive, ct);
            if (!countryExists)
                throw new NotFoundException("Selected country does not exist or is inactive.");

            var code = request.Data.StateCode.Trim().ToUpperInvariant();

            var duplicate = await _db.States.AnyAsync(x =>
                x.IsActive && x.Id != request.Id &&
                x.CountryId == request.Data.CountryId && x.StateCode == code, ct);
            if (duplicate)
                throw new ConflictException($"State code '{code}' already exists in this country.");

            state.StateCode = code;
            state.StateName = request.Data.StateName.Trim();
            state.Description = string.IsNullOrWhiteSpace(request.Data.Description)
                ? null : request.Data.Description.Trim();
            state.CountryId = request.Data.CountryId;

            await _db.SaveChangesAsync(ct);
        }
    }
}
