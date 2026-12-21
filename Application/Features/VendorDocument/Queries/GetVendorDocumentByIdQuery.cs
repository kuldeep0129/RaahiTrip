using Application.Common.Exceptions;
using Application.Common.Security;
using Application.Common.SystemMessage;
using Application.Dtos.Vendor;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorDocument.Queries
{
    public record GetVendorDocumentByIdQuery(int Id) : IRequest<VendorDocumentDto>;

    public class GetVendorDocumentByIdHandler
        : IRequestHandler<GetVendorDocumentByIdQuery, VendorDocumentDto>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public GetVendorDocumentByIdHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<VendorDocumentDto> Handle(
            GetVendorDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            var document = await _db.VendorDocuments
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.IsActive)
                .Select(x => new VendorDocumentDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    DocumentType = x.DocumentType,
                    FilePath = x.FilePath,
                    VerificationStatus = x.VerificationStatus,
                    VerifiedBy = x.VerifiedBy,
                    VerifiedAt = x.VerifiedAt,
                    IsActive = x.IsActive
                })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            _currentUser.EnsureOwnerOrAdmin(document.UserId);
            return document;
        }
    }
}
