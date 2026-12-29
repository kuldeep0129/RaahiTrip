using Application.Dtos.Common;
using Application.Dtos.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Events
{
    public interface IEventServices
    {
        Task<ApiResponse<object>> CreateAsync(CreateEventDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateAsync(UpdateEventDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusAsync(long id, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdAsync(long id, bool activeOnly, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListAsync(PaginationRequestDto request, int? destinationId, string? search, CancellationToken ct = default);
    }
}
