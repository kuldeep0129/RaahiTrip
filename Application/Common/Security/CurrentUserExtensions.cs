using Application.Common.Exceptions;
using Application.Common.SystemMessage;
using Application.Interface;

namespace Application.Common.Security
{
    public static class CurrentUserExtensions
    {
        // Dusre user ka record "not found" dikhta hai, taaki IDs guess karke kuch pata na chale.
        public static void EnsureOwnerOrAdmin(this ICurrentUser currentUser, string? ownerUserId)
        {
            if (!currentUser.IsAdmin && ownerUserId != currentUser.UserId)
                throw new NotFoundException(AppMessages.RecordNotFound);
        }
    }
}
