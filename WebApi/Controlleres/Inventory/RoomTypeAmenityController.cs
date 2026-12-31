
using Application.Features.Request.Inventory;
using Application.Interface.Services.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypeAmenityController : ControllerBase
    {
        private readonly IRoomTypeAmenityService _service;

        public RoomTypeAmenityController(
            IRoomTypeAmenityService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(
                id, cancellationToken);

            if (result == null)
                return NotFound("RoomTypeAmenity not found.");

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] RoomTypeAmenityRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.CreateAsync(
                    request, cancellationToken);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] RoomTypeAmenityRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateAsync(
                    id, request, cancellationToken);

                if (result == null)
                    return NotFound("RoomTypeAmenity not found.");

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(
                id, cancellationToken);

            if (!result)
                return NotFound("RoomTypeAmenity not found.");

            return Ok("RoomTypeAmenity deleted successfully.");
        }
    }
}
