
using System.Text.Json;
using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Events;
using Application.Interface.Repository.Common;
using Application.Interface.Repository.Events;
using Application.Interface.Services.Events;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Master.Events;

namespace Infrastructure.Services.Events
{
    public class EventDateRuleServices : IEventDateRuleServices
    {
        private readonly IEventDateRuleRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public EventDateRuleServices(
            IEventDateRuleRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        private static ApiResponse<object> Result(
            string message,
            ApiStausCode code,
            object? data = null)
        {
            return new ApiResponse<object>
            {
                Success = (int)code < 400,
                StatusCode = (int)code,
                Message = message,
                Data = data
            };
        }

        // COMMON VALIDATION
        private static string? ValidateRule(
            string ruleName,
            DateTime startDate,
            DateTime endDate,
            string ruleType,
            string ruleValue)
        {
            if (string.IsNullOrWhiteSpace(ruleName))
                return "RuleName is required";

            if (ruleName.Trim().Length > 150)
                return "RuleName cannot exceed 150 characters";

            if (startDate.Date > endDate.Date)
                return "StartDate cannot be greater than EndDate";

            if (string.IsNullOrWhiteSpace(ruleType))
                return "RuleType is required";

            if (ruleType.Trim().Length > 50)
                return "RuleType cannot exceed 50 characters";

            if (string.IsNullOrWhiteSpace(ruleValue))
                return "RuleValue is required";

            try
            {
                using JsonDocument document =
                    JsonDocument.Parse(ruleValue);

                if (document.RootElement.ValueKind !=
                    JsonValueKind.Object)
                {
                    return "RuleValue must be a valid JSON object";
                }
            }
            catch (JsonException)
            {
                return "RuleValue contains invalid JSON";
            }

            return null;
        }

        // CREATE
        public async Task<ApiResponse<object>> CreateAsync(
            CreateEventDateRuleDto dto,
            string userId,
            CancellationToken ct = default)
        {
            try
            {
                string? error = ValidateRule(
                    dto.RuleName,
                    dto.StartDate,
                    dto.EndDate,
                    dto.RuleType,
                    dto.RuleValue);

                if (error != null)
                    return Result(error, ApiStausCode.BadRequest);

                if (dto.EventId <= 0)
                    return Result("Invalid EventId",
                        ApiStausCode.BadRequest);

                bool eventExists =
                    await _repository.EventExistsAsync(dto.EventId, ct);

                if (!eventExists)
                    return Result("Event not found",
                        ApiStausCode.NotFound);

                var entity = new EventDateRule
                {
                    EventId = dto.EventId,
                    RuleName = dto.RuleName.Trim(),
                    StartDate = dto.StartDate.Date,
                    EndDate = dto.EndDate.Date,
                    RuleType = dto.RuleType.Trim(),
                    RuleValue = dto.RuleValue,
                    Priority = dto.Priority,
                    CreatedAt = DateTime.UtcNow
                };

                await _repository.CreateAsync(entity, ct);
                await _unitOfWork.SaveChangesAsync(ct);

                return Result(
                    AppMessages.RecordCreated,
                    ApiStausCode.Created,
                    new { entity.Id });
            }
            catch (Exception)
            {
                return Result("Something went wrong",
                    ApiStausCode.BadRequest);
            }
        }

        // UPDATE
        public async Task<ApiResponse<object>> UpdateAsync(
            UpdateEventDateRuleDto dto,
            string userId,
            CancellationToken ct = default)
        {
            try
            {
                var entity =
                    await _repository.GetByIdAsync(dto.Id, ct);

                if (entity == null)
                    return Result(
                        AppMessages.RecordNotFound,
                        ApiStausCode.NotFound);

                string? error = ValidateRule(
                    dto.RuleName,
                    dto.StartDate,
                    dto.EndDate,
                    dto.RuleType,
                    dto.RuleValue);

                if (error != null)
                    return Result(error, ApiStausCode.BadRequest);

                if (dto.EventId <= 0)
                    return Result("Invalid EventId",
                        ApiStausCode.BadRequest);

                bool eventExists =
                    await _repository.EventExistsAsync(dto.EventId, ct);

                if (!eventExists)
                    return Result("Event not found",
                        ApiStausCode.NotFound);

                entity.EventId = dto.EventId;
                entity.RuleName = dto.RuleName.Trim();
                entity.StartDate = dto.StartDate.Date;
                entity.EndDate = dto.EndDate.Date;
                entity.RuleType = dto.RuleType.Trim();
                entity.RuleValue = dto.RuleValue;
                entity.Priority = dto.Priority;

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
                var entity =
                    await _repository.GetByIdAsync(id, ct);

                if (entity == null)
                    return Result(
                        AppMessages.RecordNotFound,
                        ApiStausCode.NotFound);

                var response = new EventDateRuleDto
                {
                    Id = entity.Id,
                    EventId = entity.EventId,
                    RuleName = entity.RuleName,
                    StartDate = entity.StartDate,
                    EndDate = entity.EndDate,
                    RuleType = entity.RuleType,
                    RuleValue = entity.RuleValue,
                    Priority = entity.Priority,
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
            long? eventId,
            string? ruleType,
            CancellationToken ct = default)
        {
            try
            {
                if (request.Page <= 0 || request.PageSize <= 0)
                    return Result(
                        AppMessages.InvalidPaginationParemeters,
                        ApiStausCode.BadRequest);

                var result = await _repository.GetListAsync(
                    request,
                    eventId,
                    ruleType?.Trim(),
                    ct);

                var items = result.Items.Select(x =>
                    new EventDateRuleDto
                    {
                        Id = x.Id,
                        EventId = x.EventId,
                        RuleName = x.RuleName,
                        StartDate = x.StartDate,
                        EndDate = x.EndDate,
                        RuleType = x.RuleType,
                        RuleValue = x.RuleValue,
                        Priority = x.Priority,
                        CreatedAt = x.CreatedAt
                    }).ToList();

                var pagination = new PaginationDto(
                    request.Page,
                    request.PageSize,
                    result.TotalRecords);

                return Result(
                    AppMessages.RecordFetchSuccess,
                    ApiStausCode.Ok,
                    new
                    {
                        Items = items,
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
