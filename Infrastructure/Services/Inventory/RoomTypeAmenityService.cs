
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;
using Application.Interface.Repository.Inventory;
using Application.Interface.Services.Inventory;
using Domain.Entity.Model.Inventory;

namespace Infrastructure.Services
{
    public class RoomTypeAmenityService : IRoomTypeAmenityService
    {
        private readonly IRoomTypeAmenityRepository _repository;

        public RoomTypeAmenityService(
            IRoomTypeAmenityRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<RoomTypeAmenityDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var data = await _repository.GetAllAsync(cancellationToken);

            return data.Select(x => new RoomTypeAmenityDto
            {
                Id = x.Id,
                RoomTypeId = x.RoomTypeId,
                AmenityId = x.AmenityId,
                CreatedAt = x.CreatedAt
            }).ToList();
        }

        public async Task<RoomTypeAmenityDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var data = await _repository.GetByIdAsync(
                id, cancellationToken);

            if (data == null)
                return null;

            return new RoomTypeAmenityDto
            {
                Id = data.Id,
                RoomTypeId = data.RoomTypeId,
                AmenityId = data.AmenityId,
                CreatedAt = data.CreatedAt
            };
        }

        public async Task<RoomTypeAmenityDto> CreateAsync(
            RoomTypeAmenityRequest request,
            CancellationToken cancellationToken)
        {
            var roomTypeExists = await _repository.RoomTypeExistsAsync(
                request.RoomTypeId, cancellationToken);

            if (!roomTypeExists)
                throw new ArgumentException("Invalid RoomTypeId.");

            var entity = new RoomTypeAmenity
            {
                RoomTypeId = request.RoomTypeId,
                AmenityId = request.AmenityId,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return new RoomTypeAmenityDto
            {
                Id = entity.Id,
                RoomTypeId = entity.RoomTypeId,
                AmenityId = entity.AmenityId,
                CreatedAt = entity.CreatedAt
            };
        }

        public async Task<RoomTypeAmenityDto?> UpdateAsync(
            long id,
            RoomTypeAmenityRequest request,
            CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(
                id, cancellationToken);

            if (entity == null)
                return null;

            var roomTypeExists = await _repository.RoomTypeExistsAsync(
                request.RoomTypeId, cancellationToken);

            if (!roomTypeExists)
                throw new ArgumentException("Invalid RoomTypeId.");

            entity.RoomTypeId = request.RoomTypeId;
            entity.AmenityId = request.AmenityId;

            await _repository.SaveChangesAsync(cancellationToken);

            return new RoomTypeAmenityDto
            {
                Id = entity.Id,
                RoomTypeId = entity.RoomTypeId,
                AmenityId = entity.AmenityId,
                CreatedAt = entity.CreatedAt
            };
        }

        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(
                id, cancellationToken);

            if (entity == null)
                return false;

            await _repository.DeleteAsync(entity, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
