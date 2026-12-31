// Path: WebApi/Controlleres/AdminCancellationPolicyRuleController.cs
using Application.Common.Model;
using Application.Dtos.Common;
using Application.Dtos.Price;
using Application.Interface.Services.Price;

using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres
{
    [Route("api/admin/cancellation-policy-rule")]
    [ApiController]
    [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
    public class AdminCancellationPolicyRuleController : ControllerBase
    {
        private readonly ICancellationPolicyRuleService _service;
        public AdminCancellationPolicyRuleController(ICancellationPolicyRuleService service) => _service = service;

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateCancellationPolicyRuleDto dto, CancellationToken ct) =>
            Send(await _service.CreateAsync(dto, ct));

        [HttpGet("list/{policyId:int}")]
        public async Task<IActionResult> List(int policyId, [FromQuery] bool includeInactive, CancellationToken ct) =>
            Send(await _service.GetListAsync(policyId, includeInactive, ct));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
            Send(await _service.GetByIdAsync(id, ct));

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CancellationPolicyRuleDto dto, CancellationToken ct) =>
            Send(await _service.UpdateAsync(id, dto, ct));

        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
            Send(await _service.DeleteAsync(id, ct));

        private IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }
}
