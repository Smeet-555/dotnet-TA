using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CourseHub.Lab25.DTOs.Users;
using CourseHub.Lab25.Responses;
using CourseHub.Lab25.Services;

namespace CourseHub.Lab25.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IWebHostEnvironment _environment;
        private readonly IValidator<UserCreateDto> _validator;
        private readonly IValidator<UserUpdateDto> _updateValidator;

        public UsersController(
            IUserService userService,
            IWebHostEnvironment environment,
            IValidator<UserCreateDto> validator,
            IValidator<UserUpdateDto> updateValidator)
        {
            _userService = userService;
            _environment = environment;
            _validator = validator;
            _updateValidator = updateValidator;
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

            var (items, totalRecords, totalPages) = await _userService.GetUsersPagedAsync(pageNumber, pageSize, sortBy, sortOrder);

            var paginationData = new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data = items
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
            var userDto = await _userService.GetUserByIdAsync(id);

            if (userDto == null)
            {
                var notFoundResponse = ApiResponse<UserResponseDto>.CreateFailure(
                    "User not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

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

            var createdUser = await _userService.CreateUserAsync(userCreateDto);

            var response = ApiResponse<UserResponseDto>.CreateSuccess(
                createdUser,
                "User created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdUser.UserId },
                response
            );
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> UpdateById([FromRoute] int id, [FromBody] UserUpdateDto userUpdateDto)
        {
            var existingUser = await _userService.GetUserByIdAsync(id);

            if (existingUser == null)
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

            var updatedUser = await _userService.UpdateUserAsync(id, userUpdateDto);

            var response = ApiResponse<UserResponseDto>.CreateSuccess(
                updatedUser,
                "User updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpDelete("{id:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById([FromRoute] int id)
        {
            var deleted = await _userService.DeleteUserAsync(id);

            if (!deleted)
            {
                var notFoundResponse = ApiResponse<object>.CreateFailure(
                    "User not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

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
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };

            var existingUser = await _userService.GetUserByIdAsync(userId);
            if (existingUser == null)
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

            var relativePath = await _userService.UploadProfilePictureAsync(userId, uploadDto.File, webRootPath);

            var response = ApiResponse<string>.CreateSuccess(
                relativePath,
                "Profile picture uploaded successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }
    }
}
