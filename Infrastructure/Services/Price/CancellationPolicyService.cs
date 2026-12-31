// Path: Application/Services/Pricing/CancellationPolicyService.cs
using Application.Common.Model;
using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Price;
using Application.Interface.Repository.Price;
using Application.Interface.Services.Price;
using Domain.Entity.Common;
using Domain.Entity.Model.Pricing;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Services.Pricing
{
    public class CancellationPolicyService : ICancellationPolicyService
    {
        private readonly ICancellationPolicyRepository _repo;

        public CancellationPolicyService(ICancellationPolicyRepository repo) => _repo = repo;

        public async Task<ApiResponse<object>> CreateAsync(SaveCancellationPolicyDto dto, CancellationToken ct)
        {
            var error = await ValidateAsync(dto, 0, ct);
            if (error != null) return error;

            var policy = new CancellationPolicy { IsActive = true };
            Map(dto, policy);

            await _repo.CreateAsync(policy, ct);
            await _repo.SaveChangesAsync(ct);

            return Ok(ToDto(policy), AppMessages.RecordCreated, 201);
        }

        public async Task<ApiResponse<object>> UpdateAsync(int id, SaveCancellationPolicyDto dto, CancellationToken ct)
        {
            if (id <= 0) return Fail(400, AppMessages.InvalidId);

            var policy = await _repo.GetByIdAsync(id, ct);
            if (policy == null) return Fail(404, AppMessages.RecordNotFound);

            var error = await ValidateAsync(dto, id, ct);
            if (error != null) return error;

            if (policy.IsActive == false) return Fail(404, AppMessages.RecordNotFound);

            // Naye rules aaye hain to purane soft delete; rules khali ho to purane waise hi
            if (dto.Rules?.Count > 0)
                foreach (var rule in policy.Rules.Where(r => r.IsActive))
                    rule.IsActive = false;
            Map(dto, policy);

            await _repo.SaveChangesAsync(ct);
            return Ok(ToDto(policy), AppMessages.RecordUpdated);
        }

        public async Task<ApiResponse<object>> UpdateStatusAsync(int id, CancellationToken ct)
        {
            if (id <= 0) return Fail(400, AppMessages.InvalidId);

            var policy = await _repo.GetByIdAsync(id, ct);
            if (policy == null) return Fail(404, AppMessages.RecordNotFound);

            policy.IsActive = !policy.IsActive;
            await _repo.SaveChangesAsync(ct);

            return Ok(ToDto(policy), AppMessages.RecordUpdated);
        }

        public async Task<ApiResponse<object>> GetByIdAsync(int id, bool activeOnly, CancellationToken ct)
        {
            if (id <= 0) return Fail(400, AppMessages.InvalidId);

            var policy = await _repo.GetByIdAsync(id, ct);
            if (policy == null || (activeOnly && !policy.IsActive))
                return Fail(404, AppMessages.RecordNotFound);

            return Ok(ToDto(policy), AppMessages.RecordFetchSuccess);
        }

        public async Task<ApiResponse<object>> GetListAsync(PaginationRequestDto dto, string? search, bool activeOnly, CancellationToken ct)
        {
            if (dto.Page <= 0 || dto.PageSize is <= 0 or > 100)
                return Fail(400, AppMessages.InvalidPaginationParemeters);

            var result = await _repo.GetListAsync(dto, search, activeOnly, ct);
            var data = new PagedResult<CancellationPolicyResponseDto>
            {
                Items = result.Items.Select(ToDto).ToList(),
                TotalRecords = result.TotalRecords
            };
            return Ok(data, AppMessages.RecordFetchSuccess);
        }

        public async Task<ApiResponse<object>> GetByBookingAsync(int bookingId, string customerId, CancellationToken ct)
        {
            if (bookingId <= 0) return Fail(400, AppMessages.InvalidId);

            var policyId = await _repo.GetPolicyIdByBookingAsync(bookingId, customerId, ct);
            if (policyId == null) return Fail(404, AppMessages.RecordNotFound);

            // booking wali policy baad me inactive ho jaye tab bhi dikhni chahiye
            return await GetByIdAsync(policyId.Value, false, ct);
        }

        private async Task<ApiResponse<object>?> ValidateAsync(SaveCancellationPolicyDto dto, int excludeId, CancellationToken ct)
        {
            if (dto == null) return Fail(400, AppMessages.RequestBodyNull);

            var name = dto.PolicyName?.Trim() ?? string.Empty;
            var type = dto.PolicyType?.Trim() ?? string.Empty;
            var rules = dto.Rules ?? new List<CancellationPolicyRuleDto>();

            if (name.Length is 0 or > 150 || type.Length is 0 or > 30 || !CancellationRuleValidator.IsValid(rules))
                return Fail(400, AppMessages.InvalidCancellationPolicy);

            if (await _repo.NameExistsAsync(name, excludeId, ct))
                return Fail(409, AppMessages.CancellationPolicyAlreadyExists);

            return null;
        }

        private static void Map(SaveCancellationPolicyDto dto, CancellationPolicy policy)
        {
            policy.PolicyName = dto.PolicyName.Trim();
            policy.Description = dto.Description?.Trim();
            policy.PolicyType = dto.PolicyType.Trim();
            foreach (var r in dto.Rules ?? new List<CancellationPolicyRuleDto>())
                policy.Rules.Add(new CancellationPolicyRule
                {
                    HoursBeforeCheckIn = r.HoursBeforeCheckIn,
                    RefundPercentage = r.RefundPercentage,
                    FixedPenalty = r.FixedPenalty,
                    RulePriority = r.RulePriority,
                    IsActive = true
                });
        }

        private static CancellationPolicyResponseDto ToDto(CancellationPolicy p) => new()
        {
            Id = p.Id,
            PolicyName = p.PolicyName,
            Description = p.Description,
            PolicyType = p.PolicyType,
            IsActive = p.IsActive,
            Rules = p.Rules.Where(r => r.IsActive)
                .OrderBy(r => r.RulePriority).ThenByDescending(r => r.HoursBeforeCheckIn)
                .Select(CancellationPolicyRuleService.ToDto).ToList()
        };

        private static ApiResponse<object> Ok(object data, string message, int code = 200) =>
            new() { Success = true, StatusCode = code, Message = message, Data = data };

        private static ApiResponse<object> Fail(int code, string message) =>
            new() { Success = false, StatusCode = code, Message = message };
    }
}
