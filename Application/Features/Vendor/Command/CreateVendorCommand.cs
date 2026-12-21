using Application.Common.Exceptions;
using Application.Interface;
using Domain.Common.Constants;
using Domain.Entity.Model.Vendor;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Vendor.Commands
{
    public record CreateVendorCommand(VendorRequest Data) : IRequest<int>;

    public class CreateVendorHandler : IRequestHandler<CreateVendorCommand, int>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;
        private readonly IValidator<VendorRequest> _validator;

        public CreateVendorHandler(IApplicationDbContext db, ICurrentUser currentUser, IValidator<VendorRequest> validator)
        {
            _db = db;
            _currentUser = currentUser;
            _validator = validator;
        }

        public async Task<int> Handle(CreateVendorCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request.Data, cancellationToken);

            // UserId hamesha token se, request body se kabhi nahi
            var userId = _currentUser.UserId;

            if (await _db.Vendors.AnyAsync(x => x.userId == userId && x.IsActive, cancellationToken))
                throw new ConflictException("Vendor profile already exists for this user.");

            var gst = string.IsNullOrWhiteSpace(request.Data.GSTNumber)
                ? null
                : request.Data.GSTNumber.Trim().ToUpperInvariant();

            if (gst != null && await _db.Vendors.AnyAsync(x => x.GSTNumber == gst && x.IsActive, cancellationToken))
                throw new ConflictException("GST number is already registered.");

            var vendor = new Vendors
            {
                userId = userId,
                VendorCode = $"VND-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}",
                VendorName = request.Data.VendorName.Trim(),
                BusinessType = request.Data.BusinessType,
                GSTNumber = gst,
                BusinessAddress = request.Data.BusinessAddress.Trim(),
                ApprovalStatus = ApprovalStatuses.Pending,
                IsActive = true
            };

            await _db.Vendors.AddAsync(vendor, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            return vendor.Id;
        }
    }
}
