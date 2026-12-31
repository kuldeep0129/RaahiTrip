
using Application.Features.Request.Inventory;
using Application.Interface.Services.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryUnitController : ControllerBase
    {
        private readonly IInventoryUnitService _service;

        public InventoryUnitController(
            IInventoryUnitService service)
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
                return NotFound("InventoryUnit not found.");

            return Ok(result);
        }

        [HttpGet("room-type/{roomTypeId:long}")]
        public async Task<IActionResult> GetByRoomTypeId(
            long roomTypeId,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetByRoomTypeIdAsync(
                roomTypeId, cancellationToken);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] InventoryUnitRequest request,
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
            [FromBody] InventoryUnitRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateAsync(
                    id, request, cancellationToken);

                if (result == null)
                    return NotFound("InventoryUnit not found.");

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id:long}/status")]
        public async Task<IActionResult> UpdateStatus(
            long id,
            [FromQuery] bool isActive,
            CancellationToken cancellationToken)
        {
            var result = await _service.UpdateStatusAsync(
                id, isActive, cancellationToken);

            if (!result)
                return NotFound("InventoryUnit not found.");

            return Ok("InventoryUnit status updated successfully.");
        }
    }
}
