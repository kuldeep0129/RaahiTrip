using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Events;
using Application.Interface.Repository.Common;
using Application.Interface.Repository.Events;
using Application.Interface.Services.Events;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Master.Events;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.Events
{
    public class EventZoneServices : IEventZoneServices
    {
        private readonly IEventZoneRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public EventZoneServices(
            IEventZoneRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        // CREATE
        public async Task<ApiResponse<object>> CreateAsync(
            CreateEventZoneDto dto,
            string userId,
            CancellationToken ct = default)
        {
            var error = await ValidateAsync(dto, null, ct);

            if (error != null)
                return error;

            var entity = new EventZone
            {
                CreateBy = userId
            };

            Map(dto, entity);

            await _repository.CreateAsync(entity, ct);

            return await SaveAsync(
                AppMessages.RecordCreated,
                ApiStausCode.Created,
                ct);
        }

        // UPDATE
        public async Task<ApiResponse<object>> UpdateAsync(
            UpdateEventZoneDto dto,
            string userId,
            CancellationToken ct = default)
        {
            var entity = await _repository.GetByIdAsync(dto.Id, ct);

            if (entity == null)
                return Result(
                    AppMessages.RecordNotFound,
                    ApiStausCode.NotFound);

            var error = await ValidateAsync(dto, dto.Id, ct);

            if (error != null)
                return error;

            entity.Event = null;

            Map(dto, entity);
            entity.UpdateBy = userId;

            return await SaveAsync(
                AppMessages.RecordUpdated,
                ApiStausCode.Ok,
                ct);
        }

        // ACTIVE / INACTIVE
        public async Task<ApiResponse<object>> UpdateStatusAsync(
            long id,
            string userId,
            CancellationToken ct = default)
        {
            var entity = await _repository.GetByIdAsync(id, ct);

            if (entity == null)
                return Result(
                    AppMessages.RecordNotFound,
                    ApiStausCode.NotFound);

            // Inactive Event ke Zone ko active nahi kar sakte
            if (!entity.IsActive &&
                !await _repository.EventExistsAsync(entity.EventId, ct))
            {
                return Result(
                    "Please select an active event.",
                    ApiStausCode.BadRequest);
            }

            entity.IsActive = !entity.IsActive;
            entity.UpdateBy = userId;

            return await SaveAsync(
                AppMessages.RecordUpdated,
                ApiStausCode.Ok,
                ct);
        }

        // GET BY ID
        public async Task<ApiResponse<object>> GetByIdAsync(
            long id,
            bool activeOnly,
            CancellationToken ct = default)
        {
            var entity = await _repository.GetByIdAsync(id, ct);

            if (entity == null || (activeOnly && !entity.IsActive))
            {
                return Result(
                    AppMessages.RecordNotFound,
                    ApiStausCode.NotFound);
            }

            var response = Result(
                AppMessages.RecordFetchSuccess,
                ApiStausCode.Ok);

            response.Data = ToDto(entity);

            return response;
        }

        // GET LIST WITH PAGINATION
        public async Task<ApiResponse<object>> GetListAsync(
            PaginationRequestDto request,
            long? eventId,
            string? search,
            CancellationToken ct = default)
        {
            if (request.Page < 1 ||
                request.PageSize < 1 ||
                request.PageSize > 100)
            {
                return Result(
                    AppMessages.InvalidPaginationParemeters,
                    ApiStausCode.BadRequest);
            }

            var result = await _repository.GetListAsync(
                request,
                eventId,
                search,
                ct);

            var response = Result(
                AppMessages.RecordFetchSuccess,
                ApiStausCode.Ok);

            response.Data = result.Items.Select(ToDto).ToList();

            response.Pagination = new PaginationDto(
                request.Page,
                request.PageSize,
                result.TotalRecords);

            return response;
        }

        // VALIDATION
        private async Task<ApiResponse<object>?> ValidateAsync(
            CreateEventZoneDto dto,
            long? id,
            CancellationToken ct)
        {
            var zoneName = dto.ZoneName?.Trim();
            var zoneCode = dto.ZoneCode?.Trim().ToUpperInvariant();

            if (dto.EventId <= 0 ||
                string.IsNullOrWhiteSpace(zoneName) ||
                zoneName.Length > 150 ||
                string.IsNullOrWhiteSpace(zoneCode) ||
                zoneCode.Length > 50 ||
                (dto.Description?.Length > 500))
            {
                return Result(
                    "Please enter valid Event Zone details.",
                    ApiStausCode.BadRequest);
            }

            if (!await _repository.EventExistsAsync(dto.EventId, ct))
            {
                return Result(
                    "Please select a valid active event.",
                    ApiStausCode.BadRequest);
            }

            if (dto.Latitude.HasValue &&
                (dto.Latitude < -90 || dto.Latitude > 90))
            {
                return Result(
                    "Latitude must be between -90 and 90.",
                    ApiStausCode.BadRequest);
            }

            if (dto.Longitude.HasValue &&
                (dto.Longitude < -180 || dto.Longitude > 180))
            {
                return Result(
                    "Longitude must be between -180 and 180.",
                    ApiStausCode.BadRequest);
            }

            if (await _repository.IsZoneCodeExistsAsync(
                dto.EventId,
                zoneCode,
                id,
                ct))
            {
                return Result(
                    "Zone code already exists for this event.",
                    ApiStausCode.BadRequest);
            }

            return null;
        }

        // DTO TO ENTITY
        private static void Map(
            CreateEventZoneDto dto,
            EventZone entity)
        {
            entity.EventId = dto.EventId;
            entity.ZoneName = dto.ZoneName!.Trim();
            entity.ZoneCode = dto.ZoneCode!.Trim().ToUpperInvariant();
            entity.Description = dto.Description?.Trim();
            entity.Latitude = dto.Latitude;
            entity.Longitude = dto.Longitude;
        }

        // ENTITY TO DTO
        private static EventZoneDto ToDto(EventZone entity)
        {
            return new EventZoneDto
            {
                Id = entity.Id,
                EventId = entity.EventId,
                ZoneName = entity.ZoneName,
                ZoneCode = entity.ZoneCode,
                Description = entity.Description,
                Latitude = entity.Latitude,
                Longitude = entity.Longitude,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreateAt
            };
        }

        // SAVE CHANGES
        private async Task<ApiResponse<object>> SaveAsync(
            string message,
            ApiStausCode code,
            CancellationToken ct)
        {
            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException
                { Number: 2601 or 2627 })
            {
                return Result(
                    "Zone code already exists for this event.",
                    ApiStausCode.BadRequest);
            }

            return Result(message, code);
        }

        // COMMON RESPONSE
        private static ApiResponse<object> Result(
            string message,
            ApiStausCode code)
        {
            return new ApiResponse<object>
            {
                Success = (int)code < 400,
                StatusCode = (int)code,
                Message = message
            };
        }
    }
}   