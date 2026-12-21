using Application.Common.Exceptions;
using Application.Interface;
using Domain.Common.Constants;
using Domain.Entity.Model.Vendor;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorDocument.Commands
{
    public record CreateVendorDocumentCommand(VendorDocumentRequest Data) : IRequest<int>;

    public class CreateVendorDocumentHandler : IRequestHandler<CreateVendorDocumentCommand, int>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;
        private readonly IValidator<VendorDocumentRequest> _validator;

        public CreateVendorDocumentHandler(IApplicationDbContext db, ICurrentUser currentUser,
            IValidator<VendorDocumentRequest> validator)
        {
            _db = db;
            _currentUser = currentUser;
            _validator = validator;
        }

        public async Task<int> Handle(CreateVendorDocumentCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request.Data, cancellationToken);

            var userId = _currentUser.UserId;

            if (!await _db.Vendors.AnyAsync(x => x.userId == userId && x.IsActive, cancellationToken))
                throw new AppException("Create your vendor profile first.");

            if (await _db.VendorDocuments.AnyAsync(x => x.UserId == userId && x.IsActive
                    && x.DocumentType == request.Data.DocumentType, cancellationToken))
                throw new ConflictException("This document type is already uploaded. Update it instead.");

            var document = new VendorDocuments
            {
                UserId = userId,
                DocumentType = request.Data.DocumentType,
                FilePath = request.Data.FilePath.Trim(),
                VerificationStatus = VerificationStatuses.Pending,
                IsActive = true
            };

            await _db.VendorDocuments.AddAsync(document, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            return document.Id;
        }
    }
}
