using Application.Common.Model;
using Application.Common.SystemMessage;
using Application.Dtos.Auth;
using Application.Dtos.Common;
using Application.Dtos.Profile;
using Application.Interface.Repository.Common;
using Application.Interface.Repository.Profile;
using Application.Interface.Services;
using Application.Interface.Services.Porfile;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.User;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastructure.Services.Profile
{
    public class ProfileUserServices : IProfileUserServices
    {
        private const int MaxActiveAddresses = 5;
        private const string NamePattern = CompleteRegistrationPropertyOwnerRequest.NamePattern;

        private readonly IProfileUserRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokens;

        public ProfileUserServices(IProfileUserRepository repository, IUnitOfWork unitOfWork, ITokenService tokens)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _tokens = tokens;
        }

        #region UserDetails
        public async Task<ApiResponse<object>> UpdateUserDetailsAsync(UpdateUserDetailsDto dto, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default)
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

            var firstName = dto.FirstName?.Trim();
            var lastName = Clean(dto.LastName) ?? string.Empty; 
            var displayName = Clean(dto.DisplayName) ?? $"{firstName} {lastName}".Trim();
            var imageUrl = Clean(dto.ProfileImageUrl);
            var language = Clean(dto.PreferredLanguage) ?? "en";
            var countryCode = Clean(dto.CountryCode)?.ToUpperInvariant();
            if (string.IsNullOrEmpty(firstName) || firstName.Length > 100 || !Regex.IsMatch(firstName, NamePattern)
                || lastName.Length > 100 || (lastName.Length > 0 && !Regex.IsMatch(lastName, NamePattern))
                || displayName.Length > 200 || imageUrl?.Length > 2048
                || !Regex.IsMatch(language, @"^[a-z]{2}(-[A-Za-z]{2})?\z")
                || (countryCode != null && !Regex.IsMatch(countryCode, @"^[A-Z]{2}\z"))
                || (dto.Gender.HasValue && !Enum.IsDefined(dto.Gender.Value)))
            {
                response.Message = AppMessages.InvalidUserDetailsData;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (dto.DateOfBirth > today || dto.DateOfBirth < today.AddYears(-120))
            {
                response.Message = AppMessages.InvalidDateOfBirth;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (imageUrl != null && !(Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps))
            {
                response.Message = AppMessages.InvalidProfileImageUrl;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var details = dto.Id.HasValue
                ? await _repository.GetByIdUserDetailsAsync(dto.Id.Value, ct)
                : await _repository.GetByUserIdUserDetailsAsync(userId, ct);

            if (details == null && dto.Id.HasValue)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            if (details != null && !await CanManageAsync(details.UserId, userId, isAdmin, isSuperAdmin, ct))
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            var isNew = details == null;
            details ??= new UserDetails { UserId = userId, IsActive = true };

            details.FirstName = firstName;
            details.LastName = lastName;
            details.DisplayName = displayName;
            details.DateOfBirth = dto.DateOfBirth;
            details.Gender = dto.Gender ?? Gender.NotSpecified;
            details.ProfileImageUrl = imageUrl ?? details.ProfileImageUrl;
            details.PreferredLanguage = language;
            details.CountryCode = countryCode;

            if (isNew)
            {
                details.CreateAt = DateTime.UtcNow;
                details.CreateBy = userId;
            }
            else
            {
                details.UpdateAt = DateTime.UtcNow;
                details.UpdateBy = userId;
            }

            try
            {
                if (isNew)
                    await _repository.CreateUserDetailsAsync(details, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                response.Message = AppMessages.UserDetailsAlreadyExists;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateStatusUserDetailsAsync(int id, string userId, bool isSuperAdmin, ClientInfo client, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var details = await _repository.GetByIdUserDetailsAsync(id, ct);
            if (details?.UserId == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            if (details.UserId == userId)
            {
                response.Message = AppMessages.CannotChangeOwnStatus;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (!await CanManageAsync(details.UserId, userId, true, isSuperAdmin, ct))
            {
                response.Message = AppMessages.Unauthorized;
                response.StatusCode = (int)ApiStausCode.Forbidden;
                response.Success = false;
                return response;
            }

            var user = await _repository.GetUserAsync(details.UserId, ct);
            if (user == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            user.IsActive = !user.IsActive;
            details.IsActive = user.IsActive;
            details.UpdateAt = DateTime.UtcNow;
            details.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            if (!user.IsActive)
                await _tokens.RevokeAllForUserAsync(user.Id, RevokeReasons.UserDisabled, client, ct);

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> GetByIdUserDetailsAsync(int id, string userId, bool isAdmin, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var res = await _repository.GetByIdUserDetailsAsync(id, ct);
            if (res == null || (res.UserId != userId && !isAdmin))
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = ToDto(res);
            return response;
        }

        public async Task<ApiResponse<object>> GetMyUserDetailsAsync(string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            var res = await _repository.GetByUserIdUserDetailsAsync(userId, ct);
            if (res == null)
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = ToDto(res);
            return response;
        }

        public async Task<ApiResponse<object>> GetListUserDetailsAsync(PaginationRequestDto request, string? search, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
            {
                response.Message = AppMessages.InvalidPaginationParemeters;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var result = await _repository.GetListUserDetailsAsync(request, search, ct);

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = result.Items.Select(ToDto).ToList();
            response.Pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);
            return response;
        }
        #endregion

        #region UserAddress
        public async Task<ApiResponse<object>> CreateUserAddressAsync(CreateUserAddressDto dto, string userId, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (dto == null)
            {
                response.Message = AppMessages.RequestBodyNull;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var line1 = dto.AddressLine1?.Trim();
            var line2 = Clean(dto.AddressLine2);
            if (string.IsNullOrEmpty(line1) || line1.Length > 255 || line2?.Length > 255)
            {
                response.Message = AppMessages.InvalidAddressData;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (!await _repository.IsValidLocationAsync(dto.CountryId, dto.StateId, dto.CityId, ct))
            {
                response.Message = AppMessages.InvalidLocation;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (await _repository.CountActiveUserAddressAsync(userId, ct) >= MaxActiveAddresses)
            {
                response.Message = AppMessages.AddressLimitReached;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var address = await _repository.GetBlankUserAddressAsync(userId, ct);
            var isNew = address == null;
            address ??= new UserAddresses { UserId = userId, CreateAt = DateTime.UtcNow, CreateBy = userId };

            address.AddressLine1 = line1;
            address.AddressLine2 = line2;
            address.CountryId = dto.CountryId;
            address.StateId = dto.StateId;
            address.CityId = dto.CityId;
            address.IsActive = true;

            if (isNew)
            {
                await _repository.CreateUserAddressAsync(address, ct);
            }
            else
            {
                address.UpdateAt = DateTime.UtcNow;
                address.UpdateBy = userId;
            }

            await _unitOfWork.SaveChangesAsync(ct);

            response.Message = AppMessages.RecordCreated;
            response.StatusCode = (int)ApiStausCode.Created;
            response.Success = true;
            response.Data = new { address.Id };
            return response;
        }

        public async Task<ApiResponse<object>> UpdateUserAddressAsync(UpdateUserAddressDto dto, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default)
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

            var address = await _repository.GetByIdUserAddressAsync(dto.Id, ct);
            if (address == null || !await CanManageAsync(address.UserId, userId, isAdmin, isSuperAdmin, ct))
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            var line1 = dto.AddressLine1?.Trim();
            var line2 = Clean(dto.AddressLine2);
            if (string.IsNullOrEmpty(line1) || line1.Length > 255 || line2?.Length > 255)
            {
                response.Message = AppMessages.InvalidAddressData;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            if (!await _repository.IsValidLocationAsync(dto.CountryId, dto.StateId, dto.CityId, ct))
            {
                response.Message = AppMessages.InvalidLocation;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            address.AddressLine1 = line1;
            address.AddressLine2 = line2;
            address.CountryId = dto.CountryId;
            address.StateId = dto.StateId;
            address.CityId = dto.CityId;
            address.UpdateAt = DateTime.UtcNow;
            address.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> UpdateStatusUserAddressAsync(int id, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var address = await _repository.GetByIdUserAddressAsync(id, ct);
            if (address?.UserId == null || !await CanManageAsync(address.UserId, userId, isAdmin, isSuperAdmin, ct))
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            if (!address.IsActive && await _repository.CountActiveUserAddressAsync(address.UserId, ct) >= MaxActiveAddresses)
            {
                response.Message = AppMessages.AddressLimitReached;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            address.IsActive = !address.IsActive;
            address.UpdateAt = DateTime.UtcNow;
            address.UpdateBy = userId;
            await _unitOfWork.SaveChangesAsync(ct);

            response.Message = AppMessages.RecordUpdated;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            return response;
        }

        public async Task<ApiResponse<object>> GetByIdUserAddressAsync(int id, string userId, bool isAdmin, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (id <= 0)
            {
                response.Message = AppMessages.InvalidId;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            var res = await _repository.GetByIdUserAddressAsync(id, ct);
            if (res == null || (res.UserId != userId && !isAdmin))
            {
                response.Message = AppMessages.RecordNotFound;
                response.StatusCode = (int)ApiStausCode.NotFound;
                response.Success = false;
                return response;
            }

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = ToDto(res);
            return response;
        }

        public async Task<ApiResponse<object>> GetListUserAddressAsync(PaginationRequestDto request, string? ownerId, string userId, bool isAdmin, CancellationToken ct = default)
        {
            var response = new ApiResponse<object>();
            if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
            {
                response.Message = AppMessages.InvalidPaginationParemeters;
                response.StatusCode = (int)ApiStausCode.BadRequest;
                response.Success = false;
                return response;
            }

            // Normal user hamesha sirf apne addresses dekhta hai
            var owner = isAdmin ? ownerId : userId;
            var result = await _repository.GetListUserAddressAsync(request, owner, ct);

            response.Message = AppMessages.RecordFetchSuccess;
            response.StatusCode = (int)ApiStausCode.Ok;
            response.Success = true;
            response.Data = result.Items.Select(ToDto).ToList();
            response.Pagination = new PaginationDto(request.Page, request.PageSize, result.TotalRecords);
            return response;
        }
        #endregion

        #region Common
        // Owner khud, ya Admin. Admin/SuperAdmin accounts ko sirf SuperAdmin badal sakta hai.
        private async Task<bool> CanManageAsync(string? ownerId, string userId, bool isAdmin, bool isSuperAdmin, CancellationToken ct)
        {
            if (ownerId == null) return false;
            if (ownerId == userId || isSuperAdmin) return true;
            return isAdmin && !await _repository.IsAdminAccountAsync(ownerId, ct);
        }

        private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static UserDetailsDto ToDto(UserDetails x) => new()
        {
            Id = x.Id,
            UserId = x.UserId,
            Email = x.User?.Email,
            PhoneNumber = x.User?.PhoneNumber,
            FirstName = x.FirstName,
            LastName = x.LastName,
            DisplayName = x.DisplayName,
            DateOfBirth = x.DateOfBirth,
            Gender = x.Gender,
            ProfileImageUrl = x.ProfileImageUrl,
            PreferredLanguage = x.PreferredLanguage,
            CountryCode = x.CountryCode,
            IsActive = x.IsActive
        };

        private static UserAddressDto ToDto(UserAddresses x) => new()
        {
            Id = x.Id,
            UserId = x.UserId,
            AddressLine1 = x.AddressLine1,
            AddressLine2 = x.AddressLine2,
            CountryId = x.CountryId,
            CountryName = x.Country?.CountryName,
            StateId = x.StateId,
            StateName = x.State?.StateName,
            CityId = x.CityId,
            CityName = x.City?.CityName,
            IsActive = x.IsActive
        };
        #endregion
    }
}
