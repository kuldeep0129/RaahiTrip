using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Geography;
using Application.Interface.Repository.Common;
using Application.Interface.Repository.GeoGraphy;
using Application.Interface.Services.GeoGraphy;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Master.Geography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Geography
{

    public class GeographyServices : IGeographyServices
    {
        private readonly IGeographyRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        public GeographyServices(IGeographyRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<object>> CreateCountryAsync(CreateCountryDto dto, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (dto == null)
            {
                response.Message = AppMessages.RequestBodyNull;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }
            var country = new Country
            {
                CountryCode = dto.CountryCode,
                CountryName = dto.CountryName,
                CurrencyCode = dto.CurrencyCode,
                Description = dto.Description,
                IsActive = true,
                CreateAt = DateTime.UtcNow,
                CreateBy = userId
            };
            await _repository.CreateCountryAsync(country,ct);
            await _unitOfWork.SaveChangesAsync();
            response.Message = AppMessages.RecordCreated;
            response.StatusCode = (int)ApiStausCode.Created;
            response.Success = true;
            return response;

        }

        public async Task<ApiResponse<object>> GetByIdCountryAsync(int Id, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (Id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }
            var res = await _repository.GetByIdCountryAsync(Id,ct);
            var data = new GetCountryDto
            {
                Id = res.Id,
                CountryCode = res.CountryCode,
                CountryName = res.CountryName,
                CurrencyCode = res.CurrencyCode,
                Description = res.Description,
                IsActive = res.IsActive,
            };
            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = data;
            return response;
        }

        public async Task<ApiResponse<object>> GetListCountryAsync(PaginationRequestDto request, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();

            // Step 1: Validate pagination
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
            {
                response.Message = AppMessages.InvalidPaginationParemeters;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            // Step 2: Get paginated countries
            var result = await _repository.GetListCountryAsync(request, ct);

            // Step 3: Map Entity to DTO
            var countries = result.Items.Select(x => new CountryDto
            {
                Id = x.Id,
                CountryCode = x.CountryCode,
                CountryName = x.CountryName,
                CurrencyCode = x.CurrencyCode,
                Description = x.Description,
                IsActive = x.IsActive
            }).ToList();

            // Step 4: Create pagination metadata
            var pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);


            // Step 5: Return API response
            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = countries;
            response.Pagination = pagination;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateCountryAsync(UpdateCountryDto dto, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (dto.Id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }
            var res = await _repository.GetByIdCountryAsync(dto.Id,ct);
            if(res == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.Ok;
                response.Success = true;
                return response;
            }
            res.CountryCode = dto.CountryCode;
            res.CountryName = dto.CountryName;
            res.CurrencyCode = dto.CurrencyCode;
            res.Description = dto.Description;
            res.UpdateAt = DateTime.UtcNow;
            res.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync();
            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateStatusCountryAsync(int Id, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (Id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }
            var res = await _repository.GetByIdCountryAsync(Id, ct);
            if (res == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.Ok;
                response.Success = true;
                return response;
            }
            res.IsActive = !res.IsActive;
            res.UpdateAt = DateTime.UtcNow;
            res.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync();
            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }
    }
}
