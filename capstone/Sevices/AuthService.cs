using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using capstone.DTO;
using capstone.Entities;
using capstone.Repository;
using Microsoft.IdentityModel.Tokens;

namespace capstone.Services
{
    // register = save user with hashed password. login = check password and return token.
    public class AuthService : IAuthService
    {
        private readonly IUsersRepository _usersRepository;
        private readonly IConfiguration _config;

        public AuthService(IUsersRepository usersRepository, IConfiguration config)
        {
            _usersRepository = usersRepository;
            _config = config;
        }

        public async Task<AuthResult> RegisterAsync(RegisterRequest request)
        {
            var email = (request.Email ?? "").Trim();
            if (string.IsNullOrEmpty(email))
                return AuthResult.Fail("Email is required");

            if (await _usersRepository.GetByEmailAsync(email) != null)
                return AuthResult.Fail("Email already exists");

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, 10);
            var roleInput = (request.Role ?? "").Trim();
            var role = string.Equals(roleInput, "Admin", StringComparison.OrdinalIgnoreCase)
                ? "Admin"
                : "User";

            var user = new Users
            {
                Name = (request.Name ?? "").Trim(),
                Email = email,
                PasswordHash = passwordHash,
                Role = role,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _usersRepository.CreateUser(user);
            return AuthResult.Ok(GenerateJwtToken(user));
        }

        public async Task<AuthResult> LoginAsync(LoginRequest request)
        {
            var email = (request.Email ?? "").Trim();
            if (string.IsNullOrEmpty(email))
                return AuthResult.Fail("Invalid email or password");

            var user = await _usersRepository.GetByEmailAsync(email);
            if (user == null)
                return AuthResult.Fail("Invalid email or password");

            if (string.IsNullOrEmpty(user.PasswordHash))
                return AuthResult.Fail("Invalid email or password");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return AuthResult.Fail("Invalid email or password");

            return AuthResult.Ok(GenerateJwtToken(user));
        }

        private string GenerateJwtToken(Users user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpiryInMinutes"] ?? "60")),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
