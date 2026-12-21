using Application.Common.Exceptions;
using Application.Common.SystemMessage;
using Application.Interface;
using Domain.Common.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorDocument.Commands
{
    // Sirf Admin
    public record VerifyVendorDocumentCommand(int Id, string Status) : IRequest<bool>;

    public class VerifyVendorDocumentHandler : IRequestHandler<VerifyVendorDocumentCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public VerifyVendorDocumentHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(VerifyVendorDocumentCommand request, CancellationToken cancellationToken)
        {
            if (request.Status != VerificationStatuses.Verified && request.Status != VerificationStatuses.Rejected)
                throw new AppException("Status must be Verified or Rejected.");

            var document = await _db.VendorDocuments.FirstOrDefaultAsync(
                x => x.Id == request.Id && x.IsActive, cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            document.VerificationStatus = request.Status;
            document.VerifiedBy = _currentUser.UserId;
            document.VerifiedAt = DateTime.UtcNow;
            document.UpdateBy = _currentUser.UserId;

            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
