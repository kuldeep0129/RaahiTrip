// Path: Application/Interface/Repository/Pricing/ICancellationPolicyRepository.cs
using Application.Dtos.Common;
using Domain.Entity.Common;
using Domain.Entity.Model.Pricing;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Price
{
    public interface ICancellationPolicyRepository
    {
        Task<CancellationPolicy?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default);
        Task<PagedResult<CancellationPolicy>> GetListAsync(PaginationRequestDto dto, string? search, bool activeOnly, CancellationToken ct = default);
        Task<int?> GetPolicyIdByBookingAsync(int bookingId, string customerId, CancellationToken ct = default);
        Task CreateAsync(CancellationPolicy policy, CancellationToken ct = default);
        Task<CancellationPolicyRule?> GetRuleByIdAsync(int id, CancellationToken ct = default);
        Task CreateRuleAsync(CancellationPolicyRule rule, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
