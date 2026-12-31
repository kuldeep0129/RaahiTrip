// Path: Application/Services/Pricing/CancellationPolicyRuleService.cs
using Application.Common.Model;
using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Price;
using Application.Interface.Repository.Price;
using Application.Interface.Services.Price;
using Domain.Entity.Model.Pricing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Services.Pricing
{
    public class CancellationPolicyRuleService : ICancellationPolicyRuleService
    {
        private readonly ICancellationPolicyRepository _repo;

        public CancellationPolicyRuleService(ICancellationPolicyRepository repo) => _repo = repo;

        public async Task<ApiResponse<object>> CreateAsync(CreateCancellationPolicyRuleDto dto, CancellationToken ct)
        {
            if (dto == null) return Fail(400, AppMessages.RequestBodyNull);

            var policy = await _repo.GetByIdAsync(dto.CancellationPolicyId, ct);
            if (policy == null || !policy.IsActive) return Fail(404, AppMessages.RecordNotFound);

            if (!IsValidWith(policy, dto, 0)) return Fail(400, AppMessages.InvalidCancellationRule);

            var rule = new CancellationPolicyRule { CancellationPolicyId = policy.Id, IsActive = true };
            Map(dto, rule);

            await _repo.CreateRuleAsync(rule, ct);
            await _repo.SaveChangesAsync(ct);

            return Ok(ToDto(rule), AppMessages.RecordCreated, 201);
        }

        public async Task<ApiResponse<object>> GetListAsync(int policyId, bool includeInactive, CancellationToken ct)
        {
            if (policyId <= 0) return Fail(400, AppMessages.InvalidId);

            var policy = await _repo.GetByIdAsync(policyId, ct);
            if (policy == null || !policy.IsActive) return Fail(404, AppMessages.RecordNotFound);

            var rules = policy.Rules.Where(r => includeInactive || r.IsActive)
                .OrderBy(r => r.RulePriority).ThenByDescending(r => r.HoursBeforeCheckIn)
                .Select(ToDto).ToList();

            return Ok(rules, AppMessages.RecordFetchSuccess);
        }

        public async Task<ApiResponse<object>> GetByIdAsync(int id, CancellationToken ct)
        {
            if (id <= 0) return Fail(400, AppMessages.InvalidId);

            var rule = await _repo.GetRuleByIdAsync(id, ct);
            if (rule == null || !rule.IsActive || rule.CancellationPolicy?.IsActive != true)
                return Fail(404, AppMessages.RecordNotFound);

            return Ok(ToDto(rule), AppMessages.RecordFetchSuccess);
        }

        public async Task<ApiResponse<object>> UpdateAsync(int id, CancellationPolicyRuleDto dto, CancellationToken ct)
        {
            if (id <= 0) return Fail(400, AppMessages.InvalidId);
            if (dto == null) return Fail(400, AppMessages.RequestBodyNull);

            var rule = await _repo.GetRuleByIdAsync(id, ct);
            if (rule == null || !rule.IsActive) return Fail(404, AppMessages.RecordNotFound);

            var policy = await _repo.GetByIdAsync(rule.CancellationPolicyId, ct);
            if (policy == null || !policy.IsActive) return Fail(404, AppMessages.RecordNotFound);

            if (!IsValidWith(policy, dto, id)) return Fail(400, AppMessages.InvalidCancellationPolicy);

            Map(dto, rule);
            await _repo.SaveChangesAsync(ct);

            return Ok(ToDto(rule), AppMessages.RecordUpdated);
        }

        // Soft delete: row DB me rehti hai, sirf IsActive = false
        public async Task<ApiResponse<object>> DeleteAsync(int id, CancellationToken ct)
        {
            if (id <= 0) return Fail(400, AppMessages.InvalidId);

            var rule = await _repo.GetRuleByIdAsync(id, ct);
            if (rule == null || !rule.IsActive || rule.CancellationPolicy?.IsActive != true)
                return Fail(404, AppMessages.RecordNotFound);

            rule.IsActive = false;
            await _repo.SaveChangesAsync(ct);

            return Ok(ToDto(rule), AppMessages.RecordDeleted);
        }

        internal static CancellationPolicyRuleResponseDto ToDto(CancellationPolicyRule r) => new()
        {
            Id = r.Id,
            CancellationPolicyId = r.CancellationPolicyId,
            HoursBeforeCheckIn = r.HoursBeforeCheckIn,
            RefundPercentage = r.RefundPercentage,
            FixedPenalty = r.FixedPenalty,
            RulePriority = r.RulePriority,
            IsActive = r.IsActive
        };

        private static bool IsValidWith(CancellationPolicy policy, CancellationPolicyRuleDto dto, int excludeId)
        {
            var rules = policy.Rules.Where(r => r.IsActive && r.Id != excludeId)
                .Select(r => (CancellationPolicyRuleDto)ToDto(r))
                .Append(dto).ToList();

            return CancellationRuleValidator.IsValid(rules);
        }

        private static void Map(CancellationPolicyRuleDto dto, CancellationPolicyRule rule)
        {
            rule.HoursBeforeCheckIn = dto.HoursBeforeCheckIn;
            rule.RefundPercentage = dto.RefundPercentage;
            rule.FixedPenalty = dto.FixedPenalty;
            rule.RulePriority = dto.RulePriority;
        }

        private static ApiResponse<object> Ok(object data, string message, int code = 200) =>
            new() { Success = true, StatusCode = code, Message = message, Data = data };

        private static ApiResponse<object> Fail(int code, string message) =>
            new() { Success = false, StatusCode = code, Message = message };
    }
}
