using Application.Dtos.Common;
using Domain.Entity.Model.Property;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Property
{
    public interface IPropertiesRepository
    {
        #region Properties
        Task CreatePropertiesAsync(PropertyType dto, CancellationToken ct = default);
        Task<PropertyType?> GetByIdPropertiesAsync(int Id, CancellationToken ct = default);
        Task<bool> PropertiesDuplicateAsync(string code, string name, int excludeId, CancellationToken ct = default);
        Task<PagedResult<PropertyType>> GetListPropertiesAsync(PaginationRequestDto dto, CancellationToken ct = default);
        #endregion
    }
}
