using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab17.Data;
using CourseHub.Lab17.DTOs.Roles;
using CourseHub.Lab17.Models;
using CourseHub.Lab17.Responses;

namespace CourseHub.Lab17.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly CourseHubDbContext _context;
        private readonly IMapper _mapper;

        public RolesController(CourseHubDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<RoleResponseDto>>>> GetAll()
        {
            var roles = await _context.Roles.ToListAsync();

            var roleDtos = _mapper.Map<List<RoleResponseDto>>(roles);

            var response = ApiResponse<List<RoleResponseDto>>.CreateSuccess(
                roleDtos,
                "Roles retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<RoleResponseDto>>> GetById([FromRoute] int id)
        {
            var role = await _context.Roles.FindAsync(id);

            if (role == null)
            {
                var notFoundResponse = ApiResponse<RoleResponseDto>.CreateFailure(
                    "Role not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var roleDto = _mapper.Map<RoleResponseDto>(role);

            var response = ApiResponse<RoleResponseDto>.CreateSuccess(
                roleDto,
                "Role retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<RoleResponseDto>>> Post([FromBody] RoleCreateDto roleCreateDto)
        {
            var role = _mapper.Map<Role>(roleCreateDto);

            _context.Roles.Add(role);

            await _context.SaveChangesAsync();

            var roleDto = _mapper.Map<RoleResponseDto>(role);

            var response = ApiResponse<RoleResponseDto>.CreateSuccess(
                roleDto,
                "Role created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = role.RoleId },
                response
            );
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<RoleResponseDto>>> UpdateById([FromRoute] int id, [FromBody] RoleUpdateDto roleUpdateDto)
        {
            var existingRole = await _context.Roles.FindAsync(id);

            if (existingRole == null)
            {
                var notFoundResponse = ApiResponse<RoleResponseDto>.CreateFailure(
                    "Role not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            _mapper.Map(roleUpdateDto, existingRole);

            await _context.SaveChangesAsync();

            var roleDto = _mapper.Map<RoleResponseDto>(existingRole);

            var response = ApiResponse<RoleResponseDto>.CreateSuccess(
                roleDto,
                "Role updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpDelete("{id:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById([FromRoute] int id)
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

        // GET /api/roles/name/{roleName}
        // Role lookup by name using alpha constraint
        [HttpGet("name/{roleName:alpha}")]
        public async Task<ActionResult<ApiResponse<RoleResponseDto>>> GetByName([FromRoute] string roleName)
        {
            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == roleName);

            if (role == null)
            {
                var notFoundResponse = ApiResponse<RoleResponseDto>.CreateFailure(
                    "Role not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var roleDto = _mapper.Map<RoleResponseDto>(role);

            var response = ApiResponse<RoleResponseDto>.CreateSuccess(
                roleDto,
                "Role retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }
    }
}
