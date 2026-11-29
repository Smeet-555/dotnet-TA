using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab11.Data;
using CourseHub.Lab11.Models;

namespace CourseHub.Lab11.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly CourseHubDbContext _context;

        public RolesController(CourseHubDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Role>>> GetAll()
        {
            var roles = await _context.Roles.ToListAsync();

            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Role>> GetById(int id)
        {
            var role = await _context.Roles.FindAsync(id);

            if (role == null)
                return NotFound();

            return Ok(role);
        }

        [HttpPost]
        public async Task<ActionResult<Role>> Post(Role role)
        {
            _context.Roles.Add(role);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = role.RoleId },
                role
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, Role role)
        {
            if (id != role.RoleId)
                return BadRequest();

            var existingRole = await _context.Roles.FindAsync(id);

            if (existingRole == null)
                return NotFound();

            existingRole.RoleName = role.RoleName;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var role = await _context.Roles.FindAsync(id);

            if (role == null)
                return NotFound();

            _context.Roles.Remove(role);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
