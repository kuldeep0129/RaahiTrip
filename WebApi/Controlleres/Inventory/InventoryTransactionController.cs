
using Application.Features.Request.Inventory;
using Application.Interface.Services.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Inventory;

[ApiController]
[Route("api/[controller]")]
public class InventoryTransactionController : ControllerBase
{
    private readonly IInventoryTransactionService _service;

    public InventoryTransactionController(
        IInventoryTransactionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);

        if (result == null)
            return NotFound(new { message = "Inventory transaction not found." });

        return Ok(result);
    }

    [HttpGet("room-type/{roomTypeId:long}")]
    public async Task<IActionResult> GetByRoomTypeId(
        long roomTypeId,
        CancellationToken cancellationToken)
    {
        return Ok(
            await _service.GetByRoomTypeIdAsync(
                roomTypeId,
                cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] InventoryTransactionRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.CreateAsync(
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(
        long id,
        [FromBody] UpdateInventoryTransactionRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.UpdateAsync(
                id,
                request,
                cancellationToken);

            if (result == null)
                return NotFound(new { message = "Inventory transaction not found." });

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(
        long id,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.DeleteAsync(id, cancellationToken);

            if (!result)
                return NotFound(new { message = "Inventory transaction not found." });

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
