using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;
using Application.Interface.Services.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryBlockController : ControllerBase
    {
        private readonly IInventoryBlockService _service;

        public InventoryBlockController(IInventoryBlockService service)
        {
            _service = service;
        }

        // GET: api/InventoryBlock
        [HttpGet]
        public async Task<ActionResult<List<InventoryBlockDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        // GET: api/InventoryBlock/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<InventoryBlockDto>> GetById(long id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);

                if (result == null)
                {
                    return NotFound(new
                    {
                        message = "Inventory block not found."
                    });
                }

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/InventoryBlock/room-type/10
        [HttpGet("room-type/{roomTypeId:long}")]
        public async Task<ActionResult<List<InventoryBlockDto>>> GetByRoomTypeId(
            long roomTypeId)
        {
            try
            {
                var result = await _service.GetByRoomTypeIdAsync(roomTypeId);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/InventoryBlock
        [HttpPost]
        public async Task<ActionResult<InventoryBlockDto>> Create(
            [FromBody] InventoryBlockRequest request)
        {
            try
            {
                var result = await _service.CreateAsync(request);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Id },
                    result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/InventoryBlock/5
        [HttpPut("{id:long}")]
        public async Task<ActionResult<InventoryBlockDto>> Update(
            long id,
            [FromBody] InventoryBlockRequest request)
        {
            try
            {
                var result = await _service.UpdateAsync(id, request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PATCH: api/InventoryBlock/5/status?isActive=false
        [HttpPatch("{id:long}/status")]
        public async Task<IActionResult> UpdateStatus(
            long id,
            [FromQuery] bool isActive)
        {
            try
            {
                await _service.UpdateStatusAsync(id, isActive);

                return Ok(new
                {
                    message = isActive
                        ? "Inventory block activated successfully."
                        : "Inventory block deactivated successfully."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}