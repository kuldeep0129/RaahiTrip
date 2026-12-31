// Path: Application/Interface/Services/Pricing/ICancellationPolicyService.cs
using Application.Common.Model;
using Application.Dtos.Common;
using Application.Dtos.Price;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Interface.Services.Price
{
    public interface ICancellationPolicyService
    {
        Task<ApiResponse<object>> CreateAsync(SaveCancellationPolicyDto dto, CancellationToken ct);
        Task<ApiResponse<object>> UpdateAsync(int id, SaveCancellationPolicyDto dto, CancellationToken ct);
        Task<ApiResponse<object>> UpdateStatusAsync(int id, CancellationToken ct);
        Task<ApiResponse<object>> GetByIdAsync(int id, bool activeOnly, CancellationToken ct);
        Task<ApiResponse<object>> GetListAsync(PaginationRequestDto dto, string? search, bool activeOnly, CancellationToken ct);
        Task<ApiResponse<object>> GetByBookingAsync(int bookingId, string customerId, CancellationToken ct);
    }
}
