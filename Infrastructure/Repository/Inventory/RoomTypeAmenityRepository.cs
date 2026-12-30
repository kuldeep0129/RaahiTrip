
using Application.Interface.Repository.Inventory;
using Domain.Entity.Model.Inventory;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Inventory
{
    public class RoomTypeAmenityRepository : IRoomTypeAmenityRepository
    {
        private readonly ApplicationDbContext _context;

        public RoomTypeAmenityRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoomTypeAmenity>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await _context.RoomTypeAmenities
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<RoomTypeAmenity?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            return await _context.RoomTypeAmenities
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }

        public async Task<bool> RoomTypeExistsAsync(
            long roomTypeId,
            CancellationToken cancellationToken)
        {
            return await _context.RoomTypes
                .AnyAsync(
                    x => x.Id == roomTypeId && x.IsActive,
                    cancellationToken);
        }

        public async Task AddAsync(
            RoomTypeAmenity entity,
            CancellationToken cancellationToken)
        {
            await _context.RoomTypeAmenities.AddAsync(
                entity,
                cancellationToken);
        }

        public Task DeleteAsync(
            RoomTypeAmenity entity,
            CancellationToken cancellationToken)
        {
            _context.RoomTypeAmenities.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
