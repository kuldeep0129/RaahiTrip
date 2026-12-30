using Application.Interface.Repository.Property;
using Domain.Entity.Model.Property;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Property
{
    public class AmenityRepository : IAmenityRepository
    {
        private readonly ApplicationDbContext _context;

        public AmenityRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AmenityExistsAsync(string amenityCode)
        {
            return await _context.Amenities.AnyAsync(x => x.AmenityCode == amenityCode);
        }

        public async Task<bool> AmenityExistsAsync(
            string amenityCode, int excludeId)
        {
            return await _context.Amenities.AnyAsync(x => x.AmenityCode == amenityCode && x.Id != excludeId);
        }

        public async Task<bool> AmenityNameExistsAsync(string amenityName, int excludeId = 0)
        {
            var name = amenityName.Trim().ToLower();

            return await _context.Amenities.AnyAsync(x => x.Id != excludeId && x.AmenityName.ToLower() == name);
        }

        public async Task<Amenity?> GetByIdAsync(int id)
        {
            return await _context.Amenities.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Amenity>> GetListAsync(string? search, bool? isActive)
        {
            var query = _context.Amenities.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var value = search.Trim().ToLower();

                query = query.Where(x => x.AmenityName.ToLower().Contains(value) || x.AmenityCode.ToLower().Contains(value) || x.Category.ToLower().Contains(value));
            }

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            return await query.OrderBy(x => x.Category).ThenBy(x => x.AmenityName).ToListAsync();
        }

        public async Task<List<Amenity>> GetActiveAmenitiesAsync()
        {
            return await _context.Amenities.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.Category).ThenBy(x => x.AmenityName).ToListAsync();
        }

        public async Task AddAsync(Amenity amenity)
        {
            await _context.Amenities.AddAsync(amenity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Amenity amenity)
        {
            _context.Amenities.Update(amenity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> PropertyExistsAsync(int propertyId)
        {
            return await _context.Properties.AnyAsync(x => x.Id == propertyId && x.IsActive);
        }

        public async Task<bool> IsPropertyOwnedByUserAsync(int propertyId, string userId)
        {
            return await _context.Properties.AnyAsync(x => x.Id == propertyId && x.userId == userId && x.IsActive);
        }

        public async Task<List<int>> GetInvalidAmenityIdsAsync(List<int> amenityIds)
        {
            var validIds = await _context.Amenities.Where(x => amenityIds.Contains(x.Id) && x.IsActive).Select(x => x.Id).ToListAsync();
            return amenityIds.Except(validIds).ToList();
        }

        public async Task UpdatePropertyAmenitiesAsync(int propertyId, List<int> amenityIds, string userId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var existing = await _context.PropertyAmenities.Where(x => x.PropertyId == propertyId).ToListAsync();

            _context.PropertyAmenities.RemoveRange(existing);

            if (amenityIds.Count > 0)
            {
                var mappings = amenityIds.Select(id => new PropertyAmenity
                {
                    PropertyId = propertyId,
                    AmenityId = id,
                    CreateBy = userId,
                    CreateAt = DateTime.UtcNow,
                    IsActive = true
                }).ToList();

                await _context.PropertyAmenities.AddRangeAsync(mappings);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        public async Task<List<PropertyAmenity>> GetPropertyAmenitiesAsync(int propertyId)
        {
            return await _context.PropertyAmenities.AsNoTracking().Where(x => x.PropertyId == propertyId && x.IsActive && x.Amenity.IsActive).Include(x => x.Amenity).OrderBy(x => x.Amenity.Category).ThenBy(x => x.Amenity.AmenityName).ToListAsync();
        }
    }
}
