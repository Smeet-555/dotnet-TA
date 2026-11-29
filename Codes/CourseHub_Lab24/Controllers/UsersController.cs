using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab24.Data;
using CourseHub.Lab24.DTOs.Users;
using CourseHub.Lab24.Models;
using CourseHub.Lab24.Responses;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace CourseHub.Lab24.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly CourseHubDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;
        private readonly IValidator<UserCreateDto> _validator;
        private readonly IValidator<UserUpdateDto> _updateValidator;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UsersController(
            CourseHubDbContext context,
            IMapper mapper,
            IWebHostEnvironment environment,
            IValidator<UserCreateDto> validator,
            IValidator<UserUpdateDto> updateValidator,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _mapper = mapper;
            _environment = environment;
            _validator = validator;
            _updateValidator = updateValidator;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = null)
        {
            const int maxPageSize = 100;

            if (pageNumber <= 0)
            {
                var badRequestResponse = ApiResponse<object>.CreateFailure(
                    "Page number must be greater than zero.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            if (pageSize <= 0)
            {
                var badRequestResponse = ApiResponse<object>.CreateFailure(
                    "Page size must be greater than zero.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            if (pageSize > maxPageSize)
                pageSize = maxPageSize;

            var query = _context.Users
                .Include(u => u.Role)
                .Where(u => !u.IsDeleted)
                .AsQueryable();

            var totalRecords = await query.CountAsync();

            query = sortBy?.ToLower() switch
            {
                "userid" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(u => u.UserId)
                    : query.OrderBy(u => u.UserId),
                "fullname" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(u => u.FullName).ThenBy(u => u.UserId)
                    : query.OrderBy(u => u.FullName).ThenBy(u => u.UserId),
                "email" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(u => u.Email).ThenBy(u => u.UserId)
                    : query.OrderBy(u => u.Email).ThenBy(u => u.UserId),
                "createdat" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(u => u.CreatedAt).ThenBy(u => u.UserId)
                    : query.OrderBy(u => u.CreatedAt).ThenBy(u => u.UserId),
                _ => query.OrderBy(u => u.UserId)
            };

            var skipRecords = (pageNumber - 1) * pageSize;
            var data = await query
                .Skip(skipRecords)
                .Take(pageSize)
                .ToListAsync();

            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            var userDtos = _mapper.Map<List<UserResponseDto>>(data);

            var paginationData = new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data = userDtos
            };

            var response = ApiResponse<object>.CreateSuccess(
                paginationData,
                "Users retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetById([FromRoute] int id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == id && !u.IsDeleted);

            if (user == null)
            {
                var notFoundResponse = ApiResponse<UserResponseDto>.CreateFailure(
                    "User not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var userDto = _mapper.Map<UserResponseDto>(user);

            var response = ApiResponse<UserResponseDto>.CreateSuccess(
                userDto,
                "User retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> Post([FromBody] UserCreateDto userCreateDto)
        {
            var validationResult = await _validator.ValidateAsync(userCreateDto);

            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<UserResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var user = _mapper.Map<User>(userCreateDto);

            // Hash the password securely using PasswordHasher
            user.PasswordHash = _passwordHasher.HashPassword(user, userCreateDto.Password);

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            var userWithRole = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == user.UserId);

            var userDto = _mapper.Map<UserResponseDto>(userWithRole);

            var response = ApiResponse<UserResponseDto>.CreateSuccess(
                userDto,
                "User created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = user.UserId },
                response
            );
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> UpdateById([FromRoute] int id, [FromBody] UserUpdateDto userUpdateDto)
        {
            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null || existingUser.IsDeleted)
            {
                var notFoundResponse = ApiResponse<UserResponseDto>.CreateFailure(
                    "User not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var validationContext = new ValidationContext<UserUpdateDto>(userUpdateDto);
            validationContext.RootContextData["CurrentUserId"] = id;

            var validationResult = await _updateValidator.ValidateAsync(validationContext);

            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<UserResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            _mapper.Map(userUpdateDto, existingUser);

            if (!string.IsNullOrEmpty(userUpdateDto.Password))
            {
                existingUser.PasswordHash = _passwordHasher.HashPassword(existingUser, userUpdateDto.Password);
            }

            await _context.SaveChangesAsync();

            var userWithRole = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == id);

            var userDto = _mapper.Map<UserResponseDto>(userWithRole);

            var response = ApiResponse<UserResponseDto>.CreateSuccess(
                userDto,
                "User updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpDelete("{id:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById([FromRoute] int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null || user.IsDeleted)
            {
                var notFoundResponse = ApiResponse<object>.CreateFailure(
                    "User not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            user.IsDeleted = true;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var response = ApiResponse<object>.CreateSuccess(
                null,
                "User deleted successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpPost("{userId:int:min(1)}/profile-picture")]
        public async Task<ActionResult<ApiResponse<string>>> UploadProfilePicture(
            [FromRoute] int userId,
            [FromForm] UploadProfilePictureDto uploadDto)
        {
            const long maxFileSize = 2 * 1024 * 1024;
            const string uploadsFolder = "uploads";
            const string profileImagesFolder = "profile-images";
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId && !u.IsDeleted);

            if (user == null)
            {
                var notFoundResponse = ApiResponse<string>.CreateFailure(
                    "User not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            if (uploadDto.File == null || uploadDto.File.Length == 0)
            {
                var badRequestResponse = ApiResponse<string>.CreateFailure(
                    "No file provided or file is empty.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            if (uploadDto.File.Length > maxFileSize)
            {
                var badRequestResponse = ApiResponse<string>.CreateFailure(
                    "File size exceeds the 2 MB limit.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var extension = Path.GetExtension(uploadDto.File.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                var badRequestResponse = ApiResponse<string>.CreateFailure(
                    "Only JPG, JPEG, and PNG files are allowed.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var webRootPath = _environment.WebRootPath;
            if (string.IsNullOrEmpty(webRootPath))
            {
                webRootPath = Path.Combine(_environment.ContentRootPath, "wwwroot");
            }

            var uploadPath = Path.Combine(webRootPath, uploadsFolder, profileImagesFolder);
            if (!System.IO.Directory.Exists(uploadPath))
            {
                System.IO.Directory.CreateDirectory(uploadPath);
            }

            var uniqueFileName = Guid.NewGuid().ToString("N") + extension;
            var filePath = Path.Combine(uploadPath, uniqueFileName);

            var oldProfilePicturePath = user.ProfilePicturePath;

            using (var stream = new System.IO.FileStream(filePath, FileMode.Create))
            {
                await uploadDto.File.CopyToAsync(stream);
            }

            var relativePath = $"/{uploadsFolder}/{profileImagesFolder}/{uniqueFileName}";
            user.ProfilePicturePath = relativePath;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(oldProfilePicturePath))
            {
                var oldFilePath = Path.Combine(webRootPath, oldProfilePicturePath.TrimStart('/'));
                if (System.IO.File.Exists(oldFilePath))
                {
                    System.IO.File.Delete(oldFilePath);
                }
            }

            var response = ApiResponse<string>.CreateSuccess(
                relativePath,
                "Profile picture uploaded successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }
    }
}
