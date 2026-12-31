using Application.Dtos.Common;
using Application.Dtos.Price;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Price
{
    public interface ICancellationPolicyRuleService
    {
        Task<ApiResponse<object>> CreateAsync(CreateCancellationPolicyRuleDto dto, CancellationToken ct);
        Task<ApiResponse<object>> GetListAsync(int policyId, bool includeInactive, CancellationToken ct);
        Task<ApiResponse<object>> GetByIdAsync(int id, CancellationToken ct);
        Task<ApiResponse<object>> UpdateAsync(int id, CancellationPolicyRuleDto dto, CancellationToken ct);
        Task<ApiResponse<object>> DeleteAsync(int id, CancellationToken ct);
    }
}
