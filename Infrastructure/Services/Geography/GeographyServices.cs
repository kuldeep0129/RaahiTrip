using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Geography;
using Application.Interface.Repository.Common;
using Application.Interface.Repository.GeoGraphy;
using Application.Interface.Services.Common;
using Application.Interface.Services.GeoGraphy;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Master.Geography;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastructure.Services.Geography
{

    public class GeographyServices : IGeographyServices
    {
        private readonly IGeographyRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorage _storage;

        public GeographyServices(IGeographyRepository repository, IUnitOfWork unitOfWork, IFileStorage storage)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _storage = storage;
        }

        #region Country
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

            var code = dto.CountryCode?.Trim().ToUpperInvariant();
            var name = dto.CountryName?.Trim();
            var currency = dto.CurrencyCode?.Trim().ToUpperInvariant();
            var description = dto.Description?.Trim();
            if (string.IsNullOrEmpty(code) || code.Length > 10 || string.IsNullOrEmpty(name) || name.Length > 100 || currency?.Length != 3 || description?.Length > 500)
            {
                response.Message = AppMessages.InvalidCountryData;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (await _repository.CountryDuplicateAsync(code, name, 0, ct))
            {
                response.Message = AppMessages.CountryAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var country = new Country
            {
                CountryCode = code,
                CountryName = name,
                CurrencyCode = currency,
                Description = description,
                IsActive = true,
                CreateAt = DateTime.UtcNow,
                CreateBy = userId
            };

            try
            {
                await _repository.CreateCountryAsync(country, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                response.Message = AppMessages.CountryAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordCreated;
            response.StatusCode = (int)ApiStausCode.Created;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateCountryAsync(UpdateCountryDto dto, string userId, CancellationToken ct = default)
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

            var code = dto.CountryCode?.Trim().ToUpperInvariant();
            var name = dto.CountryName?.Trim();
            var currency = dto.CurrencyCode?.Trim().ToUpperInvariant();
            var description = dto.Description?.Trim();
            if (string.IsNullOrEmpty(code) || code.Length > 10 || string.IsNullOrEmpty(name)
                || name.Length > 100 || currency?.Length != 3 || description?.Length > 500)
            {
                response.Message = AppMessages.InvalidCountryData;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var country = await _repository.GetByIdCountryAsync(dto.Id, ct);
            if (country == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            if (await _repository.CountryDuplicateAsync(code, name, dto.Id, ct))
            {
                response.Message = AppMessages.CountryAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            country.CountryCode = code;
            country.CountryName = name;
            country.CurrencyCode = currency;
            country.Description = description;
            country.UpdateAt = DateTime.UtcNow;
            country.UpdateBy = userId;

            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                response.Message = AppMessages.CountryAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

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

            var country = await _repository.GetByIdCountryAsync(Id, ct);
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

            var res = await _repository.GetByIdCountryAsync(Id, ct);
            if (res == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            var data = new GetCountryDto
            {
                Id = res.Id,
                CountryCode = res.CountryCode,
                CountryName = res.CountryName,
                CurrencyCode = res.CurrencyCode,
                Description = res.Description,
                IsActive = res.IsActive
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
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
            {
                response.Message = AppMessages.InvalidPaginationParemeters;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var result = await _repository.GetListCountryAsync(request, ct);

            var countries = result.Items.Select(x => new CountryDto
            {
                Id = x.Id,
                CountryCode = x.CountryCode,
                CountryName = x.CountryName,
                CurrencyCode = x.CurrencyCode,
                Description = x.Description,
                IsActive = x.IsActive
            }).ToList();

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = countries;
            response.Pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);
            return response;
        }
        #endregion

        #region State
        public async Task<ApiResponse<object>> CreateStateAsync(CreateStateDto dto, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (dto == null)
            {
                response.Message = AppMessages.RequestBodyNull;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var code = dto.StateCode?.Trim().ToUpperInvariant();
            var name = dto.StateName?.Trim();
            var description = dto.Description?.Trim();
            if (string.IsNullOrEmpty(code) || code.Length > 10 || string.IsNullOrEmpty(name) || name.Length > 100 || description?.Length > 500)
            {
                response.Message = AppMessages.InvalidStateData;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (!await _repository.CountryExistsAsync(dto.CountryId, ct))
            {
                response.Message = AppMessages.InvalidCountry;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (await _repository.StateExistsAsync(dto.CountryId, code, name, 0, ct))
            {
                response.Message = AppMessages.StateAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var state = new State
            {
                StateCode = code,
                StateName = name,
                Description = description,
                CountryId = dto.CountryId,
                IsActive = true,
                CreateAt = DateTime.UtcNow,
                CreateBy = userId
            };

            try
            {
                await _repository.CreateStateAsync(state, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                response.Message = AppMessages.StateAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordCreated;
            response.StatusCode = (int)ApiStausCode.Created;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateStateAsync(UpdateStateDto dto, string userId, CancellationToken ct = default)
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

            var code = dto.StateCode?.Trim().ToUpperInvariant();
            var name = dto.StateName?.Trim();
            var description = dto.Description?.Trim();
            if (string.IsNullOrEmpty(code) || code.Length > 10 || string.IsNullOrEmpty(name) || name.Length > 100 || description?.Length > 500)
            {
                response.Message = AppMessages.InvalidStateData;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var state = await _repository.GetByIdStateAsync(dto.Id, ct);
            if (state == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            if (!await _repository.CountryExistsAsync(dto.CountryId, ct))
            {
                response.Message = AppMessages.InvalidCountry;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (await _repository.StateExistsAsync(dto.CountryId, code, name, dto.Id, ct))
            {
                response.Message = AppMessages.StateAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            state.StateCode = code;
            state.StateName = name;
            state.Description = description;
            state.CountryId = dto.CountryId;
            state.UpdateAt = DateTime.UtcNow;
            state.UpdateBy = userId;

            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                response.Message = AppMessages.StateAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateStatusStateAsync(int Id, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (Id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var state = await _repository.GetByIdStateAsync(Id, ct);
            if (state == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            state.IsActive = !state.IsActive;
            state.UpdateAt = DateTime.UtcNow;
            state.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> GetByIdStateAsync(int Id, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (Id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var res = await _repository.GetByIdStateAsync(Id, ct);
            if (res == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            var data = new StateDto
            {
                Id = res.Id,
                StateCode = res.StateCode,
                StateName = res.StateName,
                Description = res.Description,
                CountryId = res.CountryId,
                CountryName = res.Country?.CountryName,
                IsActive = res.IsActive
            };

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = data;
            return response;
        }

        public async Task<ApiResponse<object>> GetListStateAsync(PaginationRequestDto request, int? countryId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
            {
                response.Message = AppMessages.InvalidPaginationParemeters;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var result = await _repository.GetListStateAsync(request, countryId, ct);

            var states = result.Items.Select(x => new StateDto
            {
                Id = x.Id,
                StateCode = x.StateCode,
                StateName = x.StateName,
                Description = x.Description,
                CountryId = x.CountryId,
                CountryName = x.Country?.CountryName,
                IsActive = x.IsActive
            }).ToList();

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = states;
            response.Pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);
            return response;
        }
        #endregion

        #region City
        public async Task<ApiResponse<object>> CreateCityAsync(CreateCityDto dto, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (dto == null)
            {
                response.Message = AppMessages.RequestBodyNull;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var code = dto.CityCode?.Trim().ToUpperInvariant();
            var name = dto.CityName?.Trim();
            var pincode = dto.Pincode?.Trim();
            var description = dto.Description?.Trim();
            if (string.IsNullOrEmpty(code) || code.Length > 10 || string.IsNullOrEmpty(name) || name.Length > 100 || description?.Length > 500 || (!string.IsNullOrEmpty(pincode) && !Regex.IsMatch(pincode, @"^[1-9][0-9]{5}\z")) || dto.Latitude < -90 || dto.Latitude > 90 || dto.Longitude < -180 || dto.Longitude > 180)
            {
                response.Message = AppMessages.InvalidCityData;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (!await _repository.StateExistsAsync(dto.StateId, ct))
            {
                response.Message = AppMessages.InvalidState;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (await _repository.DuplicateCityAsync(dto.StateId, code, name, 0, ct))
            {
                response.Message = AppMessages.CityAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var city = new Citys
            {
                CityCode = code,
                CityName = name,
                Pincode = pincode,
                Description = description,
                StateId = dto.StateId,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                IsActive = true,
                CreateAt = DateTime.UtcNow,
                CreateBy = userId
            };

            try
            {
                await _repository.CreateCityAsync(city, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                response.Message = AppMessages.CityAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordCreated;
            response.StatusCode = (int)ApiStausCode.Created;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateCityAsync(UpdateCityDto dto, string userId, CancellationToken ct = default)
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

            var code = dto.CityCode?.Trim().ToUpperInvariant();
            var name = dto.CityName?.Trim();
            var pincode = dto.Pincode?.Trim();
            var description = dto.Description?.Trim();
            if (string.IsNullOrEmpty(code) || code.Length > 10 || string.IsNullOrEmpty(name) || name.Length > 100 || description?.Length > 500 || (!string.IsNullOrEmpty(pincode) && !Regex.IsMatch(pincode, @"^[1-9][0-9]{5}\z")) || dto.Latitude < -90 || dto.Latitude > 90 || dto.Longitude < -180 || dto.Longitude > 180)
            {
                response.Message = AppMessages.InvalidCityData;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var city = await _repository.GetByIdCityAsync(dto.Id, ct);
            if (city == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            if (!await _repository.StateExistsAsync(dto.StateId, ct))
            {
                response.Message = AppMessages.InvalidState;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (await _repository.DuplicateCityAsync(dto.StateId, code, name, dto.Id, ct))
            {
                response.Message = AppMessages.CityAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            city.CityCode = code;
            city.CityName = name;
            city.Pincode = pincode;
            city.Description = description;
            city.StateId = dto.StateId;
            city.Latitude = dto.Latitude;
            city.Longitude = dto.Longitude;
            city.UpdateAt = DateTime.UtcNow;
            city.UpdateBy = userId;

            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                response.Message = AppMessages.CityAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateStatusCityAsync(int id, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var city = await _repository.GetByIdCityAsync(id, ct);
            if (city == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            city.IsActive = !city.IsActive;
            city.UpdateAt = DateTime.UtcNow;
            city.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> GetByIdCityAsync(int id, bool activeOnly, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var city = await _repository.GetByIdCityAsync(id, ct);
            if (city == null || (activeOnly && !city.IsActive))
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            var data = new CityDto
            {
                Id = city.Id,
                CityCode = city.CityCode,
                CityName = city.CityName,
                Pincode = city.Pincode,
                Description = city.Description,
                StateId = city.StateId,
                StateName = city.State?.StateName,
                Latitude = city.Latitude,
                Longitude = city.Longitude,
                IsActive = city.IsActive
            };

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = data;
            return response;
        }

        public async Task<ApiResponse<object>> GetListCityAsync(PaginationRequestDto request, int? stateId, string? search, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
            {
                response.Message = AppMessages.InvalidPaginationParemeters;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var result = await _repository.GetListCityAsync(request, stateId, search, ct);

            var cities = result.Items.Select(x => new CityDto
            {
                Id = x.Id,
                CityCode = x.CityCode,
                CityName = x.CityName,
                Pincode = x.Pincode,
                Description = x.Description,
                StateId = x.StateId,
                StateName = x.State?.StateName,
                Latitude = x.Latitude,
                Longitude = x.Longitude,
                IsActive = x.IsActive
            }).ToList();

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = cities;
            response.Pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);
            return response;
        }

        #endregion

        #region Destination
        public async Task<ApiResponse<object>> CreateDestinationAsync(CreateDestinationDto dto, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (dto == null)
            {
                response.Message = AppMessages.RequestBodyNull;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var name = dto.DestinationName?.Trim();
            if (string.IsNullOrEmpty(name) || name.Length > 150)
            {
                response.Message = AppMessages.InvalidDestinationName;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (!await _repository.CityExistsDestinationAsync(dto.CityId, ct))
            {
                response.Message = AppMessages.InvalidCity;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (dto.ParentDestinationId.HasValue
                && !await _repository.ValidParentDestinationAsync(dto.ParentDestinationId.Value, 0, ct))
            {
                response.Message = AppMessages.InvalidParentDestination;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (await _repository.DuplicateDestinationAsync(dto.CityId, name, 0, ct))
            {
                response.Message = AppMessages.DestinationAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var destination = new Destinations
            {
                CityId = dto.CityId,
                ParentDestinationId = dto.ParentDestinationId,
                DestinationName = name,
                IsActive = true,
                CreateAt = DateTime.UtcNow,
                CreateBy = userId
            };

            try
            {
                await _repository.CreateDestinationAsync(destination, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                response.Message = AppMessages.DestinationAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordCreated;
            response.StatusCode = (int)ApiStausCode.Created;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateDestinationAsync(UpdateDestinationDto dto, string userId, CancellationToken ct = default)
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

            var name = dto.DestinationName?.Trim();
            if (string.IsNullOrEmpty(name) || name.Length > 150)
            {
                response.Message = AppMessages.InvalidDestinationName;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var destination = await _repository.GetByIdDestinationAsync(dto.Id, ct);
            if (destination == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            if (!await _repository.CityExistsDestinationAsync(dto.CityId, ct))
            {
                response.Message = AppMessages.InvalidCity;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (dto.ParentDestinationId.HasValue
                && !await _repository.ValidParentDestinationAsync(dto.ParentDestinationId.Value, dto.Id, ct))
            {
                response.Message = AppMessages.InvalidParentDestination;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (await _repository.DuplicateDestinationAsync(dto.CityId, name, dto.Id, ct))
            {
                response.Message = AppMessages.DestinationAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            // Navigation reset, taaki parent hatane (null) par bhi sahi save ho
            destination.City = null!;
            destination.Destination = null;
            destination.CityId = dto.CityId;
            destination.ParentDestinationId = dto.ParentDestinationId;
            destination.DestinationName = name;
            destination.UpdateAt = DateTime.UtcNow;
            destination.UpdateBy = userId;

            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                response.Message = AppMessages.DestinationAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateStatusDestinationAsync(int id, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var destination = await _repository.GetByIdDestinationAsync(id, ct);
            if (destination == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            destination.IsActive = !destination.IsActive;
            destination.UpdateAt = DateTime.UtcNow;
            destination.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> GetByIdDestinationAsync(int id, bool activeOnly, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var x = await _repository.GetByIdDestinationAsync(id, ct);
            if (x == null || (activeOnly && !x.IsActive))
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            var data = new DestinationDto
            {
                Id = x.Id,
                CityId = x.CityId,
                CityName = x.City?.CityName,
                ParentDestinationId = x.ParentDestinationId,
                ParentDestinationName = x.Destination?.DestinationName,
                DestinationName = x.DestinationName,
                IsActive = x.IsActive
            };

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = data;
            return response;
        }

        public async Task<ApiResponse<object>> GetListDestinationAsync(PaginationRequestDto request, int? cityId, int? parentId, string? search, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
            {
                response.Message = AppMessages.InvalidPaginationParemeters;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var result = await _repository.GetListDestinationAsync(request, cityId, parentId, search, ct);

            var destinations = result.Items.Select(x => new DestinationDto
            {
                Id = x.Id,
                CityId = x.CityId,
                CityName = x.City?.CityName,
                ParentDestinationId = x.ParentDestinationId,
                ParentDestinationName = x.Destination?.DestinationName,
                DestinationName = x.DestinationName,
                IsActive = x.IsActive
            }).ToList();

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = destinations;
            response.Pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);
            return response;
        }
        #endregion

        #region DestinationMedia

        public async Task<ApiResponse<object>> CreateDestinationMediaAsync(int destinationId, int? displayOrder, Stream content, long length, string userId, CancellationToken ct = default)
        {
            if (displayOrder < 0 || displayOrder > 1000)
                return Fail(AppMessages.InvalidDisplayOrder, ApiStausCode.BadRequest);

            var kind = await _storage.DetectAsync(content, ct);
            if (kind is null or FileKind.Pdf) // destination media me sirf image/video
                return Fail(AppMessages.InvalidMediaFile, ApiStausCode.BadRequest);

            var destination = await _repository.GetDestinationAsync(destinationId, ct);
            if (destination == null)
                return Fail(AppMessages.InvalidDestination, ApiStausCode.BadRequest);

            var order = displayOrder ?? await _repository.NextOrderDestinationMediaAsync(destinationId, ct);
            var file = await _storage.UploadAsync(content, "destinations", ct);
            var media = new DestinationMedia
            {
                DestinationId = destinationId,
                DestinationName = destination.DestinationName,
                MediaType = file.Kind.ToString(),
                FilePath = file.Url,
                PublicId = file.PublicId,
                DisplayOrder = order,
                IsActive = true,
                CreateAt = DateTime.UtcNow,
                CreateBy = userId
            };

            try
            {
                await _repository.CreateDestinationMediaAsync(media, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch
            {
                await _storage.DeleteAsync(file.PublicId, file.Kind);
                throw;
            }

            return new ApiResponse<object>
            {
                Success = true,
                StatusCode = (int)ApiStausCode.Created,
                Message = AppMessages.RecordCreated,
                Data = ToDto(media)
            };
        }

        public async Task<ApiResponse<object>> UpdateDestinationMediaAsync(UpdateDestinationMediaDto dto, Stream? content, string userId, CancellationToken ct = default)
        {
            if (dto.DisplayOrder < 0 || dto.DisplayOrder > 1000)
                return Fail(AppMessages.InvalidDisplayOrder, ApiStausCode.BadRequest);

            var media = await _repository.GetByIdDestinationMediaAsync(dto.Id, ct);
            if (media == null)
                return Fail(AppMessages.RecordNotFound, ApiStausCode.NotFound);

            media.DisplayOrder = dto.DisplayOrder ?? media.DisplayOrder;
            media.UpdateAt = DateTime.UtcNow;
            media.UpdateBy = userId;

            if (content == null)
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }
            else
            {
                var kind = await _storage.DetectAsync(content, ct);
                if (kind is null or FileKind.Pdf)
                    return Fail(AppMessages.InvalidMediaFile, ApiStausCode.BadRequest);

                await _storage.ReplaceAsync(content, "destinations", media.PublicId, KindOf(media), async file =>
                {
                    media.FilePath = file.Url;
                    media.PublicId = file.PublicId;
                    media.MediaType = file.Kind.ToString();
                    await _unitOfWork.SaveChangesAsync(ct);
                }, ct);
            }

            return new ApiResponse<object>
            {
                Success = true,
                StatusCode = (int)ApiStausCode.Ok,
                Message = AppMessages.RecordUpdated,
                Data = ToDto(media)
            };
        }

        public async Task<ApiResponse<object>> UploadDestinationMediaAsync(int destinationId, Stream content, long length, string userId, CancellationToken ct = default)
        {
            // Type aur size check ab storage service karti hai
            var kind = await _storage.DetectAsync(content, ct);
            if (kind is null or FileKind.Pdf)
                return Fail(AppMessages.InvalidMediaFile, ApiStausCode.BadRequest);

            var destination = await _repository.GetDestinationAsync(destinationId, ct);
            if (destination == null)
                return Fail(AppMessages.InvalidDestination, ApiStausCode.BadRequest);

            var order = await _repository.NextOrderDestinationMediaAsync(destinationId, ct);

            // Cloudinary pe upload
            var file = await _storage.UploadAsync(content, "destinations", ct);

            var media = new DestinationMedia
            {
                DestinationId = destinationId,
                DestinationName = destination.DestinationName,
                MediaType = file.Kind.ToString(),   // "Image" ya "Video"
                FilePath = file.Url,
                PublicId = file.PublicId,
                DisplayOrder = order,
                IsActive = true,
                CreateAt = DateTime.UtcNow,
                CreateBy = userId
            };

            try
            {
                await _repository.CreateDestinationMediaAsync(media, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch
            {
                // DB fail hua to Cloudinary se bhi hata do
                await _storage.DeleteAsync(file.PublicId, file.Kind);
                throw;
            }

            return new ApiResponse<object>
            {
                Success = true,
                StatusCode = (int)ApiStausCode.Created,
                Message = AppMessages.RecordCreated,
                Data = ToDto(media)
            };
        }

        public async Task<ApiResponse<object>> UpdateStatusDestinationMediaAsync(int id, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            var media = await _repository.GetByIdDestinationMediaAsync(id, ct);
            if (media == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            media.IsActive = !media.IsActive;
            media.UpdateAt = DateTime.UtcNow;
            media.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> DeleteDestinationMediaAsync(int id, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            var media = await _repository.GetByIdDestinationMediaAsync(id, ct);
            if (media == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            _repository.DestinationMediaRemove(media);
            await _unitOfWork.SaveChangesAsync(ct);
            await _storage.DeleteAsync(media.PublicId, KindOf(media));
            response.Message = AppMessages.RecordDeleted;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> GetByIdDestinationMediaAsync(int id, bool activeOnly, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            var x = await _repository.GetByIdDestinationMediaAsync(id, ct);
            if (x == null || (activeOnly && !x.IsActive))
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            response.Data = new DestinationMediaDto
            {
                Id = x.Id,
                DestinationId = x.DestinationId,
                DestinationName = x.DestinationName,
                MediaType = x.MediaType,
                FilePath = x.FilePath,
                DisplayOrder = x.DisplayOrder,
                IsActive = x.IsActive
            };
            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> GetListDestinationMediaAsync(PaginationRequestDto request, int? destinationId, string? mediaType, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
            {
                response.Message = AppMessages.InvalidPaginationParemeters;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var result = await _repository.GetListDestinationMediaAsync(request, destinationId, mediaType, ct);
            response.Data = result.Items.Select(x => new DestinationMediaDto
            {
                Id = x.Id,
                DestinationId = x.DestinationId,
                DestinationName = x.DestinationName,
                MediaType = x.MediaType,
                FilePath = x.FilePath,
                DisplayOrder = x.DisplayOrder,
                IsActive = x.IsActive
            }).ToList();
            response.Pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);
            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }


        private static FileKind KindOf(DestinationMedia media) => media.MediaType == "Video" ? FileKind.Video : FileKind.Image;

        private static DestinationMediaDto ToDto(DestinationMedia x) => new()
        {
            Id = x.Id,
            DestinationId = x.DestinationId,
            DestinationName = x.DestinationName,
            MediaType = x.MediaType,
            FilePath = x.FilePath,
            DisplayOrder = x.DisplayOrder,
            IsActive = x.IsActive
        };

        private static ApiResponse<object> Fail(string message, ApiStausCode code) => new() { Success = false, StatusCode = (int)code, Message = message };
        #endregion
    }
}
