
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;
using Application.Interface.Services.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Inventory
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccommodationTypeController : ControllerBase
    {
        private readonly IAccommodationTypeService _service;

        public AccommodationTypeController(
            IAccommodationTypeService service)
        {
            _service = service;
        }

        // 1. CREATE
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] AccommodationTypeRequest request,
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
                return Conflict(new { Message = ex.Message });
            }
        }

        // 2. GET ALL
        [HttpGet]
        public async Task<ActionResult<List<AccommodationTypeDto>>> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(cancellationToken);

            return Ok(result);
        }

        // 3. GET BY ID
        [HttpGet("{id:long}")]
        public async Task<ActionResult<AccommodationTypeDto>> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(
                id, cancellationToken);

            if (result == null)
                return NotFound("Accommodation type not found.");

            return Ok(result);
        }

        // 4. UPDATE
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] AccommodationTypeRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateAsync(
                    id, request, cancellationToken);

                if (result == null)
                    return NotFound("Accommodation type not found.");

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }

        // 5. DELETE (SOFT DELETE)
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(
                id, cancellationToken);

            if (!result)
                return NotFound("Accommodation type not found.");

            return Ok("Accommodation type deleted successfully.");
        }
    }
}
