using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using CourseHub.Lab24.Data;
using CourseHub.Lab24.DTOs.Auth;
using CourseHub.Lab24.DTOs.Users;
using CourseHub.Lab24.Models;
using CourseHub.Lab24.Responses;

namespace CourseHub.Lab24.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly CourseHubDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IValidator<LoginRequestDto> _loginValidator;
        private readonly IValidator<RefreshTokenRequestDto> _refreshValidator;
        private readonly IValidator<LogoutRequestDto> _logoutValidator;
        private readonly IValidator<UserCreateDto> _registerValidator;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthController(
            CourseHubDbContext context,
            IConfiguration configuration,
            IMapper mapper,
            IValidator<LoginRequestDto> loginValidator,
            IValidator<RefreshTokenRequestDto> refreshValidator,
            IValidator<LogoutRequestDto> logoutValidator,
            IValidator<UserCreateDto> registerValidator,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _configuration = configuration;
            _mapper = mapper;
            _loginValidator = loginValidator;
            _refreshValidator = refreshValidator;
            _logoutValidator = logoutValidator;
            _registerValidator = registerValidator;
            _passwordHasher = passwordHasher;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> Register([FromBody] UserCreateDto request)
        {
            var validationResult = await _registerValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<UserResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var user = _mapper.Map<User>(request);

            // Hash password securely - never store plain text
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var userWithRole = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == user.UserId);

            var userDto = _mapper.Map<UserResponseDto>(userWithRole);

            var response = ApiResponse<UserResponseDto>.CreateSuccess(
                userDto,
                "User registered successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(UsersController.GetById),
                "Users",
                new { id = user.UserId },
                response
            );
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto request)
        {
            var validationResult = await _loginValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<LoginResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null || user.IsDeleted)
            {
                var unauthorizedResponse = ApiResponse<LoginResponseDto>.CreateFailure(
                    "Invalid email or password.",
                    StatusCodes.Status401Unauthorized
                );
                return Unauthorized(unauthorizedResponse);
            }

            if (!user.IsActive)
            {
                var inactiveResponse = ApiResponse<LoginResponseDto>.CreateFailure(
                    "User account is inactive. Please contact the administrator.",
                    StatusCodes.Status401Unauthorized
                );
                return Unauthorized(inactiveResponse);
            }

            // Verify password using PasswordHasher - safely handles legacy placeholders
            PasswordVerificationResult verificationResult;
            try
            {
                verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            }
            catch (FormatException)
            {
                // Handles non-base64 placeholder values safely
                verificationResult = PasswordVerificationResult.Failed;
            }

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                var unauthorizedResponse = ApiResponse<LoginResponseDto>.CreateFailure(
                    "Invalid email or password.",
                    StatusCodes.Status401Unauthorized
                );
                return Unauthorized(unauthorizedResponse);
            }

            if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
                await _context.SaveChangesAsync();
            }

            // Generate short-lived JWT access token
            var accessToken = GenerateJwtToken(user, out var expiresAt);

            // Generate and hash long-lived refresh token
            var rawRefreshToken = GenerateRefreshTokenString();
            var refreshTokenHash = HashToken(rawRefreshToken);
            var refreshDays = _configuration.GetValue<int>("Jwt:RefreshTokenExpiryDays", 7);

            var refreshTokenRecord = new RefreshToken
            {
                UserId = user.UserId,
                TokenHash = refreshTokenHash,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(refreshDays)
            };

            _context.RefreshTokens.Add(refreshTokenRecord);
            await _context.SaveChangesAsync();

            var loginResponse = new LoginResponseDto
            {
                Token = accessToken,
                RefreshToken = rawRefreshToken,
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

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<RefreshTokenResponseDto>>> Refresh([FromBody] RefreshTokenRequestDto request)
        {
            var validationResult = await _refreshValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<RefreshTokenResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var incomingHash = HashToken(request.RefreshToken);

            var storedToken = await _context.RefreshTokens
                .Include(rt => rt.User)
                    .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(rt => rt.TokenHash == incomingHash);

            if (storedToken == null)
            {
                var unauthorizedResponse = ApiResponse<RefreshTokenResponseDto>.CreateFailure(
                    "Invalid refresh token.",
                    StatusCodes.Status401Unauthorized
                );
                return Unauthorized(unauthorizedResponse);
            }

            if (storedToken.IsRevoked)
            {
                var unauthorizedResponse = ApiResponse<RefreshTokenResponseDto>.CreateFailure(
                    "Refresh token has been revoked. Token reuse detected.",
                    StatusCodes.Status401Unauthorized
                );
                return Unauthorized(unauthorizedResponse);
            }

            if (storedToken.IsExpired)
            {
                var unauthorizedResponse = ApiResponse<RefreshTokenResponseDto>.CreateFailure(
                    "Refresh token has expired. Please log in again.",
                    StatusCodes.Status401Unauthorized
                );
                return Unauthorized(unauthorizedResponse);
            }

            if (storedToken.User.IsDeleted || !storedToken.User.IsActive)
            {
                var unauthorizedResponse = ApiResponse<RefreshTokenResponseDto>.CreateFailure(
                    "User account is invalid or deactivated.",
                    StatusCodes.Status401Unauthorized
                );
                return Unauthorized(unauthorizedResponse);
            }

            // Refresh Token Rotation
            var newRawRefreshToken = GenerateRefreshTokenString();
            var newRefreshTokenHash = HashToken(newRawRefreshToken);
            var refreshDays = _configuration.GetValue<int>("Jwt:RefreshTokenExpiryDays", 7);

            storedToken.RevokedAt = DateTime.UtcNow;
            storedToken.ReplacedByTokenHash = newRefreshTokenHash;

            var newRefreshTokenRecord = new RefreshToken
            {
                UserId = storedToken.UserId,
                TokenHash = newRefreshTokenHash,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(refreshDays)
            };

            _context.RefreshTokens.Add(newRefreshTokenRecord);
            await _context.SaveChangesAsync();

            var newAccessToken = GenerateJwtToken(storedToken.User, out var expiresAt);

            var refreshResponse = new RefreshTokenResponseDto
            {
                Token = newAccessToken,
                RefreshToken = newRawRefreshToken,
                ExpiresAt = expiresAt
            };

            var response = ApiResponse<RefreshTokenResponseDto>.CreateSuccess(
                refreshResponse,
                "Token refreshed successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<object>>> Logout([FromBody] LogoutRequestDto request)
        {
            var validationResult = await _logoutValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<object>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var incomingHash = HashToken(request.RefreshToken);

            var storedToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.TokenHash == incomingHash);

            if (storedToken != null && !storedToken.IsRevoked)
            {
                storedToken.RevokedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            var response = ApiResponse<object>.CreateSuccess(
                null,
                "Logged out successfully.",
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
            var expiryMinutes = _configuration.GetValue<int>("Jwt:AccessTokenExpiryMinutes", 15);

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

        private static string GenerateRefreshTokenString()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        private static string HashToken(string token)
        {
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(hashBytes);
        }
    }
}
