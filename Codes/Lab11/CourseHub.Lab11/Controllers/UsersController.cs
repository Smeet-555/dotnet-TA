using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab11.Data;
using CourseHub.Lab11.Models;

namespace CourseHub.Lab11.Controllers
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

        // Lab 11 LINQ Exercises

        // Exercise 3: Retrieve FullName and Email of Users
        [HttpGet("linq/name-email")]
        public async Task<ActionResult> GetUsersNameAndEmail()
        {
            var result = await _context.Users
                .AsNoTracking()
                .Where(u => !u.IsDeleted)
                .Select(u => new
                {
                    u.FullName,
                    u.Email
                })
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 8: Find user by email
        [HttpGet("linq/by-email")]
        public async Task<ActionResult> GetUserByEmail([FromQuery] string email)
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.Email == email &&
                    !u.IsDeleted);

            if (user == null)
                return Ok((object?)null);

            return Ok(new
            {
                user.UserId,
                user.FullName,
                user.Email,
                user.RoleId,
                user.IsActive
            });
        }

        // Exercise 11: Active Faculty users
        [HttpGet("linq/active-faculty")]
        public async Task<ActionResult> GetActiveFaculty()
        {
            var result = await _context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .Where(u =>
                    u.Role.RoleName == "Faculty" &&
                    u.IsActive &&
                    !u.IsDeleted)
                .Select(u => new
                {
                    u.UserId,
                    u.FullName,
                    u.Email,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 20: Active students, page 2
        [HttpGet("linq/active-students/page-2")]
        public async Task<ActionResult> GetActiveStudentsPage2()
        {
            var result = await _context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .Where(u =>
                    u.Role.RoleName == "Student" &&
                    u.IsActive &&
                    !u.IsDeleted)
                .OrderBy(u => u.FullName)
                .Skip(5)
                .Take(5)
                .Select(u => new
                {
                    u.UserId,
                    u.FullName,
                    u.Email
                })
                .ToListAsync();

            return Ok(result);
        }

        // Lab 12 LINQ Exercises

        // Exercise 7: Count Users for Each Role
        [HttpGet("linq/lab12/count-by-role")]
        public async Task<ActionResult> CountByRole()
        {
            var result = await _context.Users
                .AsNoTracking()
                .Where(u => !u.IsDeleted)
                .GroupBy(u => u.RoleId)
                .Select(g => new
                {
                    RoleId = g.Key,
                    UserCount = g.Count()
                })
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 10: User FullName with RoleName
        [HttpGet("linq/lab12/users-with-role")]
        public async Task<ActionResult> UsersWithRole()
        {
            var result = await (
                from u in _context.Users
                join r in _context.Roles
                    on u.RoleId equals r.RoleId
                where !u.IsDeleted
                select new
                {
                    u.FullName,
                    r.RoleName
                }
            ).ToListAsync();

            return Ok(result);
        }

        // Exercise 20: Faculty Course Count and Total Submission Count
        [HttpGet("linq/lab12/faculty-workload")]
        public async Task<ActionResult> FacultyWorkload()
        {
            var faculty = await (
                from u in _context.Users
                join r in _context.Roles
                    on u.RoleId equals r.RoleId
                where r.RoleName == "Faculty" && !u.IsDeleted
                select new
                {
                    u.UserId,
                    FacultyName = u.FullName
                }
            ).ToListAsync();

            var result = new List<object>();

            foreach (var f in faculty)
            {
                var courseCount = await _context.Courses
                    .CountAsync(c => !c.IsDeleted && c.FacultyId == f.UserId);

                var courseIds = await _context.Courses
                    .Where(c => !c.IsDeleted && c.FacultyId == f.UserId)
                    .Select(c => c.CourseId)
                    .ToListAsync();

                var assignmentIds = await _context.Assignments
                    .Where(a => !a.IsDeleted && courseIds.Contains(a.CourseId))
                    .Select(a => a.AssignmentId)
                    .ToListAsync();

                var totalSubmissions = await _context.Submissions
                    .CountAsync(s => !s.IsDeleted && assignmentIds.Contains(s.AssignmentId));

                result.Add(new
                {
                    FacultyId = f.UserId,
                    FacultyName = f.FacultyName,
                    CourseCount = courseCount,
                    TotalSubmissions = totalSubmissions
                });
            }

            return Ok(result);
        }
    }
}
