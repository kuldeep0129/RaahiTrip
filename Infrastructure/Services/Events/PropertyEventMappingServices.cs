
using Application.Dtos.Common;
using Application.Dtos.Events;
using Application.Interface.Repository.Common;
using Application.Interface.Repository.Events;
using Application.Interface.Services.Events;
using Application.Common.SystemMessage;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Master.Events;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.Events
{
    public class PropertyEventMappingServices
        : IPropertyEventMappingServices
    {
        private readonly IPropertyEventMappingRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public PropertyEventMappingServices(
            IPropertyEventMappingRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        private static ApiResponse<object> Result(
            string message, ApiStausCode code, object? data = null)
        {
            return new ApiResponse<object>
            {
                Success = (int)code < 400,
                StatusCode = (int)code,
                Message = message,
                Data = data
            };
        }

        // CREATE
        public async Task<ApiResponse<object>> CreateAsync(
            CreatePropertyEventMappingDto dto,
            string userId,
            CancellationToken ct = default)
        {
            try
            {
                if (dto.PropertyId <= 0 || dto.EventZoneId <= 0)
                    return Result("Invalid PropertyId or EventZoneId",
                        ApiStausCode.BadRequest);

                if (dto.DistanceFromEvent < 0 ||
                    dto.DistanceFromEvent > 99999999.99m)
                    return Result("Invalid distance value",
                        ApiStausCode.BadRequest);

                string unit = (dto.DistanceUnit ?? "KM")
                    .Trim().ToUpperInvariant();

                if (unit != "KM" && unit != "M")
                    return Result("DistanceUnit must be KM or M",
                        ApiStausCode.BadRequest);

                bool zoneExists =
                    await _repository.EventZoneExistsAsync(
                        dto.EventZoneId, ct);

                if (!zoneExists)
                    return Result("Event zone not found or inactive",
                        ApiStausCode.NotFound);

                bool alreadyExists =
                    await _repository.IsMappingExistsAsync(
                        dto.PropertyId, dto.EventZoneId, null, ct);

                if (alreadyExists)
                    return Result("This property is already mapped with this event zone",
                        ApiStausCode.BadRequest);

                var entity = new PropertyEventMapping
                {
                    PropertyId = dto.PropertyId,
                    EventZoneId = dto.EventZoneId,
                    DistanceFromEvent = dto.DistanceFromEvent,
                    DistanceUnit = unit,
                    EventApprovalStatus = "Pending",
                    CreatedAt = DateTime.UtcNow
                };

                await _repository.CreateAsync(entity, ct);
                await _unitOfWork.SaveChangesAsync(ct);

                return Result(
                    AppMessages.RecordCreated,
                    ApiStausCode.Created,
                    new { entity.Id });
            }
            catch (DbUpdateException)
            {
                return Result("Unable to create property event mapping",
                    ApiStausCode.BadRequest);
            }
            catch (Exception)
            {
                return Result("Something went wrong",
                    ApiStausCode.BadRequest);
            }
        }

        // UPDATE
        public async Task<ApiResponse<object>> UpdateAsync(
            UpdatePropertyEventMappingDto dto,
            string userId,
            CancellationToken ct = default)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(dto.Id, ct);

                if (entity == null)
                    return Result(AppMessages.RecordNotFound,
                        ApiStausCode.NotFound);

                if (dto.PropertyId <= 0 || dto.EventZoneId <= 0)
                    return Result("Invalid PropertyId or EventZoneId",
                        ApiStausCode.BadRequest);

                if (dto.DistanceFromEvent < 0 ||
                    dto.DistanceFromEvent > 99999999.99m)
                    return Result("Invalid distance value",
                        ApiStausCode.BadRequest);

                string unit = (dto.DistanceUnit ?? "KM")
                    .Trim().ToUpperInvariant();

                if (unit != "KM" && unit != "M")
                    return Result("DistanceUnit must be KM or M",
                        ApiStausCode.BadRequest);

                bool zoneExists =
                    await _repository.EventZoneExistsAsync(
                        dto.EventZoneId, ct);

                if (!zoneExists)
                    return Result("Event zone not found or inactive",
                        ApiStausCode.NotFound);

                bool alreadyExists =
                    await _repository.IsMappingExistsAsync(
                        dto.PropertyId, dto.EventZoneId, dto.Id, ct);

                if (alreadyExists)
                    return Result("This property is already mapped with this event zone",
                        ApiStausCode.BadRequest);

                entity.PropertyId = dto.PropertyId;
                entity.EventZoneId = dto.EventZoneId;
                entity.DistanceFromEvent = dto.DistanceFromEvent;
                entity.DistanceUnit = unit;

                // Updated mapping requires fresh approval.
                entity.EventApprovalStatus = "Pending";

                await _unitOfWork.SaveChangesAsync(ct);

                return Result(
                    AppMessages.RecordUpdated,
                    ApiStausCode.Ok);
            }
            catch (DbUpdateException)
            {
                return Result("Unable to update property event mapping",
                    ApiStausCode.BadRequest);
            }
            catch (Exception)
            {
                return Result("Something went wrong",
                    ApiStausCode.BadRequest);
            }
        }

        // UPDATE APPROVAL STATUS
        public async Task<ApiResponse<object>> UpdateApprovalStatusAsync(
            UpdateEventApprovalDto dto,
            string userId,
            CancellationToken ct = default)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(dto.Id, ct);

                if (entity == null)
                    return Result(AppMessages.RecordNotFound,
                        ApiStausCode.NotFound);

                string status = (dto.EventApprovalStatus ?? "")
                    .Trim();

                if (status != "Pending" &&
                    status != "Approved" &&
                    status != "Rejected")
                {
                    return Result(
                        "Status must be Pending, Approved or Rejected",
                        ApiStausCode.BadRequest);
                }

                entity.EventApprovalStatus = status;

                await _unitOfWork.SaveChangesAsync(ct);

                return Result(
                    AppMessages.RecordUpdated,
                    ApiStausCode.Ok);
            }
            catch (Exception)
            {
                return Result("Something went wrong",
                    ApiStausCode.BadRequest);
            }
        }

        // GET BY ID
        public async Task<ApiResponse<object>> GetByIdAsync(
            long id,
            CancellationToken ct = default)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id, ct);

                if (entity == null)
                    return Result(AppMessages.RecordNotFound,
                        ApiStausCode.NotFound);

                var response = new PropertyEventMappingDto
                {
                    Id = entity.Id,
                    PropertyId = entity.PropertyId,
                    EventZoneId = entity.EventZoneId,
                    DistanceFromEvent = entity.DistanceFromEvent,
                    DistanceUnit = entity.DistanceUnit,
                    EventApprovalStatus = entity.EventApprovalStatus,
                    CreatedAt = entity.CreatedAt
                };

                return Result(
                    AppMessages.RecordFetchSuccess,
                    ApiStausCode.Ok,
                    response);
            }
            catch (Exception)
            {
                return Result("Something went wrong",
                    ApiStausCode.BadRequest);
            }
        }

        // GET LIST
        public async Task<ApiResponse<object>> GetListAsync(
            PaginationRequestDto request,
            long? propertyId,
            long? eventZoneId,
            string? approvalStatus,
            CancellationToken ct = default)
        {
            try
            {
                if (request.Page <= 0 || request.PageSize <= 0)
                    return Result(
                        AppMessages.InvalidPaginationParemeters,
                        ApiStausCode.BadRequest);

                if (!string.IsNullOrWhiteSpace(approvalStatus))
                {
                    approvalStatus = approvalStatus.Trim();

                    if (approvalStatus != "Pending" &&
                        approvalStatus != "Approved" &&
                        approvalStatus != "Rejected")
                    {
                        return Result(
                            "Invalid approval status",
                            ApiStausCode.BadRequest);
                    }
                }

                var result = await _repository.GetListAsync(
                    request,
                    propertyId,
                    eventZoneId,
                    approvalStatus,
                    ct);

                var pagination = new PaginationDto(
                    request.Page,
                    request.PageSize,
                    result.TotalRecords);

                return Result(
                    AppMessages.RecordFetchSuccess,
                    ApiStausCode.Ok,
                    new
                    {
                        Items = result.Items.Select(x =>
                            new PropertyEventMappingDto
                            {
                                Id = x.Id,
                                PropertyId = x.PropertyId,
                                EventZoneId = x.EventZoneId,
                                DistanceFromEvent = x.DistanceFromEvent,
                                DistanceUnit = x.DistanceUnit,
                                EventApprovalStatus = x.EventApprovalStatus,
                                CreatedAt = x.CreatedAt
                            }),
                        Pagination = pagination
                    });
            }
            catch (Exception)
            {
                return Result("Something went wrong",
                    ApiStausCode.BadRequest);
            }
        }
    }
}
