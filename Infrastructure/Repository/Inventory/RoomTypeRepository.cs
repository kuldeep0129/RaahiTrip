
using Application.Interface.Repository.Inventory;
using Domain.Entity.Model.Inventory;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Inventory
{
    public class RoomTypeRepository : IRoomTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public RoomTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoomType>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await _context.RoomTypes
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.RoomTypeName)
                .ToListAsync(cancellationToken);
        }

        public async Task<RoomType?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            return await _context.RoomTypes
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }

        //public async Task<bool> PropertyExistsAsync(
        //    long propertyId,
        //    CancellationToken cancellationToken)
        //{
        //    return await _context.Properties
        //        .AnyAsync(
        //            x => x.Id == propertyId && x.IsActive,
        //            cancellationToken);
        //}

        public async Task<bool> AccommodationTypeExistsAsync(
            long accommodationTypeId,
            CancellationToken cancellationToken)
        {
            return await _context.AccommodationTypes
                .AnyAsync(
                    x => x.Id == accommodationTypeId && x.IsActive,
                    cancellationToken);
        }

        public async Task AddAsync(
            RoomType entity,
            CancellationToken cancellationToken)
        {
            await _context.RoomTypes.AddAsync(
                entity,
                cancellationToken);
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
