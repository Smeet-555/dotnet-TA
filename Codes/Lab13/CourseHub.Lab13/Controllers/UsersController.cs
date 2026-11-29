using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab13.Data;
using CourseHub.Lab13.Models;

namespace CourseHub.Lab13.Controllers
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
        public async Task<ActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = null)
        {
            const int maxPageSize = 100;

            if (pageNumber <= 0)
                return BadRequest("Page number must be greater than zero.");

            if (pageSize <= 0)
                return BadRequest("Page size must be greater than zero.");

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

            return Ok(new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null || user.IsDeleted)
                return NotFound();

            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<User>> Post(User user)
        {
            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = user.UserId },
                user
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, User user)
        {
            if (id != user.UserId)
                return BadRequest();

            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null || existingUser.IsDeleted)
                return NotFound();

            existingUser.RoleId = user.RoleId;
            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;
            existingUser.PasswordHash = user.PasswordHash;
            existingUser.ProfilePicturePath = user.ProfilePicturePath;
            existingUser.IsActive = user.IsActive;
            existingUser.IsDeleted = user.IsDeleted;
            existingUser.UpdatedAt = user.UpdatedAt;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null || user.IsDeleted)
                return NotFound();

            user.IsDeleted = true;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
