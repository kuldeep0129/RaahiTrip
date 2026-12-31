using Application.Dtos.Common;
using Domain.Entity.Model.Pricing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Price
{
    public interface IRatePlanRepository
    {
        Task<RatePlan?> GetPlanAsync(int id, string? ownerId, bool publicOnly, CancellationToken ct);
        Task<PagedResult<RatePlan>> GetPlansAsync(PaginationRequestDto dto, string? ownerId, bool publicOnly, int? roomTypeId, int? propertyId, string? search, CancellationToken ct);
        Task<bool> RoomTypeAllowedAsync(long roomTypeId, string? ownerId, CancellationToken ct);
        Task<bool> PolicyActiveAsync(int id, CancellationToken ct);
        Task<bool> PlanNameExistsAsync(long roomTypeId, string name, int excludeId, CancellationToken ct);
        Task<List<RatePlanDailyPrice>> GetPricesAsync(int ratePlanId, DateTime from, DateTime to, CancellationToken ct);
        Task<RatePlanDailyPrice?> GetPriceAsync(int id, string? ownerId, CancellationToken ct);
        Task<PagedResult<RatePlanDailyPrice>> GetPriceListAsync(PaginationRequestDto dto, int? ratePlanId, DateTime? from, DateTime? to, string? ownerId, bool openOnly, CancellationToken ct);
        Task AddAsync<T>(T entity, CancellationToken ct) where T : class;
        Task SaveChangesAsync(CancellationToken ct);
    }
}
