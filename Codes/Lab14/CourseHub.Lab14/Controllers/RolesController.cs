using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab14.Data;
using CourseHub.Lab14.Models;
using CourseHub.Lab14.Responses;

namespace CourseHub.Lab14.Controllers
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
        public async Task<ActionResult<ApiResponse<List<Role>>>> GetAll()
        {
            var roles = await _context.Roles.ToListAsync();

            var response = ApiResponse<List<Role>>.CreateSuccess(
                roles,
                "Roles retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Role>>> GetById(int id)
        {
            var role = await _context.Roles.FindAsync(id);

            if (role == null)
            {
                var notFoundResponse = ApiResponse<Role>.CreateFailure(
                    "Role not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<Role>.CreateSuccess(
                role,
                "Role retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<Role>>> Post(Role role)
        {
            _context.Roles.Add(role);

            await _context.SaveChangesAsync();

            var response = ApiResponse<Role>.CreateSuccess(
                role,
                "Role created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = role.RoleId },
                response
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<Role>>> UpdateById(int id, Role role)
        {
            if (id != role.RoleId)
            {
                var badRequestResponse = ApiResponse<Role>.CreateFailure(
                    "ID mismatch.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var existingRole = await _context.Roles.FindAsync(id);

            if (existingRole == null)
            {
                var notFoundResponse = ApiResponse<Role>.CreateFailure(
                    "Role not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            existingRole.RoleName = role.RoleName;

            await _context.SaveChangesAsync();

            var response = ApiResponse<Role>.CreateSuccess(
                existingRole,
                "Role updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById(int id)
        {
            var role = await _context.Roles.FindAsync(id);

            if (role == null)
            {
                var notFoundResponse = ApiResponse<object>.CreateFailure(
                    "Role not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            _context.Roles.Remove(role);

            await _context.SaveChangesAsync();

            var response = ApiResponse<object>.CreateSuccess(
                null,
                "Role deleted successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }
    }
}
