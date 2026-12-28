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

        #region State
        Task<ApiResponse<object>> CreateStateAsync(CreateStateDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStateAsync(UpdateStateDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusStateAsync(int Id, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdStateAsync(int Id, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListStateAsync(PaginationRequestDto request, int? countryId, CancellationToken ct = default);
        #endregion


        #region City
        Task<ApiResponse<object>> CreateCityAsync(CreateCityDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateCityAsync(UpdateCityDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusCityAsync(int id, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdCityAsync(int id, bool activeOnly, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListCityAsync(PaginationRequestDto request, int? stateId, string? search, CancellationToken ct = default);

        #endregion


        #region Destination
        Task<ApiResponse<object>> CreateDestinationAsync(CreateDestinationDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateDestinationAsync(UpdateDestinationDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusDestinationAsync(int id, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdDestinationAsync(int id, bool activeOnly, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListDestinationAsync(PaginationRequestDto request, int? cityId, int? parentId, string? search, CancellationToken ct = default);

        #endregion


        #region DestinationMedia
        Task<ApiResponse<object>> UploadDestinationMediaAsync(int destinationId, Stream content, long length, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateDestinationMediaAsync(UpdateDestinationMediaDto dto, Stream? content, string userId, CancellationToken ct = default); Task<ApiResponse<object>> UpdateStatusDestinationMediaAsync(int id, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> DeleteDestinationMediaAsync(int id, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdDestinationMediaAsync(int id, bool activeOnly, CancellationToken ct = default);
        Task<ApiResponse<object>> CreateDestinationMediaAsync(int destinationId, int? displayOrder, Stream content, long length, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListDestinationMediaAsync(PaginationRequestDto request, int? destinationId, string? mediaType, CancellationToken ct = default);

        #endregion
    }
}
