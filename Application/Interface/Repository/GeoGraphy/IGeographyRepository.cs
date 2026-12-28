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
        Task<bool> CountryDuplicateAsync(string code, string name, int excludeId, CancellationToken ct = default);
        Task<PagedResult<Country>> GetListCountryAsync(PaginationRequestDto dto, CancellationToken ct = default);
        #endregion

        #region State
        Task<bool> CountryExistsAsync(int countryId, CancellationToken ct = default);
        Task<bool> StateExistsAsync(int countryId, string code, string name, int excludeId, CancellationToken ct = default);
        Task CreateStateAsync(State dto, CancellationToken ct = default);
        Task<State?> GetByIdStateAsync(int Id, CancellationToken ct = default);
        Task<PagedResult<State>> GetListStateAsync(PaginationRequestDto dto, int? countryId, CancellationToken ct = default);
        #endregion


        #region City
        Task CreateCityAsync(Citys city, CancellationToken ct = default);
        Task<Citys?> GetByIdCityAsync(int id, CancellationToken ct = default);
        Task<PagedResult<Citys>> GetListCityAsync(PaginationRequestDto dto, int? stateId, string? search, CancellationToken ct = default);
        Task<bool> StateExistsAsync(int stateId, CancellationToken ct = default);
        Task<bool> DuplicateCityAsync(int stateId, string code, string name, int excludeId, CancellationToken ct = default);

        #endregion

        #region Destination
        Task CreateDestinationAsync(Destinations destination, CancellationToken ct = default);
        Task<Destinations?> GetByIdDestinationAsync(int id, CancellationToken ct = default);
        Task<PagedResult<Destinations>> GetListDestinationAsync(PaginationRequestDto dto, int? cityId, int? parentId, string? search, CancellationToken ct = default);
        Task<bool> CityExistsDestinationAsync(int cityId, CancellationToken ct = default);
        Task<bool> ValidParentDestinationAsync(int parentId, int currentId, CancellationToken ct = default);
        Task<bool> DuplicateDestinationAsync(int cityId, string name, int excludeId, CancellationToken ct = default);

        #endregion


        #region DestinationMedia 
        Task CreateDestinationMediaAsync(DestinationMedia media, CancellationToken ct = default);
        void DestinationMediaRemove(DestinationMedia media);
        Task<DestinationMedia?> GetByIdDestinationMediaAsync(int id, CancellationToken ct = default);
        Task<Destinations?> GetDestinationAsync(int destinationId, CancellationToken ct = default);
        Task<int> NextOrderDestinationMediaAsync(int destinationId, CancellationToken ct = default);
        Task<PagedResult<DestinationMedia>> GetListDestinationMediaAsync(PaginationRequestDto dto, int? destinationId, string? mediaType, CancellationToken ct = default);

        #endregion

    }
}
