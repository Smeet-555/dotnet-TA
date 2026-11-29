using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab10.Data;
using CourseHub.Lab10.Models;

namespace CourseHub.Lab10.Controllers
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

        public class RegisterRequest
        {
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        public class LoginRequest
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            var users = await _context.Users
                .Where(u => !u.IsDeleted)
                .ToListAsync();

            return Ok(users);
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

        [HttpPatch("{id:int}/active-status")]
        public async Task<IActionResult> ChangeActiveStatus(
            int id,
            [FromBody] bool isActive)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null || user.IsDeleted)
                return NotFound();

            user.IsActive = isActive;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                user.UserId,
                user.FullName,
                user.IsActive
            });
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] RegisterRequest request)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (existingUser != null)
                return Conflict("Email already registered.");

            var studentRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == "Student");

            if (studentRole == null)
                return StatusCode(500, "Student role not found.");

            var newUser = new User
            {
                RoleId = studentRole.RoleId,
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = request.Password,
                IsActive = true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                newUser.UserId,
                newUser.FullName,
                newUser.Email,
                newUser.RoleId,
                newUser.IsActive
            });
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
                return Unauthorized("Invalid credentials.");

            if (user.IsDeleted)
                return Unauthorized("Account not found.");

            if (!user.IsActive)
                return Unauthorized("Account is inactive.");

            if (user.PasswordHash != request.Password)
                return Unauthorized("Invalid credentials.");

            return Ok(new
            {
                user.UserId,
                user.FullName,
                user.Email,
                user.RoleId
            });
        }

        [HttpPost("logout")]
        public ActionResult Logout()
        {
            return Ok(new
            {
                message = "Logout successful."
            });
        }
    }
}
