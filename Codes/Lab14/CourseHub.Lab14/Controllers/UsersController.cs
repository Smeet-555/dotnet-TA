using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab14.Data;
using CourseHub.Lab14.Models;
using CourseHub.Lab14.Responses;

namespace CourseHub.Lab14.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly CourseHubDbContext _context;

        public UsersController(CourseHubDbContext context)
        {
            _context = context;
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

            var paginationData = new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data
            };

            var response = ApiResponse<object>.CreateSuccess(
                paginationData,
                "Users retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<User>>> GetById(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null || user.IsDeleted)
            {
                var notFoundResponse = ApiResponse<User>.CreateFailure(
                    "User not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<User>.CreateSuccess(
                user,
                "User retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<User>>> Post(User user)
        {
            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            var response = ApiResponse<User>.CreateSuccess(
                user,
                "User created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = user.UserId },
                response
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<User>>> UpdateById(int id, User user)
        {
            if (id != user.UserId)
            {
                var badRequestResponse = ApiResponse<User>.CreateFailure(
                    "ID mismatch.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null || existingUser.IsDeleted)
            {
                var notFoundResponse = ApiResponse<User>.CreateFailure(
                    "User not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            existingUser.RoleId = user.RoleId;
            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;
            existingUser.PasswordHash = user.PasswordHash;
            existingUser.ProfilePicturePath = user.ProfilePicturePath;
            existingUser.IsActive = user.IsActive;
            existingUser.IsDeleted = user.IsDeleted;
            existingUser.UpdatedAt = user.UpdatedAt;

            await _context.SaveChangesAsync();

            var response = ApiResponse<User>.CreateSuccess(
                existingUser,
                "User updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById(int id)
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
    }
}
