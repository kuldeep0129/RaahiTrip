
using Application.Features.Request.Inventory;
using Application.Interface.Services.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryDailyController : ControllerBase
    {
        private readonly IInventoryDailyService _service;

        public InventoryDailyController(
            IInventoryDailyService service)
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
                return NotFound("InventoryDaily not found.");

            return Ok(result);
        }

        [HttpGet("room-type/{roomTypeId:long}")]
        public async Task<IActionResult> GetByRoomTypeId(
            long roomTypeId,
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetByRoomTypeIdAsync(
                    roomTypeId,
                    fromDate,
                    toDate,
                    cancellationToken);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] InventoryDailyRequest request,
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
            [FromBody] InventoryDailyRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateAsync(
                    id, request, cancellationToken);

                if (result == null)
                    return NotFound("InventoryDaily not found.");

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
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
                return NotFound("InventoryDaily not found.");

            return Ok("InventoryDaily status updated successfully.");
        }
    }
}
