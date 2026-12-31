using Domain.Entity.Model.Property;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Property
{
    public interface IAmenityRepository
    {
        Task<bool> AmenityExistsAsync(string amenityCode);

        Task<bool> AmenityExistsAsync(string amenityCode, int excludeId);

        Task<bool> AmenityNameExistsAsync(string amenityName, int excludeId = 0);

        Task<Amenity?> GetByIdAsync(int id);

        Task<List<Amenity>> GetListAsync(string? search, bool? isActive);

        Task<List<Amenity>> GetActiveAmenitiesAsync();

        Task AddAsync(Amenity amenity);

        Task UpdateAsync(Amenity amenity);

        Task<bool> PropertyExistsAsync(int propertyId);

        Task<bool> IsPropertyOwnedByUserAsync(int propertyId, string userId);

        Task<List<int>> GetInvalidAmenityIdsAsync(List<int> amenityIds);

        Task UpdatePropertyAmenitiesAsync(int propertyId, List<int> amenityIds, string userId);

        Task<List<PropertyAmenity>> GetPropertyAmenitiesAsync(int propertyId);
    }
}
