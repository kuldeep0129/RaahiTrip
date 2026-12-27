using Application.Dtos.Common;
using Application.Dtos.Geography;
using Domain.Entity.Model.Master.Geography;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.GeoGraphy
{
    public interface IGeographyRepository
    {
        #region Country
        Task CreateCountryAsync(Country dto, CancellationToken ct = default);
        Task<Country?> GetByIdCountryAsync(int Id, CancellationToken ct = default);
        Task<PagedResult<Country>> GetListCountryAsync(PaginationRequestDto dto, CancellationToken ct = default);
        #endregion
    }
}
