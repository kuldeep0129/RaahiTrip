using Application.Dtos.Common;
using Application.Dtos.Price;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Price
{
    public interface IRatePlanService
    {
        Task<ApiResponse<object>> CreateAsync(SaveRatePlanDto dto, string? ownerId, CancellationToken ct);
        Task<ApiResponse<object>> UpdateAsync(int id, SaveRatePlanDto dto, string? ownerId, CancellationToken ct);
        Task<ApiResponse<object>> UpdateStatusAsync(int id, string? ownerId, CancellationToken ct);
        Task<ApiResponse<object>> GetByIdAsync(int id, string? ownerId, bool publicOnly, CancellationToken ct);
        Task<ApiResponse<object>> GetListAsync(PaginationRequestDto dto, string? ownerId, bool publicOnly, int? roomTypeId, int? propertyId, string? search, CancellationToken ct);
    }

    public interface IRatePlanDailyPriceService
    {
        Task<ApiResponse<object>> BulkCreateAsync(DailyPriceRangeDto dto, string? ownerId, CancellationToken ct);
        Task<ApiResponse<object>> BulkUpdateAsync(DailyPriceRangeDto dto, string? ownerId, CancellationToken ct);
        Task<ApiResponse<object>> GetByIdAsync(int id, string? ownerId, CancellationToken ct);
        Task<ApiResponse<object>> GetListAsync(PaginationRequestDto dto, int? ratePlanId, DateTime? from, DateTime? to, string? ownerId, CancellationToken ct);
        Task<ApiResponse<object>> GetAvailableAsync(PaginationRequestDto dto, int ratePlanId, DateTime? from, DateTime? to, CancellationToken ct);
        Task<ApiResponse<object>> CalculateAsync(int ratePlanId, DateTime checkIn, DateTime checkOut, int adults, int children, CancellationToken ct);
    }
}
