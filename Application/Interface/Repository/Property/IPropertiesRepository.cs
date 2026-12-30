using Application.Dtos.Common;
using Domain.Entity.Model.Property;
using Domain.Entity.Model.Vendor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Property
{
    public interface IPropertiesRepository
    {

        #region PropertiesType
        Task CreatePropertiesAsync(PropertyType dto, CancellationToken ct = default);
        Task<PropertyType?> GetByIdPropertiesAsync(int Id, CancellationToken ct = default);
        Task<bool> PropertiesDuplicateAsync(string code, string name, int excludeId, CancellationToken ct = default);
        Task<PagedResult<PropertyType>> GetListPropertiesAsync(PaginationRequestDto dto, CancellationToken ct = default);
        #endregion

        #region Propeties

        Task<Properties?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<Vendors?> GetVendorByUserIdAsync(string userId, CancellationToken ct = default);
        Task<bool> PropertyTypeExistsAsync(int id, CancellationToken ct = default);
        Task<bool> DestinationExistsAsync(int id, CancellationToken ct = default);
        Task<bool> NameExistsAsync(string userId, string name, int destinationId, int excludeId, CancellationToken ct = default);
        Task CreateAsync(Properties property, CancellationToken ct = default);
        Task<PagedResult<Properties>> GetListAsync(PaginationRequestDto dto, string? userId, string? approvalStatus, string? search, CancellationToken ct = default);
        Task<PagedResult<Vendors>> GetVendorsHavingPropertiesAsync(PaginationRequestDto dto, string? approvalStatus, string? search, CancellationToken ct = default);
        Task<List<Properties>> GetByUserIdsAsync(List<string> userIds, PaginationRequestDto dto, string? approvalStatus, CancellationToken ct = default);

        #endregion


        #region Properties Media

        Task<Properties?> GetPropertyMediaAsync(int propertyId,CancellationToken ct = default);
        Task<PropertyMedia?> GetByIdPropertyMediaAsync(int id, CancellationToken ct = default);
        Task<List<PropertyMedia>> GetByPropertyMediaIdAsync(int propertyId, CancellationToken ct = default);
        Task<PropertyMedia?> GetPrimaryPropertyMediaAsync(int propertyId, CancellationToken ct = default);
        Task<List<PropertyMedia>> GetAllPropertyMediaAsync(CancellationToken ct = default);
        Task CreatePropertyMediaAsync(PropertyMedia media, CancellationToken ct = default);
        Task<bool> PropertyMediaExistsAsync(int propertyId, int mediaId, CancellationToken ct = default);

        #endregion
    }
}
