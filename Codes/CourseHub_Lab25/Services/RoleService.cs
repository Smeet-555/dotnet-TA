using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CourseHub.Lab25.Data;
using CourseHub.Lab25.DTOs.Roles;
using CourseHub.Lab25.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Lab25.Services
{
    public class RoleService : IRoleService
    {
        private readonly CourseHubDbContext _context;
        private readonly IMapper _mapper;

        public RoleService(CourseHubDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<RoleResponseDto>> GetAllRolesAsync()
        {
            var roles = await _context.Roles.ToListAsync();
            return _mapper.Map<List<RoleResponseDto>>(roles);
        }

        public async Task<RoleResponseDto?> GetRoleByIdAsync(int roleId)
        {
            var role = await _context.Roles.FindAsync(roleId);
            return role == null ? null : _mapper.Map<RoleResponseDto>(role);
        }

        public async Task<RoleResponseDto?> GetRoleByNameAsync(string roleName)
        {
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == roleName);
            return role == null ? null : _mapper.Map<RoleResponseDto>(role);
        }

        public async Task<RoleResponseDto> CreateRoleAsync(RoleCreateDto createDto)
        {
            var role = _mapper.Map<Role>(createDto);
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            return _mapper.Map<RoleResponseDto>(role);
        }

        public async Task<RoleResponseDto?> UpdateRoleAsync(int roleId, RoleUpdateDto updateDto)
        {
            var existingRole = await _context.Roles.FindAsync(roleId);
            if (existingRole == null)
            {
                return null;
            }

            _mapper.Map(updateDto, existingRole);
            await _context.SaveChangesAsync();
            return _mapper.Map<RoleResponseDto>(existingRole);
        }

        public async Task<bool> DeleteRoleAsync(int roleId)
        {
            var role = await _context.Roles.FindAsync(roleId);
            if (role == null)
            {
                return false;
            }

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
