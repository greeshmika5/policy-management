using System.ComponentModel.DataAnnotations;

namespace capstone.DTO
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        [MaxLength(100)]
        public string Password { get; set; } = string.Empty;

        /// <summary>Optional. Use "User" or "Admin". Defaults to "User" if not provided.</summary>
        public string Role { get; set; } = "User";
    }

    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public string? Token { get; set; }
        public string? Message { get; set; }
        public List<string>? Errors { get; set; }

        public static AuthResult Ok(string token) => new()
        {
            Success = true,
            Token = token
        };

        public static AuthResult Fail(string message) => new()
        {
            Success = false,
            Message = message,
            Errors = new List<string> { message }
        };

        public static AuthResult Fail(List<string> errors) => new()
        {
            Success = false,
            Message = errors.Count > 0 ? errors[0] : "Validation failed",
            Errors = errors
        };
    }
}
