using Application.Dtos.Common;
using Application.Dtos.Geography;
using Application.Dtos.Property;
using Application.Interface.Services.GeoGraphy;
using Application.Interface.Services.Property;
using Domain.Common.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertiesController : ControllerBase
    {

        private const string AdminRoles = AppRoles.SuperAdmin + "," + AppRoles.Admin;
        private readonly IPropertiesServices _service;
        public PropertiesController(IPropertiesServices service)
        {
            _service = service;
        }



        #region Country


        [HttpPost("Create-PropertyType")]
        [Authorize]
        public async Task<IActionResult> CreatePropertyType([FromBody] PropertyTypeCreateDto dto, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.CreatePropertiesAsync(dto, userId, ct);
            return StatusCode((int)res.StatusCode, res);
        }


        [HttpPost("Update-PropertyType")]
        [Authorize]
        public async Task<IActionResult> UpdatePropertyType([FromBody] PropertyTypeUpdateDto dto, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.UpdatePropertiesAsync(dto, userId, ct);
            return StatusCode((int)res.StatusCode, res);
        }


        [HttpPost("Update-Status-PropertyType")]
        [Authorize]
        public async Task<IActionResult> UpdateStatusPropertyType([FromQuery] int Id, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.UpdateStatusPropertiesAsync(Id, userId, ct);
            return StatusCode((int)res.StatusCode, res);
        }

        [HttpPost("Get-ById-PropertyType")]
        [Authorize]
        public async Task<IActionResult> GetByIdPropertyType([FromQuery] int Id, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.GetByIdPropertiesAsync(Id, ct);
            return StatusCode((int)res.StatusCode, res);
        }

        [HttpPost("Get-List-PropertyType")]
        [Authorize]
        public async Task<IActionResult> GetListPropertyType([FromQuery] PaginationRequestDto dto, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var res = await _service.GetListPropertiesAsync(dto, ct);
            return StatusCode((int)res.StatusCode, res);
        }



        #endregion
    }
}
