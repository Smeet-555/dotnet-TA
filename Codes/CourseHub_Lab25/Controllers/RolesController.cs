using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CourseHub.Lab25.DTOs.Roles;
using CourseHub.Lab25.Responses;
using CourseHub.Lab25.Services;

namespace CourseHub.Lab25.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<RoleResponseDto>>>> GetAll()
        {
            var roles = await _roleService.GetAllRolesAsync();

            var response = ApiResponse<List<RoleResponseDto>>.CreateSuccess(
                roles,
                "Roles retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<RoleResponseDto>>> GetById([FromRoute] int id)
        {
            var role = await _roleService.GetRoleByIdAsync(id);

            if (role == null)
            {
                var notFoundResponse = ApiResponse<RoleResponseDto>.CreateFailure(
                    "Role not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<RoleResponseDto>.CreateSuccess(
                role,
                "Role retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<RoleResponseDto>>> Post([FromBody] RoleCreateDto roleCreateDto)
        {
            var createdRole = await _roleService.CreateRoleAsync(roleCreateDto);

            var response = ApiResponse<RoleResponseDto>.CreateSuccess(
                createdRole,
                "Role created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdRole.RoleId },
                response
            );
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<RoleResponseDto>>> UpdateById([FromRoute] int id, [FromBody] RoleUpdateDto roleUpdateDto)
        {
            var updatedRole = await _roleService.UpdateRoleAsync(id, roleUpdateDto);

            if (updatedRole == null)
            {
                var notFoundResponse = ApiResponse<RoleResponseDto>.CreateFailure(
                    "Role not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<RoleResponseDto>.CreateSuccess(
                updatedRole,
                "Role updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpDelete("{id:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById([FromRoute] int id)
        {
            var deleted = await _roleService.DeleteRoleAsync(id);

            if (!deleted)
            {
                var notFoundResponse = ApiResponse<object>.CreateFailure(
                    "Role not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<object>.CreateSuccess(
                null,
                "Role deleted successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpGet("name/{roleName:alpha}")]
        public async Task<ActionResult<ApiResponse<RoleResponseDto>>> GetByName([FromRoute] string roleName)
        {
            var role = await _roleService.GetRoleByNameAsync(roleName);

            if (role == null)
            {
                var notFoundResponse = ApiResponse<RoleResponseDto>.CreateFailure(
                    "Role not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<RoleResponseDto>.CreateSuccess(
                role,
                "Role retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }
    }
}
