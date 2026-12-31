using Application.Dtos.Common;
using Application.Dtos.Property;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Property
{
    public interface IAmenityService
    {
        Task<ApiResponse<object>> CreateAmenityAsync(CreateAmenityDto dto, string userId);

        Task<ApiResponse<object>> UpdateAmenityAsync(UpdateAmenityDto dto, string userId);

        Task<ApiResponse<object>> UpdateAmenityStatusAsync(UpdateAmenityStatusDto dto, string userId);

        Task<ApiResponse<object>> GetAmenityByIdAsync(int id);

        Task<ApiResponse<object>> GetAmenityListAsync(string? search, bool? isActive);

        Task<ApiResponse<object>> GetActiveAmenitiesAsync();

        Task<ApiResponse<object>> UpdatePropertyAmenitiesAsync(UpdatePropertyAmenitiesDto dto, string userId, bool isAdmin);

        Task<ApiResponse<object>> GetPropertyAmenitiesAsync(int propertyId);
    }
}
