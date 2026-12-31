
using Application.Interface.Repository.Inventory;
using Domain.Entity.Model.Inventory;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Inventory
{
    public class AccommodationTypeRepository
        : IAccommodationTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public AccommodationTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AccommodationType>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await _context.AccommodationTypes
                .AsNoTracking()
                .OrderBy(x => x.TypeName)
                .ToListAsync(cancellationToken);
        }

        public async Task<AccommodationType?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            return await _context.AccommodationTypes
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }

        public async Task<bool> TypeCodeExistsAsync(
            string typeCode,
            long? excludeId,
            CancellationToken cancellationToken)
        {
            return await _context.AccommodationTypes
                .AnyAsync(
                    x => x.TypeCode == typeCode &&
                         (!excludeId.HasValue || x.Id != excludeId.Value),
                    cancellationToken);
        }

        public async Task AddAsync(
            AccommodationType entity,
            CancellationToken cancellationToken)
        {
            await _context.AccommodationTypes.AddAsync(
                entity, cancellationToken);
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
