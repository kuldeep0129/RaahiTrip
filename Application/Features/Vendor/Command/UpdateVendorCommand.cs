using Application.Common.Exceptions;
using Application.Common.Security;
using Application.Common.SystemMessage;
using Application.Interface;
using Domain.Common.Constants;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Vendor.Commands
{
    public record UpdateVendorCommand(int Id, VendorRequest Data) : IRequest<bool>;

    public class UpdateVendorHandler : IRequestHandler<UpdateVendorCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;
        private readonly IValidator<VendorRequest> _validator;

        public UpdateVendorHandler(IApplicationDbContext db, ICurrentUser currentUser, IValidator<VendorRequest> validator)
        {
            _db = db;
            _currentUser = currentUser;
            _validator = validator;
        }

        public async Task<bool> Handle(UpdateVendorCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request.Data, cancellationToken);

            var vendor = await _db.Vendors.FirstOrDefaultAsync(
                x => x.Id == request.Id && x.IsActive, cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            _currentUser.EnsureOwnerOrAdmin(vendor.userId);

            var gst = string.IsNullOrWhiteSpace(request.Data.GSTNumber)
                ? null
                : request.Data.GSTNumber.Trim().ToUpperInvariant();

            if (gst != null && await _db.Vendors.AnyAsync(
                    x => x.Id != request.Id && x.GSTNumber == gst && x.IsActive, cancellationToken))
                throw new ConflictException("GST number is already registered.");

            var name = request.Data.VendorName.Trim();

            // Legal details badle to dobara approval chahiye
            var legalDetailsChanged = vendor.GSTNumber != gst
                || vendor.VendorName != name
                || vendor.BusinessType != request.Data.BusinessType;

            if (legalDetailsChanged && !_currentUser.IsAdmin)
                vendor.ApprovalStatus = ApprovalStatuses.Pending;

            vendor.VendorName = name;
            vendor.BusinessType = request.Data.BusinessType;
            vendor.GSTNumber = gst;
            vendor.BusinessAddress = request.Data.BusinessAddress.Trim();
            vendor.UpdateBy = _currentUser.UserId;

            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
