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
    public class EventServices : IEventServices
    {
        private readonly IEventRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public EventServices(IEventRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<object>> CreateAsync(CreateEventDto dto, string userId, CancellationToken ct = default)
        {
            var error = await ValidateAsync(dto, null, ct);
            if (error != null) return error;

            var entity = new Event { CreateBy = userId };
            Map(dto, entity);

            await _repository.CreateAsync(entity, ct);
            return await SaveAsync(AppMessages.RecordCreated, ApiStausCode.Created, ct);
        }

        public async Task<ApiResponse<object>> UpdateAsync(UpdateEventDto dto, string userId, CancellationToken ct = default)
        {
            var entity = await _repository.GetByIdAsync(dto.Id, ct);
            if (entity == null) return Result(AppMessages.RecordNotFound, ApiStausCode.NotFound);

            var error = await ValidateAsync(dto, dto.Id, ct);
            if (error != null) return error;

            entity.Destination = null;
            Map(dto, entity);
            entity.EventStatus = dto.IsCancelled ? "Cancelled" : "Upcoming";
            entity.UpdateBy = userId;

            return await SaveAsync(AppMessages.RecordUpdated, ApiStausCode.Ok, ct);
        }

        public async Task<ApiResponse<object>> UpdateStatusAsync(long id, string userId, CancellationToken ct = default)
        {
            var entity = await _repository.GetByIdAsync(id, ct);
            if (entity == null) return Result(AppMessages.RecordNotFound, ApiStausCode.NotFound);

            // Inactive destination par event dobara active nahi hoga
            if (!entity.IsActive && !await _repository.DestinationExistsAsync(entity.DestinationId, ct))
                return Result(AppMessages.InvalidDestination, ApiStausCode.BadRequest);

            entity.IsActive = !entity.IsActive;
            entity.UpdateBy = userId;

            return await SaveAsync(AppMessages.RecordUpdated, ApiStausCode.Ok, ct);
        }

        public async Task<ApiResponse<object>> GetByIdAsync(long id, bool activeOnly, CancellationToken ct = default)
        {
            var entity = await _repository.GetByIdAsync(id, ct);
            if (entity == null || (activeOnly && !entity.IsActive))
                return Result(AppMessages.RecordNotFound, ApiStausCode.NotFound);

            var response = Result(AppMessages.RecordFetchSuccess, ApiStausCode.Ok);
            response.Data = ToDto(entity);
            return response;
        }

        public async Task<ApiResponse<object>> GetListAsync(PaginationRequestDto request, int? destinationId, string? search, CancellationToken ct = default)
        {
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
                return Result(AppMessages.InvalidPaginationParemeters, ApiStausCode.BadRequest);

            var result = await _repository.GetListAsync(request, destinationId, search, ct);

            var response = Result(AppMessages.RecordFetchSuccess, ApiStausCode.Ok);
            response.Data = result.Items.Select(ToDto).ToList();
            response.Pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);
            return response;
        }

        private async Task<ApiResponse<object>?> ValidateAsync(CreateEventDto dto, long? id, CancellationToken ct)
        {
            var name = dto.EventName?.Trim();
            var code = dto.EventCode?.Trim().ToUpperInvariant();

            if (string.IsNullOrEmpty(name) || name.Length > 200 ||
                string.IsNullOrEmpty(code) || code.Length > 50 ||
                dto.StartDate == default || dto.EndDate.Date < dto.StartDate.Date)
                return Result(AppMessages.InvalidEventData, ApiStausCode.BadRequest);

            if (!await _repository.DestinationExistsAsync(dto.DestinationId, ct))
                return Result(AppMessages.InvalidDestination, ApiStausCode.BadRequest);

            if (await _repository.IsEventCodeExistsAsync(code, id, ct))
                return Result(AppMessages.EventCodeAlreadyExists, ApiStausCode.BadRequest);

            return null;
        }

        private async Task<ApiResponse<object>> SaveAsync(string message, ApiStausCode code, CancellationToken ct)
        {
            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                return Result(AppMessages.EventCodeAlreadyExists, ApiStausCode.BadRequest);
            }
            return Result(message, code);
        }

        private static void Map(CreateEventDto dto, Event entity)
        {
            entity.EventName = dto.EventName!.Trim();
            entity.EventCode = dto.EventCode!.Trim().ToUpperInvariant();
            entity.DestinationId = dto.DestinationId;
            entity.StartDate = dto.StartDate.Date;
            entity.EndDate = dto.EndDate.Date;
            entity.Description = dto.Description?.Trim();
        }

        private static EventDto ToDto(Event x)
        {
            var today = DateTime.UtcNow.AddHours(5.5).Date; // IST
            var status = x.EventStatus == "Cancelled" ? "Cancelled"
                : today < x.StartDate ? "Upcoming"
                : today > x.EndDate ? "Completed"
                : "Ongoing";

            return new EventDto
            {
                Id = x.Id,
                EventName = x.EventName,
                EventCode = x.EventCode,
                DestinationId = x.DestinationId,
                DestinationName = x.Destination?.DestinationName,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Description = x.Description,
                EventStatus = status,
                IsActive = x.IsActive
            };
        }

        private static ApiResponse<object> Result(string message, ApiStausCode code) => new()
        {
            Success = (int)code < 400,
            StatusCode = (int)code,
            Message = message
        };
    }
}