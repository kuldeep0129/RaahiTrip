using Application.Common.Exceptions;
using Application.Common.Security;
using Application.Common.SystemMessage;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorDocument.Commands
{
    public record DeleteVendorDocumentCommand(int Id) : IRequest<bool>;

    public class DeleteVendorDocumentHandler : IRequestHandler<DeleteVendorDocumentCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public DeleteVendorDocumentHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(DeleteVendorDocumentCommand request, CancellationToken cancellationToken)
        {
            var document = await _db.VendorDocuments.FirstOrDefaultAsync(
                x => x.Id == request.Id && x.IsActive, cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            _currentUser.EnsureOwnerOrAdmin(document.UserId);

            document.IsActive = false;
            document.UpdateBy = _currentUser.UserId;

            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
