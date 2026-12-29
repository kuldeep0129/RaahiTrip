using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Geography;
using Application.Dtos.Property;
using Application.Interface.Repository.Common;
using Application.Interface.Repository.Property;
using Application.Interface.Services.Property;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Master.Geography;
using Domain.Entity.Model.Property;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Property
{
    public class PropertiesServices : IPropertiesServices
    {
        private readonly IPropertiesRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        public PropertiesServices(IPropertiesRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<object>> CreatePropertiesAsync(PropertyTypeCreateDto dto, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (dto == null)
            {
                response.Message = AppMessages.RequestBodyNull;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var code = dto.Code?.Trim().ToUpperInvariant();
            var name = dto.Name?.Trim();
            if (string.IsNullOrEmpty(code) || code.Length > 10 || string.IsNullOrEmpty(name) )
            {
                response.Message = AppMessages.InvalidCountryData;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (await _repository.PropertiesDuplicateAsync(code, name, 0, ct))
            {
                response.Message = AppMessages.PropertyTypeAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var country = new PropertyType
            {
                Code = code,
                Name = name,
                IsActive = true,
                CreateAt = DateTime.UtcNow,
                CreateBy = userId
            };

            try
            {
                await _repository.CreatePropertiesAsync(country, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                response.Message = AppMessages.PropertyTypeAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordCreated;
            response.StatusCode = (int)ApiStausCode.Created;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> GetByIdPropertiesAsync(int Id, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (Id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var res = await _repository.GetByIdPropertiesAsync(Id, ct);
            if (res == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            var data = new PropertyTypeResponseDto
            {
                Id = res.Id,
                Code = res.Code,
                Name = res.Name,
                IsActive = res.IsActive
            };

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = data;
            return response;
        }

        public async Task<ApiResponse<object>> GetListPropertiesAsync(PaginationRequestDto request, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
            {
                response.Message = AppMessages.InvalidPaginationParemeters;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var result = await _repository.GetListPropertiesAsync(request, ct);

            var countries = result.Items.Select(x => new PropertyTypeResponseDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                IsActive = x.IsActive
            }).ToList();

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = countries;
            response.Pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);
            return response;
        }

        public async Task<ApiResponse<object>> UpdatePropertiesAsync(PropertyTypeUpdateDto dto, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (dto == null)
            {
                response.Message = AppMessages.RequestBodyNull;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (dto.Id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var code = dto.Code?.Trim().ToUpperInvariant();
            var name = dto.Name?.Trim();
            if (string.IsNullOrEmpty(code) || code.Length > 10 || string.IsNullOrEmpty(name))
            {
                response.Message = AppMessages.InvalidPropertyType;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var country = await _repository.GetByIdPropertiesAsync(dto.Id, ct);
            if (country == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            if (await _repository.PropertiesDuplicateAsync(code, name, dto.Id, ct))
            {
                response.Message = AppMessages.PropertyTypeAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            country.Code = code;
            country.Name = name;
            country.UpdateAt = DateTime.UtcNow;
            country.UpdateBy = userId;

            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                response.Message = AppMessages.PropertyTypeAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateStatusPropertiesAsync(int Id, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (Id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var country = await _repository.GetByIdPropertiesAsync(Id, ct);
            if (country == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            country.IsActive = !country.IsActive;
            country.UpdateAt = DateTime.UtcNow;
            country.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }
    }
}
