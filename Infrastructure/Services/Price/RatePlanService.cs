using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Price;
using Application.Interface.Repository.Price;
using Application.Interface.Services.Price;
using Domain.Entity.Model.Pricing;
using System;
using static Infrastructure.Services.Price.PricingReply;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Price
{
    public class RatePlanService : IRatePlanService
    {
        private readonly IRatePlanRepository _repo;

        public RatePlanService(IRatePlanRepository repo) => _repo = repo;

        public async Task<ApiResponse<object>> CreateAsync(SaveRatePlanDto dto, string? ownerId, CancellationToken ct)
        {
            var error = await ValidateAsync(dto, ownerId, 0, ct);
            if (error != null) return error;

            var plan = new RatePlan { IsActive = true };
            Map(dto, plan);
            await _repo.AddAsync(plan, ct);
            await _repo.SaveChangesAsync(ct);

            return Ok(ToDto(plan), AppMessages.RecordCreated, 201);
        }

        public async Task<ApiResponse<object>> UpdateAsync(int id, SaveRatePlanDto dto, string? ownerId, CancellationToken ct)
        {
            var plan = await _repo.GetPlanAsync(id, ownerId, false, ct);
            if (plan == null) return Fail(404, AppMessages.RecordNotFound);

            var error = await ValidateAsync(dto, ownerId, id, ct);
            if (error != null) return error;

            Map(dto, plan);
            await _repo.SaveChangesAsync(ct);
            return Ok(ToDto(plan), AppMessages.RecordUpdated);
        }

        public async Task<ApiResponse<object>> UpdateStatusAsync(int id, string? ownerId, CancellationToken ct)
        {
            var plan = await _repo.GetPlanAsync(id, ownerId, false, ct);
            if (plan == null) return Fail(404, AppMessages.RecordNotFound);

            plan.IsActive = !plan.IsActive;
            await _repo.SaveChangesAsync(ct);
            return Ok(ToDto(plan), AppMessages.RecordUpdated);
        }

        public async Task<ApiResponse<object>> GetByIdAsync(int id, string? ownerId, bool publicOnly, CancellationToken ct)
        {
            var plan = await _repo.GetPlanAsync(id, ownerId, publicOnly, ct);
            return plan == null
                ? Fail(404, AppMessages.RecordNotFound)
                : Ok(ToDto(plan), AppMessages.RecordFetchSuccess);
        }

        public async Task<ApiResponse<object>> GetListAsync(PaginationRequestDto dto, string? ownerId, bool publicOnly, int? roomTypeId, int? propertyId, string? search, CancellationToken ct)
        {
            if (!ValidPage(dto)) return Fail(400, AppMessages.InvalidPaginationParemeters);

            var result = await _repo.GetPlansAsync(dto, ownerId, publicOnly, roomTypeId, propertyId, search, ct);
            var data = new PagedResult<RatePlanResponseDto>
            {
                Items = result.Items.Select(ToDto).ToList(),
                TotalRecords = result.TotalRecords
            };
            return Ok(data, AppMessages.RecordFetchSuccess);
        }

        private async Task<ApiResponse<object>?> ValidateAsync(SaveRatePlanDto dto, string? ownerId, int excludeId, CancellationToken ct)
        {
            if (dto == null) return Fail(400, AppMessages.RequestBodyNull);

            var name = dto.RatePlanName?.Trim() ?? string.Empty;
            var meal = dto.MealPlan?.Trim() ?? string.Empty;

            if (name.Length is 0 or > 150 || meal.Length is 0 or > 30 || dto.MinimumNights < 1 ||
                dto.MaximumNights < dto.MinimumNights)
                return Fail(400, AppMessages.InvalidRatePlan);

            if (!await _repo.RoomTypeAllowedAsync(dto.RoomTypeId, ownerId, ct))
                return Fail(400, AppMessages.InvalidRoomType);

            if (dto.CancellationPolicyId is { } policyId && !await _repo.PolicyActiveAsync(policyId, ct))
                return Fail(400, AppMessages.InvalidCancellationPolicySelected);

            if (await _repo.PlanNameExistsAsync(dto.RoomTypeId, name, excludeId, ct))
                return Fail(409, AppMessages.RatePlanAlreadyExists);

            return null;
        }

        private static void Map(SaveRatePlanDto dto, RatePlan p)
        {
            p.RoomTypeId = dto.RoomTypeId;
            p.RatePlanName = dto.RatePlanName.Trim();
            p.MealPlan = dto.MealPlan.Trim();
            p.Refundable = dto.Refundable;
            p.CancellationPolicyId = dto.CancellationPolicyId;
            p.MinimumNights = dto.MinimumNights;
            p.MaximumNights = dto.MaximumNights;
        }

        private static RatePlanResponseDto ToDto(RatePlan p) => new()
        {
            Id = p.Id,
            RoomTypeId = p.RoomTypeId,
            RatePlanName = p.RatePlanName,
            MealPlan = p.MealPlan,
            Refundable = p.Refundable,
            CancellationPolicyId = p.CancellationPolicyId,
            MinimumNights = p.MinimumNights,
            MaximumNights = p.MaximumNights,
            IsActive = p.IsActive
        };

        
    }
}
