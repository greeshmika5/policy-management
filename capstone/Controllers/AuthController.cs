using Microsoft.AspNetCore.Mvc;
using capstone.Services;
using capstone.DTO;

namespace capstone.Controllers
{
    // register and login - login returns a token for other api calls
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _authService.RegisterAsync(request);
            if (!result.Success)
                return BadRequest(result.Errors ?? new List<string> { result.Message ?? "Registration failed" });
            return Ok(new { token = result.Token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _authService.LoginAsync(request);
            if (!result.Success)
                return Unauthorized(result.Errors ?? new List<string> { result.Message ?? "Invalid credentials" });
            return Ok(new { token = result.Token });
        }
    }
}
