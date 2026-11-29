using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using CourseHub.Lab21.Data;
using CourseHub.Lab21.DTOs.Auth;
using CourseHub.Lab21.Models;
using CourseHub.Lab21.Responses;

namespace CourseHub.Lab21.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly CourseHubDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IValidator<LoginRequestDto> _validator;

        public AuthController(
            CourseHubDbContext context,
            IConfiguration configuration,
            IValidator<LoginRequestDto> validator)
        {
            _context = context;
            _configuration = configuration;
            _validator = validator;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto request)
        {
            // 1. Validate request body using FluentValidation
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<LoginResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            // 2. Find user by email including their Role information
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            // 3. Verify user exists and is not soft-deleted
            if (user == null || user.IsDeleted)
            {
                var unauthorizedResponse = ApiResponse<LoginResponseDto>.CreateFailure(
                    "Invalid email or password.",
                    StatusCodes.Status401Unauthorized
                );
                return Unauthorized(unauthorizedResponse);
            }

            // 4. Verify user account is active
            if (!user.IsActive)
            {
                var inactiveResponse = ApiResponse<LoginResponseDto>.CreateFailure(
                    "User account is inactive. Please contact the administrator.",
                    StatusCodes.Status401Unauthorized
                );
                return Unauthorized(inactiveResponse);
            }

            // 5. Validate supplied password against stored PasswordHash
            // Note: Lab 24 covers password hashing. In Lab 21, PasswordHash stores the plain/seed value.
            if (user.PasswordHash != request.Password)
            {
                var unauthorizedResponse = ApiResponse<LoginResponseDto>.CreateFailure(
                    "Invalid email or password.",
                    StatusCodes.Status401Unauthorized
                );
                return Unauthorized(unauthorizedResponse);
            }

            // 6. Generate JWT token
            var tokenString = GenerateJwtToken(user, out var expiresAt);

            // 7. Construct response DTO
            var loginResponse = new LoginResponseDto
            {
                Token = tokenString,
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.RoleName,
                ExpiresAt = expiresAt
            };

            var response = ApiResponse<LoginResponseDto>.CreateSuccess(
                loginResponse,
                "Login successful.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        private string GenerateJwtToken(User user, out DateTime expiresAt)
        {
            var keyString = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Secret Key is not configured in appsettings.json.");
            var issuer = _configuration["Jwt:Issuer"] ?? "CourseHub";
            var audience = _configuration["Jwt:Audience"] ?? "CourseHubClient";
            var expiryMinutes = _configuration.GetValue<int>("Jwt:ExpiryMinutes", 60);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.RoleName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
