using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using capstone.Services;
using capstone.Filters;
namespace capstone.Controllers
{
    // admin only - view enrollments and approve or reject
    [ApiController]
    [Route("api/admin/enrollments")]
    [Authorize(Roles = "Admin")]
    [ServiceFilter(typeof(GlobalResponseFilter))]
    [ServiceFilter(typeof(ResponseTimeFilter))]
    public class AdminEnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public AdminEnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpGet(Name = "GetAdminEnrollments")]
        public async Task<IActionResult> GetEnrollments([FromQuery] string? status = "Pending")
        {
            var enrollments = await _enrollmentService.GetEnrollmentsForAdminAsync(status);
            return Ok(enrollments);
        }

        [HttpPost("{id}/approve", Name = "ApproveEnrollment")]
        public async Task<IActionResult> Approve(int id)
        {
            string? adminIdText = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(adminIdText) || !int.TryParse(adminIdText, out int adminId))
                return Unauthorized();

            var ok = await _enrollmentService.ApproveAsync(id, adminId);
            if (!ok)
                return NotFound(new { message = "Enrollment not found or not in Pending status." });
            return Ok(new { message = "Enrollment approved." });
        }

        [HttpPost("{id}/reject", Name = "RejectEnrollment")]
        public async Task<IActionResult> Reject(int id)
        {
            var ok = await _enrollmentService.RejectAsync(id);
            if (!ok)
                return NotFound(new { message = "Enrollment not found or not in Pending status." });
            return Ok(new { message = "Enrollment rejected." });
        }
    }
}
