using Application.Common.SystemMessage;
using Application.Dtos.Common;
using Application.Dtos.Geography;
using Application.Dtos.Property;
using Application.Interface.Repository.Common;
using Application.Interface.Repository.Property;
using Application.Interface.Services.Common;
using Application.Interface.Services.Property;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Master.Geography;
using Domain.Entity.Model.Property;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.Extensions.Msal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastructure.Services.Property
{
    public class PropertiesServices : IPropertiesServices
    {
        private const string MediaFolder = "property-media";
        private const long MaxFileSize = 20 * 1024 * 1024;
        private readonly IPropertiesRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorage _storage;
        public PropertiesServices(IPropertiesRepository repository, IFileStorage storage, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _storage = storage;
        }

        public async Task<ApiResponse<object>> ApprovePropertiesAsync(ApprovePropertyDto dto, CancellationToken ct)
        {
            if (dto == null) return Fail(400, AppMessages.RequestBodyNull);
            if (dto.Id <= 0) return Fail(400, AppMessages.InvalidId);

            var property = await _repository.GetByIdAsync(dto.Id, ct);
            if (property == null || !property.IsActive) return Fail(404, AppMessages.RecordNotFound);

            if (property.ApprovalStatus != ApprovalStatusType.Pending.ToString())
                return Fail(409, AppMessages.PropertyNotPending);

            property.ApprovalStatus = dto.Status.ToString();
            property.PublishedAt = DateTime.UtcNow;
            property.UpdateAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(ct);

            return new ApiResponse<object> { Success = true, StatusCode = (int)ApiStausCode.Ok, Message = AppMessages.PropertyApproved };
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

        public async Task<ApiResponse<object>> CreatePropertiesAsync(CreatePropertyDto dto, string currentUserId, bool isAdmin, CancellationToken ct)
        {
            var response = new ApiResponse<object>();
            if (dto == null)
            {
                response.Message = AppMessages.RequestBodyNull;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }
              

            var ownerId = isAdmin && !string.IsNullOrWhiteSpace(dto.UserId) ? dto.UserId.Trim() : currentUserId;

            var vendor = await _repository.GetVendorByUserIdAsync(ownerId, ct);
            if (vendor == null || !vendor.IsActive)
            {
                response.Message = AppMessages.VendorNotAvailable;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var error = await ValidateAsync(dto, ownerId, 0, ct);
            if (error != null) return error;

            var property = new Properties
            {
                userId = ownerId,
                PropertyCode = "PRP" + Guid.NewGuid().ToString("N")[..10].ToUpperInvariant(),
                ApprovalStatus = ApprovalStatusType.Pending.ToString(),
                IsActive = true,
                CreateAt = DateTime.UtcNow,
                CreateBy = currentUserId
            };
            Map(dto, property);
            property.Slug = MakeSlug(property.PropertyName);

            await _repository.CreateAsync(property, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return Ok(ToDto(property), AppMessages.RecordCreated, 201);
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

        public async Task<ApiResponse<object>> GetByIdPropertiesAsync(int id, string currentUserId, bool isAdmin, CancellationToken ct)
        {
            if (id <= 0) return Fail(400, AppMessages.InvalidId);

            var property = await _repository.GetByIdAsync(id, ct);
            if (property == null || (!isAdmin && property.userId != currentUserId))
                return Fail(404, AppMessages.RecordNotFound);

            return Ok(ToDto(property), AppMessages.RecordFetchSuccess);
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

        public async Task<ApiResponse<object>> GetListPropertiesAsync(PaginationRequestDto dto, string? userId, string? approvalStatus, string? search, string currentUserId, bool isAdmin, CancellationToken ct)
        {
            if (!ValidPage(dto)) return Fail(400, AppMessages.InvalidPaginationParemeters);

            // Vendor sirf apni properties dekh sakta hai
            var ownerId = isAdmin ? userId : currentUserId;
            var result = await _repository.GetListAsync(dto, ownerId, approvalStatus, search, ct);

            var data = new PagedResult<PropertyResponseDto>
            {
                Items = result.Items.Select(ToDto).ToList(),
                TotalRecords = result.TotalRecords
            };
            return Ok(data, AppMessages.RecordFetchSuccess);
        }

        public  Task<ApiResponse<object>> GetPendingPropertiesListAsync(PaginationRequestDto dto, string? userId, string? search, CancellationToken ct)  =>
            GetListPropertiesAsync(dto, userId, ApprovalStatusType.Pending.ToString(), search, string.Empty, true, ct);


        public async Task<ApiResponse<object>> GetVendorWiseListPropertiesAsync(PaginationRequestDto dto, string? approvalStatus, string? search, CancellationToken ct)
        {
            if (!ValidPage(dto)) return Fail(400, AppMessages.InvalidPaginationParemeters);

            var vendors = await _repository.GetVendorsHavingPropertiesAsync(dto, approvalStatus, search, ct);
            var userIds = vendors.Items.Where(v => v.userId != null).Select(v => v.userId!).ToList();
            var properties = await _repository.GetByUserIdsAsync(userIds, dto, approvalStatus, ct);
            var byUser = properties.ToLookup(p => p.userId);

            var groups = vendors.Items.Select(v =>
            {
                var list = byUser[v.userId].Select(ToDto).ToList();
                return new VendorPropertyGroupDto
                {
                    VendorId = v.Id,
                    UserId = v.userId,
                    VendorName = v.VendorName,
                    VendorCode = v.VendorCode,
                    MobileNo = v.MobileNo,
                    Email = v.user?.Email,
                    TotalProperties = list.Count,
                    Properties = list
                };
            }).ToList();

            var data = new PagedResult<VendorPropertyGroupDto> { Items = groups, TotalRecords = vendors.TotalRecords };
            return Ok(data, AppMessages.RecordFetchSuccess);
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

        public async Task<ApiResponse<object>> UpdatePropertiesAsync(UpdatePropertyDto dto, string currentUserId, bool isAdmin, CancellationToken ct)
        {
            if (dto == null) return Fail(400, AppMessages.RequestBodyNull);
            if (dto.Id <= 0) return Fail(400, AppMessages.InvalidId);

            var property = await _repository.GetByIdAsync(dto.Id, ct);
            if (property == null || (!isAdmin && property.userId != currentUserId))
                return Fail(404, AppMessages.RecordNotFound);

            var error = await ValidateAsync(dto, property.userId!, property.Id, ct);
            if (error != null) return error;

            var nameChanged = property.PropertyName != dto.PropertyName.Trim();
            Map(dto, property);
            if (nameChanged) property.Slug = MakeSlug(property.PropertyName);

            // Vendor edit kare to dubara approval
            if (!isAdmin)
            {
                property.ApprovalStatus = ApprovalStatusType.Pending.ToString();
                property.PublishedAt = null;
            }

            await _unitOfWork.SaveChangesAsync(ct);
            return Ok(ToDto(property), AppMessages.RecordUpdated);

        }

        public async Task<ApiResponse<object>> UpdatePropertiesStatusAsync(int id, string currentUserId, bool isAdmin, CancellationToken ct)
        {
            if (id <= 0) return Fail(400, AppMessages.InvalidId);

            var property = await _repository.GetByIdAsync(id, ct);
            if (property == null || (!isAdmin && property.userId != currentUserId))
                return Fail(404, AppMessages.RecordNotFound);

            property.IsActive = !property.IsActive;
            await _unitOfWork.SaveChangesAsync(ct);

            return Ok(ToDto(property), AppMessages.RecordUpdated);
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

        #region Vendor Upload

        public async Task<ApiResponse<object>> UploadPropertyMediaAsync(UploadPropertyMediaDto dto, string userId, bool isAdmin,CancellationToken ct = default)
        {
            if (dto == null)
                return Fail(AppMessages.RequestBodyNull);

            if (dto.PropertyId <= 0)
                return Fail(AppMessages.InvalidPropertyMedia);

            if (dto.File == null || dto.File.Length <= 0)
                return Fail(AppMessages.PropertyMediaFileRequired);

            if (dto.File.Length > MaxFileSize)
                return Fail(AppMessages.PropertyMediaFileSizeExceeded);

            var property = await _repository.GetPropertyMediaAsync(dto.PropertyId, ct);

            if (property == null)
                return NotFound();

            if (!isAdmin && property.userId != userId)
                return Forbidden();

            await using var stream = dto.File.OpenReadStream();

            var kind = await _storage.DetectAsync(stream, ct);

            if (kind is not (FileKind.Image or FileKind.Video))
                return Fail(AppMessages.InvalidPropertyMediaFile);

            stream.Position = 0;

            var stored = await _storage.UploadAsync(stream, MediaFolder,ct);

            try
            {
                var existing = await _repository.GetByPropertyMediaIdAsync(dto.PropertyId, ct);

                var makePrimary = dto.IsPrimary || !existing.Any(x => x.IsPrimary);

                if (makePrimary)
                {
                    foreach (var item in existing)
                    {
                        item.IsPrimary = false;
                        item.UpdateBy = userId;
                        item.UpdateAt = DateTime.UtcNow;
                    }
                }

                var media = new PropertyMedia
                {
                    PropertyId = dto.PropertyId,
                    MediaType = stored.Kind.ToString(),
                    FilePath = stored.Url,
                    PublicId = stored.PublicId,
                    FileType = stored.Kind.ToString(),
                    Caption = Clean(dto.Caption),
                    IsPrimary = makePrimary,
                    DisplayOrder = existing.Count + 1,
                    IsActive = true,
                    CreateBy = userId,
                    CreateAt = DateTime.UtcNow
                };

                await _repository.CreatePropertyMediaAsync(media, ct);

                await _unitOfWork.SaveChangesAsync(ct);

                return Ok(AppMessages.PropertyMediaUploaded,
                    new
                    {
                        media.Id,
                        media.PropertyId,
                        media.FilePath,
                        media.MediaType,
                        media.Caption,
                        media.IsPrimary,
                        media.DisplayOrder
                    });
            }
            catch
            {
                await _storage.DeleteAsync(stored.PublicId, stored.Kind);
                throw;
            }
        }

        #endregion

        #region Update

        public async Task<ApiResponse<object>> UpdatePropertyMediaAsync(UpdatePropertyMediaDto dto, string userId, bool isAdmin, CancellationToken ct = default)
        {
            if (dto == null)
                return Fail(AppMessages.RequestBodyNull);

            if (dto.Id <= 0)
                return Fail(AppMessages.InvalidId);

            var media = await _repository.GetByIdPropertyMediaAsync(dto.Id, ct);

            if (media == null || !media.IsActive)
                return NotFound(AppMessages.PropertyMediaNotFound);

            if (!CanManage(media, userId, isAdmin))
                return Forbidden();

            media.Caption = Clean(dto.Caption);
            media.UpdateAt = DateTime.UtcNow;
            media.UpdateBy = userId;

            await _unitOfWork.SaveChangesAsync(ct);

            return Ok(AppMessages.PropertyMediaUpdated,ToDto(media));
        }

        #endregion

        #region Delete

        public async Task<ApiResponse<object>> DeletePropertyMediaAsync(int id, string userId, bool isAdmin, CancellationToken ct = default)
        {
            if (id <= 0)
                return Fail(AppMessages.InvalidId);

            var media = await _repository.GetByIdPropertyMediaAsync(id, ct);

            if (media == null || !media.IsActive)
                return NotFound(AppMessages.PropertyMediaNotFound);

            if (!CanManage(media, userId, isAdmin))
                return Forbidden();

            media.IsActive = false;
            media.IsPrimary = false;
            media.UpdateAt = DateTime.UtcNow;
            media.UpdateBy = userId;

            await _unitOfWork.SaveChangesAsync(ct);

            if (!string.IsNullOrWhiteSpace(media.PublicId) && Enum.TryParse<FileKind>(media.FileType, out var kind))
            {
                await _storage.DeleteAsync(media.PublicId, kind);
            }

            return Ok(AppMessages.PropertyMediaDeleted);
        }

        #endregion

        #region Primary Media

        public async Task<ApiResponse<object>> UpdatePrimaryPropertyMediaAsync(UpdatePrimaryPropertyMediaDto dto, string userId, bool isAdmin, CancellationToken ct = default)
        {
            if (dto == null)
                return Fail(AppMessages.RequestBodyNull);

            if (dto.Id <= 0 || dto.PropertyId <= 0)
                return Fail(AppMessages.InvalidPropertyMedia);

            var media = await _repository.GetByIdPropertyMediaAsync(dto.Id, ct);

            if (media == null || !media.IsActive || media.PropertyId != dto.PropertyId)
            {
                return NotFound(AppMessages.PropertyMediaNotFound);
            }

            if (!CanManage(media, userId, isAdmin))
                return Forbidden();

            var allMedia = await _repository.GetByPropertyMediaIdAsync(dto.PropertyId, ct);

            foreach (var item in allMedia)
            {
                item.IsPrimary = item.Id == media.Id;
                item.UpdateAt = DateTime.UtcNow;
                item.UpdateBy = userId;
            }

            await _unitOfWork.SaveChangesAsync(ct);

            return Ok(AppMessages.PropertyMediaPrimaryUpdated, ToDto(media));
        }

        #endregion

        #region Display Order

        public async Task<ApiResponse<object>> UpdatePropertyMediaOrderAsync(UpdatePropertyMediaOrderDto dto, string userId, bool isAdmin, CancellationToken ct = default)
        {
            if (dto == null)
                return Fail(AppMessages.RequestBodyNull);

            if (dto.PropertyId <= 0 || dto.Items == null ||dto.Items.Count == 0)
            {
                return Fail(AppMessages.InvalidPropertyMedia);
            }

            var property = await _repository.GetPropertyMediaAsync(dto.PropertyId, ct);

            if (property == null)
                return NotFound();

            if (!isAdmin && property.userId != userId)
                return Forbidden();

            if (dto.Items.Any(x => x.Id <= 0 || x.DisplayOrder < 0))
            {
                return Fail(AppMessages.InvalidPropertyMediaOrder);
            }

            if (dto.Items.Select(x => x.Id).Distinct().Count() != dto.Items.Count)
            {
                return Fail(AppMessages.DuplicatePropertyMediaId);
            }

            var mediaList = await _repository.GetByPropertyMediaIdAsync(dto.PropertyId, ct);

            if (dto.Items.Count != mediaList.Count || dto.Items.Any(x => !mediaList.Any(m => m.Id == x.Id)))
            {
                return Fail(AppMessages.PropertyMediaListMismatch);
            }

            foreach (var item in dto.Items)
            {
                var media = mediaList.First(x => x.Id == item.Id);

                media.DisplayOrder = item.DisplayOrder;
                media.UpdateAt = DateTime.UtcNow;
                media.UpdateBy = userId;
            }

            await _unitOfWork.SaveChangesAsync(ct);

            return Ok(AppMessages.PropertyMediaOrderUpdated);
        }

        #endregion

        #region Customer

        public async Task<ApiResponse<object>> GetPropertyMediaAsync( int propertyId, CancellationToken ct = default)
        {
            if (propertyId <= 0)
                return Fail(AppMessages.InvalidId);

            var property = await _repository.GetPropertyMediaAsync(propertyId, ct);

            if (!IsPropertyPublic(property))
                return NotFound(AppMessages.PropertyNotAvailableForCustomer);

            var media = await _repository.GetByPropertyMediaIdAsync(propertyId, ct);

            return Ok(AppMessages.PropertyMediaFetchSuccess,media.Select(ToDto).ToList());
        }

        public async Task<ApiResponse<object>> GetPrimaryPropertyMediaAsync(
            int propertyId,
            CancellationToken ct = default)
        {
            if (propertyId <= 0)
                return Fail(AppMessages.InvalidId);

            var property = await _repository.GetPropertyMediaAsync(propertyId, ct);

            if (!IsPropertyPublic(property))
                return NotFound(AppMessages.PropertyNotAvailableForCustomer);

            var media = await _repository.GetPrimaryPropertyMediaAsync(propertyId, ct);

            if (media == null)
                return NotFound(AppMessages.PropertyPrimaryMediaNotFound);

            return Ok(AppMessages.PropertyMediaFetchSuccess,ToDto(media));
        }

        #endregion

        #region Admin

        public async Task<ApiResponse<object>> GetListPropertyMediaAsync(CancellationToken ct = default)
        {
            var media = await _repository.GetAllPropertyMediaAsync(ct);

            return Ok(AppMessages.PropertyMediaListFetchSuccess,media.Select(ToDto).ToList());
        }

        #endregion

        #region Common

        private static bool CanManage(PropertyMedia media,string userId,bool isAdmin)
        {
            return isAdmin || media.Property?.userId == userId;
        }

        private static bool IsPropertyPublic(Properties? property)
        {
            return property != null && property.IsActive && string.Equals( property.ApprovalStatus, ApprovalStatusType.Accept.ToString(), StringComparison.OrdinalIgnoreCase) && property.PublishedAt != null;
        }

        private static string? Clean(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static PropertyMediaResponseDto ToDto(PropertyMedia x)
        {
            return new PropertyMediaResponseDto
            {
                Id = x.Id,
                PropertyId = x.PropertyId.Value,
                MediaType = x.MediaType,
                FilePath = x.FilePath,
                Caption = x.Caption,
                IsPrimary = x.IsPrimary,
                DisplayOrder = x.DisplayOrder.Value,
                IsActive = x.IsActive
            };
        }

        private static ApiResponse<object> Ok(string message, object? data = null)
        {
            return new ApiResponse<object>
            {
                Success = true,
                Message = message,
                StatusCode = (int)ApiStausCode.Ok,
                Data = data
            };
        }

        private static ApiResponse<object> Fail(string message)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = message,
                StatusCode = (int)ApiStausCode.BadRequest
            };
        }

        private static ApiResponse<object> NotFound(string? message = null)
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = message ?? AppMessages.RecordNotFound,
                StatusCode = (int)ApiStausCode.NotFound
            };
        }

        private static ApiResponse<object> Forbidden()
        {
            return new ApiResponse<object>
            {
                Success = false,
                Message = AppMessages.Unauthorized,
                StatusCode = (int)ApiStausCode.Forbidden
            };
        }

        #endregion

        #region Helpers
        private async Task<ApiResponse<object>?> ValidateAsync(CreatePropertyDto dto, string ownerId, int excludeId, CancellationToken ct)
        {
            var name = dto.PropertyName?.Trim() ?? string.Empty;
            var address = dto.AddressLine1?.Trim() ?? string.Empty;
            var postal = dto.PostalCode?.Trim() ?? string.Empty;
            var day = TimeSpan.FromDays(1);

            var invalid =
                name.Length is 0 or > 200 ||
                address.Length is 0 or > 255 ||
                dto.AddressLine2?.Trim().Length > 255 ||
                postal.Length is 0 or > 15 ||
                dto.Latitude is < -90 or > 90 ||
                dto.Longitude is < -180 or > 180 ||
                dto.StarRating is < 0 or > 5 ||
                (dto.CheckInTime is { } i && (i < TimeSpan.Zero || i >= day)) ||
                (dto.CheckOutTime is { } o && (o < TimeSpan.Zero || o >= day)) ||
                (!string.IsNullOrWhiteSpace(dto.LocationLink) &&
                    !(Uri.TryCreate(dto.LocationLink.Trim(), UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps));

            if (invalid) return Fail(400, AppMessages.InvalidPropertyData);

            if (!await _repository.PropertyTypeExistsAsync(dto.PropertyTypeId, ct))
                return Fail(400, AppMessages.InvalidPropertyType);

            if (!await _repository.DestinationExistsAsync(dto.DestinationId, ct))
                return Fail(400, AppMessages.InvalidDestination);

            if (await _repository.NameExistsAsync(ownerId, name, dto.DestinationId, excludeId, ct))
                return Fail(409, AppMessages.PropertyAlreadyExists);

            return null;
        }

        private static void Map(CreatePropertyDto dto, Properties p)
        {
            p.PropertyTypeId = dto.PropertyTypeId;
            p.DestinationId = dto.DestinationId;
            p.PropertyName = dto.PropertyName.Trim();
            p.Description = dto.Description?.Trim();
            p.AddressLine1 = dto.AddressLine1.Trim();
            p.AddressLine2 = dto.AddressLine2?.Trim();
            p.PostalCode = dto.PostalCode.Trim();
            p.Latitude = dto.Latitude;
            p.Longitude = dto.Longitude;
            p.CheckInTime = dto.CheckInTime;
            p.CheckOutTime = dto.CheckOutTime;
            p.StarRating = dto.StarRating;
            p.LocationLink = dto.LocationLink?.Trim();
        }

        private static PropertyResponseDto ToDto(Properties p) => new()
        {
            Id = p.Id,
            UserId = p.userId,
            PropertyTypeId = p.PropertyTypeId,
            DestinationId = p.DestinationId,
            PropertyCode = p.PropertyCode,
            PropertyName = p.PropertyName,
            Slug = p.Slug,
            Description = p.Description,
            AddressLine1 = p.AddressLine1,
            AddressLine2 = p.AddressLine2,
            PostalCode = p.PostalCode,
            Latitude = p.Latitude,
            Longitude = p.Longitude,
            CheckInTime = p.CheckInTime,
            CheckOutTime = p.CheckOutTime,
            StarRating = p.StarRating,
            ApprovalStatus = p.ApprovalStatus,
            PublishedAt = p.PublishedAt,
            LocationLink = p.LocationLink,
            IsActive = p.IsActive
        };

        private static string MakeSlug(string name)
        {
            var slug = Regex.Replace(name.ToLowerInvariant(), @"[^\p{L}\p{M}\p{Nd}]+", "-").Trim('-');
            return $"{slug}-{Guid.NewGuid().ToString("N")[..6]}";
        }

        private static bool ValidPage(PaginationRequestDto dto) => dto.Page > 0 && dto.PageSize is > 0 and <= 100;

        private static ApiResponse<object> Ok(object data, string message, int code = 200) =>
            new() { Success = true, StatusCode = code, Message = message, Data = data };

        private static ApiResponse<object> Fail(int code, string message) =>
            new() { Success = false, StatusCode = code, Message = message };
        #endregion
    }
}
