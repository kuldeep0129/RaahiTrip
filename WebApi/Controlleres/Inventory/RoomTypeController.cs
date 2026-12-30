
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;
using Application.Interface.Services.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Inventory
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomTypeController : ControllerBase
    {
        private readonly IRoomTypeService _service;

        public RoomTypeController(IRoomTypeService service)
        {
            _service = service;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] RoomTypeRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.CreateAsync(
                    request, cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Id },
                    result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // GET ALL
        [HttpGet]
        public async Task<ActionResult<List<RoomTypeDto>>> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(cancellationToken);

            return Ok(result);
        }

        // GET BY ID
        [HttpGet("{id:long}")]
        public async Task<ActionResult<RoomTypeDto>> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(
                id, cancellationToken);

            if (result == null)
                return NotFound("Room Type not found.");

            return Ok(result);
        }

        // UPDATE
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] RoomTypeRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateAsync(
                    id, request, cancellationToken);

                if (result == null)
                    return NotFound("Room Type not found.");

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // SOFT DELETE
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(
                id, cancellationToken);

            if (!result)
                return NotFound("Room Type not found.");

            return Ok("Room Type deleted successfully.");
        }
    }
}
