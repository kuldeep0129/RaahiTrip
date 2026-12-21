using Application.Common.Exceptions;
using Application.Common.Security;
using Application.Common.SystemMessage;
using Application.Interface;
using Domain.Common.Constants;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorDocument.Commands
{
    public record UpdateVendorDocumentCommand(int Id, VendorDocumentRequest Data) : IRequest<bool>;

    public class UpdateVendorDocumentHandler : IRequestHandler<UpdateVendorDocumentCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;
        private readonly IValidator<VendorDocumentRequest> _validator;

        public UpdateVendorDocumentHandler(IApplicationDbContext db, ICurrentUser currentUser,
            IValidator<VendorDocumentRequest> validator)
        {
            _db = db;
            _currentUser = currentUser;
            _validator = validator;
        }

        public async Task<bool> Handle(UpdateVendorDocumentCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request.Data, cancellationToken);

            var document = await _db.VendorDocuments.FirstOrDefaultAsync(
                x => x.Id == request.Id && x.IsActive, cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            _currentUser.EnsureOwnerOrAdmin(document.UserId);

            if (await _db.VendorDocuments.AnyAsync(x => x.Id != document.Id && x.UserId == document.UserId
                    && x.IsActive && x.DocumentType == request.Data.DocumentType, cancellationToken))
                throw new ConflictException("This document type is already uploaded.");

            document.DocumentType = request.Data.DocumentType;
            document.FilePath = request.Data.FilePath.Trim();
            document.UpdateBy = _currentUser.UserId;

            // Badla hua document dobara verify hoga
            document.VerificationStatus = VerificationStatuses.Pending;
            document.VerifiedBy = null;
            document.VerifiedAt = null;

            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
