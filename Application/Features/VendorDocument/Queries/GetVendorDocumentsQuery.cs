using Application.Common.Pagination;
using Application.Dtos.Vendor;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorDocument.Queries
{
    public record GetVendorDocumentsQuery(PagedRequest Request, string? UserId, string? VerificationStatus)
        : IRequest<PagedResponse<VendorDocumentDto>>;

    public class GetVendorDocumentsHandler
        : IRequestHandler<GetVendorDocumentsQuery, PagedResponse<VendorDocumentDto>>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public GetVendorDocumentsHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<PagedResponse<VendorDocumentDto>> Handle(
            GetVendorDocumentsQuery request, CancellationToken cancellationToken)
        {
            var paging = request.Request;
            var query = _db.VendorDocuments.AsNoTracking().Where(x => x.IsActive);

            var userId = _currentUser.IsAdmin ? request.UserId : _currentUser.UserId;
            if (!string.IsNullOrWhiteSpace(userId))
                query = query.Where(x => x.UserId == userId);

            if (!string.IsNullOrWhiteSpace(request.VerificationStatus))
                query = query.Where(x => x.VerificationStatus == request.VerificationStatus);

            if (!string.IsNullOrWhiteSpace(paging.Search))
            {
                var search = paging.Search.Trim();
                query = query.Where(x => x.DocumentType != null && x.DocumentType.Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.CreateAt).ThenBy(x => x.Id)
                .Skip((paging.PageNumber - 1) * paging.PageSize)
                .Take(paging.PageSize)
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
                .ToListAsync(cancellationToken);

            return new PagedResponse<VendorDocumentDto>(items, totalCount, paging.PageNumber, paging.PageSize);
        }
    }
}
