using System.Collections.Generic;
using System.Threading.Tasks;
using CourseHub.Lab26.DTOs.Roles;

namespace CourseHub.Lab26.Services
{
    public interface IRoleService
    {
        Task<List<RoleResponseDto>> GetAllRolesAsync();
        Task<RoleResponseDto?> GetRoleByIdAsync(int roleId);
        Task<RoleResponseDto?> GetRoleByNameAsync(string roleName);
        Task<RoleResponseDto> CreateRoleAsync(RoleCreateDto createDto);
        Task<RoleResponseDto?> UpdateRoleAsync(int roleId, RoleUpdateDto updateDto);
        Task<bool> DeleteRoleAsync(int roleId);
    }
}
