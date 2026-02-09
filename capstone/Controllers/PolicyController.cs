using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using capstone.Services;
using capstone.Filters;

namespace capstone.Controllers
{
    // for users - they can see policies and enroll. admin stuff is in AdminPoliciesController
    [ApiController]
    [Route("api/policies")]
    [ServiceFilter(typeof(GlobalResponseFilter))]
    [ServiceFilter(typeof(ResponseTimeFilter))]
    public class PolicyController : ControllerBase
    {
        private readonly IPolicyService _policyService;
        private readonly IEnrollmentService _enrollmentService;

        public PolicyController(IPolicyService policyService, IEnrollmentService enrollmentService)
        {
            _policyService = policyService;
            _enrollmentService = enrollmentService;
        }

        [HttpGet(Name = "GetPolicies")]
        public async Task<IActionResult> GetPolicies()
        {
            var policies = await _policyService.GetPoliciesByStatus(isActive: true);
            return Ok(policies);
        }

        [HttpGet("{id}", Name = "GetPolicyById")]
        public async Task<IActionResult> GetPolicyById(int id)
        {
            var policy = await _policyService.GetPolicyById(id);
            if (policy == null)
                return NotFound();
            return Ok(policy);
        }

        [HttpGet("search", Name = "SearchPolicies")]
        public async Task<IActionResult> SearchPolicies([FromQuery] int minAmount, [FromQuery] int maxAmount)
        {
            var policies = await _policyService.SearchPolicies(minAmount, maxAmount);
            return Ok(policies);
        }

        // user enrolls in a policy - need to be logged in (User or Admin role)
        [Authorize]
        [HttpPost("{policyId}/enroll", Name = "EnrollInPolicy")]
        public async Task<IActionResult> Enroll(int policyId)
        {
            // get user id from token (NameIdentifier or "sub" depending on JWT claim mapping)
            string? userIdFromToken = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userIdFromToken) || !int.TryParse(userIdFromToken, out int userId))
                return Unauthorized(new { message = "Invalid token: user id not found in claims." });

            var enrollment = await _enrollmentService.RequestEnrollmentAsync(userId, policyId);
            if (enrollment == null)
                return BadRequest(new { message = "Policy not found, or not active, or you already enrolled." });

            return Created("/api/my/enrollments", enrollment);
        }
    }
}