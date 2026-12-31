using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Property;
using Application.Interface.Repository.Property;
using Application.Interface.Services.Property;
using Domain.Entity.Model.Property;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Property
{
    public class AmenityService : IAmenityService
    {
        private readonly IAmenityRepository _repository;

        public AmenityService(IAmenityRepository repository)
        {
            _repository = repository;
        }

        private ApiResponse<object> Response(bool success, string message, object? data, int statusCode)
        {
            return new ApiResponse<object>
            {
                Success = success,
                Message = message,
                Data = data,
                StatusCode = statusCode
            };
        }

        public async Task<ApiResponse<object>> CreateAmenityAsync(CreateAmenityDto dto, string userId)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.AmenityName) || string.IsNullOrWhiteSpace(dto.AmenityCode) || string.IsNullOrWhiteSpace(dto.Category))
            {
                return Response(false, AppMessages.InvalidAmenity, null, StatusCodes.Status400BadRequest);
            }

            var name = dto.AmenityName.Trim();
            var code = dto.AmenityCode.Trim().ToUpperInvariant();

            if (await _repository.AmenityExistsAsync(code) ||
                await _repository.AmenityNameExistsAsync(name))
            {
                return Response(false, AppMessages.AmenityAlreadyExists, null, StatusCodes.Status409Conflict);
            }

            var amenity = new Amenity
            {
                AmenityName = name,
                AmenityCode = code,
                Icon = dto.Icon?.Trim(),
                Category = dto.Category.Trim(),
                IsActive = true,
                CreateAt = DateTime.UtcNow,
                CreateBy = userId
            };

            await _repository.AddAsync(amenity);

            return Response(true, AppMessages.AmenityCreated, new { amenity.Id }, StatusCodes.Status201Created);
        }

        public async Task<ApiResponse<object>> UpdateAmenityAsync(UpdateAmenityDto dto, string userId)
        {
            if (dto == null || dto.Id <= 0 || string.IsNullOrWhiteSpace(dto.AmenityName) || string.IsNullOrWhiteSpace(dto.Category))
            {
                return Response(false, AppMessages.InvalidAmenity, null, StatusCodes.Status400BadRequest);
            }

            var amenity = await _repository.GetByIdAsync(dto.Id);

            if (amenity == null)
            {
                return Response(false, AppMessages.AmenityNotFound, null, StatusCodes.Status404NotFound);
            }

            if (await _repository.AmenityNameExistsAsync(dto.AmenityName.Trim(), dto.Id))
            {
                return Response(false, AppMessages.AmenityAlreadyExists, null, StatusCodes.Status409Conflict);
            }

            amenity.AmenityName = dto.AmenityName.Trim();
            amenity.Icon = dto.Icon?.Trim();
            amenity.Category = dto.Category.Trim();
            amenity.UpdateAt = DateTime.UtcNow;
            amenity.UpdateBy = userId;

            await _repository.UpdateAsync(amenity);

            return Response(true, AppMessages.AmenityUpdated, null, StatusCodes.Status200OK);
        }

        public async Task<ApiResponse<object>> UpdateAmenityStatusAsync(UpdateAmenityStatusDto dto, string userId)
        {
            if (dto == null || dto.Id <= 0)
            {
                return Response(false, AppMessages.InvalidAmenity, null, StatusCodes.Status400BadRequest);
            }

            var amenity = await _repository.GetByIdAsync(dto.Id);

            if (amenity == null)
            {
                return Response(false, AppMessages.AmenityNotFound, null, StatusCodes.Status404NotFound);
            }

            amenity.IsActive = dto.IsActive;
            amenity.UpdateAt = DateTime.UtcNow;
            amenity.UpdateBy = userId;

            await _repository.UpdateAsync(amenity);

            return Response(true, AppMessages.AmenityStatusUpdated, null, StatusCodes.Status200OK);
        }

        public async Task<ApiResponse<object>> GetAmenityByIdAsync(int id)
        {
            if (id <= 0)
            {
                return Response(false, AppMessages.InvalidAmenity, null, StatusCodes.Status400BadRequest);
            }

            var amenity = await _repository.GetByIdAsync(id);

            if (amenity == null)
            {
                return Response(false, AppMessages.AmenityNotFound, null, StatusCodes.Status404NotFound);
            }

            var result = new GetAmenityByIdDto
            {
                Id = amenity.Id,
                AmenityName = amenity.AmenityName,
                AmenityCode = amenity.AmenityCode,
                Icon = amenity.Icon,
                Category = amenity.Category,
                IsActive = amenity.IsActive
            };

            return Response(true, AppMessages.AmenityFetched, result, StatusCodes.Status200OK);
        }

        public async Task<ApiResponse<object>> GetAmenityListAsync(string? search, bool? isActive)
        {
            var amenities = await _repository.GetListAsync(search, isActive);

            var result = amenities.Select(x => new GetAmenityListDto
            {
                Id = x.Id,
                AmenityName = x.AmenityName,
                AmenityCode = x.AmenityCode,
                Icon = x.Icon,
                Category = x.Category,
                IsActive = x.IsActive
            }).ToList();

            return Response(true, AppMessages.AmenityListFetched, result, StatusCodes.Status200OK);
        }

        public async Task<ApiResponse<object>> GetActiveAmenitiesAsync()
        {
            var amenities = await _repository.GetActiveAmenitiesAsync();

            var result = amenities.Select(x => new GetActiveAmenityDto
            {
                Id = x.Id,
                AmenityName = x.AmenityName,
                AmenityCode = x.AmenityCode,
                Icon = x.Icon,
                Category = x.Category
            }).ToList();

            return Response(true, AppMessages.AmenityListFetched, result, StatusCodes.Status200OK);
        }

        public async Task<ApiResponse<object>> UpdatePropertyAmenitiesAsync(UpdatePropertyAmenitiesDto dto, string userId, bool isAdmin)
        {
            if (dto == null || dto.PropertyId <= 0)
            {
                return Response(false, AppMessages.InvalidAmenity, null, StatusCodes.Status400BadRequest);
            }

            var amenityIds = dto.AmenityIds ?? new List<int>();

            if (amenityIds.Any(x => x <= 0))
            {
                return Response(false, AppMessages.InvalidAmenityIds, null, StatusCodes.Status400BadRequest);
            }

            if (amenityIds.Count != amenityIds.Distinct().Count())
            {
                return Response(false, AppMessages.DuplicateAmenityIds, null, StatusCodes.Status400BadRequest);
            }

            if (!await _repository.PropertyExistsAsync(dto.PropertyId))
            {
                return Response(false, AppMessages.PropertyNotFound, null, StatusCodes.Status404NotFound);
            }

            if (!isAdmin && !await _repository.IsPropertyOwnedByUserAsync(dto.PropertyId, userId))
            {
                return Response(false, AppMessages.PropertyUnauthorized, null, StatusCodes.Status403Forbidden);
            }

            var invalidIds = await _repository.GetInvalidAmenityIdsAsync(amenityIds);

            if (invalidIds.Count > 0)
            {
                return Response(false, AppMessages.InvalidAmenityIds, invalidIds, StatusCodes.Status400BadRequest);
            }

            await _repository.UpdatePropertyAmenitiesAsync(dto.PropertyId, amenityIds, userId);

            return Response(true, AppMessages.PropertyAmenitiesUpdated, null, StatusCodes.Status200OK);
        }

        public async Task<ApiResponse<object>> GetPropertyAmenitiesAsync(int propertyId)
        {
            if (propertyId <= 0)
            {
                return Response(false, AppMessages.InvalidAmenity, null, StatusCodes.Status400BadRequest);
            }

            if (!await _repository.PropertyExistsAsync(propertyId))
            {
                return Response(false, AppMessages.PropertyNotFound, null, StatusCodes.Status404NotFound);
            }

            var mappings = await _repository.GetPropertyAmenitiesAsync(propertyId);

            var result = mappings.Select(x => new GetPropertyAmenityDto
            {
                AmenityId = x.AmenityId.Value,
                AmenityName = x.Amenity.AmenityName,
                AmenityCode = x.Amenity.AmenityCode,
                Icon = x.Amenity.Icon,
                Category = x.Amenity.Category
            }).ToList();

            return Response(true, AppMessages.PropertyAmenitiesFetched, result, StatusCodes.Status200OK);
        }
    }
}
