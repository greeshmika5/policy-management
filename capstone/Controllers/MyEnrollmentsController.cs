using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using capstone.Services;

namespace capstone.Controllers
{
    // my enrollments - list of policies i enrolled in (need to be logged in)
    [ApiController]
    [Route("api/my")]
    [Authorize]
    public class MyEnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public MyEnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpGet("enrollments", Name = "GetMyEnrollments")]
        public async Task<IActionResult> GetMyEnrollments()
        {
            string? userIdText = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdText) || !int.TryParse(userIdText, out int userId))
                return Unauthorized();

            var enrollments = await _enrollmentService.GetMyEnrollmentsAsync(userId);
            return Ok(enrollments);
        }
    }
}
