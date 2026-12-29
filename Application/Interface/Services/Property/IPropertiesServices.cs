using Application.Dtos.Common;
using Application.Dtos.Geography;
using Application.Dtos.Property;
using Domain.Entity.Model.Master.Geography;
using Domain.Entity.Model.Property;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Property
{
    public interface IPropertiesServices
    {
        #region Properties
        Task<ApiResponse<object>> CreatePropertiesAsync(PropertyTypeCreateDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdatePropertiesAsync(PropertyTypeUpdateDto dto, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> UpdateStatusPropertiesAsync(int Id, string userId, CancellationToken ct = default);
        Task<ApiResponse<object>> GetByIdPropertiesAsync(int Id, CancellationToken ct = default);
        Task<ApiResponse<object>> GetListPropertiesAsync(PaginationRequestDto request, CancellationToken ct = default);
        #endregion

    }
}
