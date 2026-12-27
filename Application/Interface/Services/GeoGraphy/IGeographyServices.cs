using Application.Dtos.Common;
using Application.Dtos.Geography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.GeoGraphy
{
    public interface IGeographyServices
    {
        #region Country
        Task<ApiResponse<object>> CreateCountryAsync(CreateCountryDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateCountryAsync(UpdateCountryDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusCountryAsync(int Id, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdCountryAsync(int Id, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListCountryAsync(PaginationRequestDto request, CancellationToken ct = default);
        #endregion
    }
}
