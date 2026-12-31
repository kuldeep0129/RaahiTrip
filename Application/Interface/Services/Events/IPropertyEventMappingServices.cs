using Application.Dtos.Common;
using Application.Dtos.Events;

namespace Application.Interface.Services.Events
{
    public interface IPropertyEventMappingServices
    {
        // Create Mapping
        Task<ApiResponse<object>> CreateAsync(
            CreatePropertyEventMappingDto dto,
            string userId,
            CancellationToken ct = default);

        // Update Mapping
        Task<ApiResponse<object>> UpdateAsync(
            UpdatePropertyEventMappingDto dto,
            string userId,
            CancellationToken ct = default);

        // Admin Approval / Rejection
        Task<ApiResponse<object>> UpdateApprovalStatusAsync(
            UpdateEventApprovalDto dto,
            string userId,
            CancellationToken ct = default);

        // Get By Id
        Task<ApiResponse<object>> GetByIdAsync(
            long id,
            CancellationToken ct = default);

        // Get List
        Task<ApiResponse<object>> GetListAsync(
            PaginationRequestDto request,
            long? propertyId,
            long? eventZoneId,
            string? approvalStatus,
            CancellationToken ct = default);
    }
}