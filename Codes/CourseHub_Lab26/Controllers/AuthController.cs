using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using CourseHub.Lab26.DTOs.Auth;
using CourseHub.Lab26.DTOs.Users;
using CourseHub.Lab26.Models;
using CourseHub.Lab26.Repositories;
using CourseHub.Lab26.Responses;

namespace CourseHub.Lab26.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IValidator<LoginRequestDto> _loginValidator;
        private readonly IValidator<RefreshTokenRequestDto> _refreshValidator;
        private readonly IValidator<LogoutRequestDto> _logoutValidator;
        private readonly IValidator<UserCreateDto> _registerValidator;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthController(
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IConfiguration configuration,
            IMapper mapper,
            IValidator<LoginRequestDto> loginValidator,
            IValidator<RefreshTokenRequestDto> refreshValidator,
            IValidator<LogoutRequestDto> logoutValidator,
            IValidator<UserCreateDto> registerValidator,
            IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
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
                return BadRequest(ApiResponse<UserResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest));
            }

            var user = _mapper.Map<User>(request);
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            await _userRepository.AddAsync(user);

            var userWithRole = await _userRepository.GetByIdWithRoleIncludeDeletedAsync(user.UserId);
            var userDto = _mapper.Map<UserResponseDto>(userWithRole);

            var response = ApiResponse<UserResponseDto>.CreateSuccess(
                userDto,
                "User registered successfully.",
                StatusCodes.Status201Created);

            return CreatedAtAction(
                nameof(UsersController.GetById),
                "Users",
                new { id = user.UserId },
                response);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto request)
        {
            var validationResult = await _loginValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(ApiResponse<LoginResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest));
            }

            var user = await _userRepository.GetByEmailWithRoleAsync(request.Email);

            if (user == null || user.IsDeleted)
            {
                return Unauthorized(ApiResponse<LoginResponseDto>.CreateFailure(
                    "Invalid email or password.",
                    StatusCodes.Status401Unauthorized));
            }

            if (!user.IsActive)
            {
                return Unauthorized(ApiResponse<LoginResponseDto>.CreateFailure(
                    "User account is inactive. Please contact the administrator.",
                    StatusCodes.Status401Unauthorized));
            }

            PasswordVerificationResult verificationResult;
            try
            {
                verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            }
            catch (FormatException)
            {
                verificationResult = PasswordVerificationResult.Failed;
            }

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return Unauthorized(ApiResponse<LoginResponseDto>.CreateFailure(
                    "Invalid email or password.",
                    StatusCodes.Status401Unauthorized));
            }

            if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
                await _userRepository.SaveChangesAsync();
            }

            var accessToken = GenerateJwtToken(user, out var expiresAt);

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

            await _refreshTokenRepository.AddAsync(refreshTokenRecord);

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

            return Ok(ApiResponse<LoginResponseDto>.CreateSuccess(
                loginResponse,
                "Login successful.",
                StatusCodes.Status200OK));
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<RefreshTokenResponseDto>>> Refresh([FromBody] RefreshTokenRequestDto request)
        {
            var validationResult = await _refreshValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(ApiResponse<RefreshTokenResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest));
            }

            var incomingHash = HashToken(request.RefreshToken);
            var storedToken = await _refreshTokenRepository.GetByHashWithUserAsync(incomingHash);

            if (storedToken == null)
            {
                return Unauthorized(ApiResponse<RefreshTokenResponseDto>.CreateFailure(
                    "Invalid refresh token.",
                    StatusCodes.Status401Unauthorized));
            }

            if (storedToken.IsRevoked)
            {
                return Unauthorized(ApiResponse<RefreshTokenResponseDto>.CreateFailure(
                    "Refresh token has been revoked. Token reuse detected.",
                    StatusCodes.Status401Unauthorized));
            }

            if (storedToken.IsExpired)
            {
                return Unauthorized(ApiResponse<RefreshTokenResponseDto>.CreateFailure(
                    "Refresh token has expired. Please log in again.",
                    StatusCodes.Status401Unauthorized));
            }

            if (storedToken.User.IsDeleted || !storedToken.User.IsActive)
            {
                return Unauthorized(ApiResponse<RefreshTokenResponseDto>.CreateFailure(
                    "User account is invalid or deactivated.",
                    StatusCodes.Status401Unauthorized));
            }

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

            await _refreshTokenRepository.SaveChangesAsync();
            await _refreshTokenRepository.AddAsync(newRefreshTokenRecord);

            var newAccessToken = GenerateJwtToken(storedToken.User, out var expiresAt);

            var refreshResponse = new RefreshTokenResponseDto
            {
                Token = newAccessToken,
                RefreshToken = newRawRefreshToken,
                ExpiresAt = expiresAt
            };

            return Ok(ApiResponse<RefreshTokenResponseDto>.CreateSuccess(
                refreshResponse,
                "Token refreshed successfully.",
                StatusCodes.Status200OK));
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<object>>> Logout([FromBody] LogoutRequestDto request)
        {
            var validationResult = await _logoutValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(ApiResponse<object>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest));
            }

            var incomingHash = HashToken(request.RefreshToken);
            var storedToken = await _refreshTokenRepository.GetByHashAsync(incomingHash);

            if (storedToken != null && !storedToken.IsRevoked)
            {
                storedToken.RevokedAt = DateTime.UtcNow;
                await _refreshTokenRepository.SaveChangesAsync();
            }

            return Ok(ApiResponse<object>.CreateSuccess(
                null,
                "Logged out successfully.",
                StatusCodes.Status200OK));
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
                signingCredentials: credentials);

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
