using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;
using Application.Interface.Services.Inventory;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace WebApi.Controlleres.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryHoldController : ControllerBase
    {
        private readonly IInventoryHoldService _service;

        public InventoryHoldController(
            IInventoryHoldService service)
        {
            _service = service;
        }

        // GET: api/InventoryHold
        [HttpGet]
        public async Task<ActionResult<List<InventoryHoldDto>>> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(
                cancellationToken);

            return Ok(result);
        }

        // GET: api/InventoryHold/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<InventoryHoldDto>> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(
                id,
                cancellationToken);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Inventory hold not found."
                });
            }

            return Ok(result);
        }

        // GET: api/InventoryHold/room-type/10
        [HttpGet("room-type/{roomTypeId:long}")]
        public async Task<ActionResult<List<InventoryHoldDto>>> GetByRoomTypeId(
            long roomTypeId,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetByRoomTypeIdAsync(
                roomTypeId,
                cancellationToken);

            return Ok(result);
        }

        // POST: api/InventoryHold
        [HttpPost]
        public async Task<ActionResult<InventoryHoldDto>> Create(
            [FromBody] InventoryHoldRequest request,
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
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        // PATCH: api/InventoryHold/5/status
        [HttpPatch("{id:long}/status")]
        public async Task<ActionResult<InventoryHoldDto>> UpdateHoldStatus(
            long id,
            [FromQuery] string holdStatus,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateHoldStatusAsync(
                    id,
                    holdStatus,
                    cancellationToken);

                if (result == null)
                {
                    return NotFound(new
                    {
                        message = "Inventory hold not found."
                    });
                }

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }
    }
}