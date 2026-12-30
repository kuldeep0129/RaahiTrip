using Application.Dtos.Property;
using Application.Interface.Services.Property;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres
{
    [Route("api/[controller]")]
    [ApiController]
    public class AmenityController : ControllerBase
    {
        private readonly IAmenityService _service;
        public AmenityController(IAmenityService service)
        {
            _service = service;
        }

        private string UserId => User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier) ??string.Empty;

        private bool IsAdmin => User.IsInRole(AppRoles.SuperAdmin) || User.IsInRole(AppRoles.Admin);

        private IActionResult Send(Application.Dtos.Common.ApiResponse<object> response)
        {
            return StatusCode(response.StatusCode!.Value, response);
        }

    
        [HttpPost("admin-api/Create-Amenity")]
        [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
        public async Task<IActionResult> CreateAmenity([FromBody] CreateAmenityDto dto)
        {
            var response = await _service.CreateAmenityAsync(dto, UserId);
            return Send(response);
        }

        [HttpPost("admin-api/Update-Amenity")]
        [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
        public async Task<IActionResult> UpdateAmenity([FromBody] UpdateAmenityDto dto)
        {
            var response = await _service.UpdateAmenityAsync(dto, UserId);
            return Send(response);
        }

        [HttpPost("admin-api/Update-Status-Amenity")]
        [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
        public async Task<IActionResult> UpdateAmenityStatus([FromBody] UpdateAmenityStatusDto dto)
        {
            var response = await _service.UpdateAmenityStatusAsync(dto, UserId);
            return Send(response);
        }

      
        [HttpGet("admin-api/Get-ById-Amenity")]
        [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
        public async Task<IActionResult> GetAmenityById([FromQuery] int id)
        {
            var response = await _service.GetAmenityByIdAsync(id);
            return Send(response);
        }

        [HttpGet("admin-api/Get-List-Amenity")]
        [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
        public async Task<IActionResult> GetAmenityList([FromQuery] string? search, [FromQuery] bool? isActive)
        {
            var response = await _service.GetAmenityListAsync(search, isActive);
            return Send(response);
        }

        [HttpGet("vendor-api/Get-Active-Amenities")]
        [Authorize]
        public async Task<IActionResult> GetActiveAmenities()
        {
            var response = await _service.GetActiveAmenitiesAsync();
            return Send(response);
        }

        [HttpPost("vendor-api/Update-Property-Amenities")]
        [Authorize]
        public async Task<IActionResult> UpdatePropertyAmenities([FromBody] UpdatePropertyAmenitiesDto dto)
        {
            var response = await _service.UpdatePropertyAmenitiesAsync( dto, UserId, IsAdmin);

            return Send(response);
        }
    }
}
