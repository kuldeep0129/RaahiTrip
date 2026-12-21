using Application.Common.Exceptions;
using Application.Common.SystemMessage;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorCommissionSetting.Commands
{
    public record DeleteVendorCommissionSettingCommand(int Id) : IRequest<bool>;

    public class DeleteVendorCommissionSettingHandler
        : IRequestHandler<DeleteVendorCommissionSettingCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public DeleteVendorCommissionSettingHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(DeleteVendorCommissionSettingCommand request, CancellationToken cancellationToken)
        {
            var setting = await _db.VendorCommissionSettings.FirstOrDefaultAsync(
                x => x.Id == request.Id && x.IsActive, cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            setting.IsActive = false;
            setting.UpdateBy = _currentUser.UserId;

            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
