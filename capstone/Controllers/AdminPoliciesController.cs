using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using capstone.Services;
using capstone.Entities;
using capstone.Filters;
namespace capstone.Controllers
{
    // admin only - add policy, update policy, turn on/off
    [ApiController]
    [Route("api/admin/policies")]
    [Authorize(Roles = "Admin")]
    [ServiceFilter(typeof(GlobalResponseFilter))]
    [ServiceFilter(typeof(ResponseTimeFilter))]
    public class AdminPoliciesController : ControllerBase
    {
        private readonly IPolicyService _policyService;

        public AdminPoliciesController(IPolicyService policyService)
        {
            _policyService = policyService;
        }

        [HttpPost(Name = "AdminCreatePolicy")]
        public async Task<IActionResult> CreatePolicy([FromBody] Policy policy)
        {
            if (policy == null || !ModelState.IsValid)
                return BadRequest(ModelState);
            if (policy.PremiumAmount <= 0)
                return BadRequest(new { message = "Premium amount must be greater than zero." });

            policy.CreatedAt = DateTime.UtcNow;
            policy.UpdatedAt = DateTime.UtcNow;
            var created = await _policyService.CreatePolicy(policy);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("{id}", Name = "AdminGetPolicyById")]
        public async Task<IActionResult> GetById(int id)
        {
            var policy = await _policyService.GetPolicyById(id);
            if (policy == null)
                return NotFound();
            return Ok(policy);
        }

        [HttpPut("{id}", Name = "AdminUpdatePolicy")]
        public async Task<IActionResult> UpdatePolicy(int id, [FromBody] Policy policy)
        {
            if (policy == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _policyService.UpdatePolicy(id, policy);
            if (updated == null)
                return NotFound();
            return Ok(updated);
        }

        // body: { "isActive": true } or false to turn policy on or off
        [HttpPatch("{id}/status", Name = "AdminUpdatePolicyStatus")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] StatusUpdateRequest request)
        {
            var updated = await _policyService.UpdatePolicyStatusAsync(id, request.IsActive);
            if (updated == null)
                return NotFound();
            return Ok(updated);
        }
    }

    public class StatusUpdateRequest
    {
        public bool IsActive { get; set; }
    }
}
