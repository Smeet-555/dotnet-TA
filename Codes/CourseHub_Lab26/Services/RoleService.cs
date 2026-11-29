using AutoMapper;
using CourseHub.Lab26.DTOs.Roles;
using CourseHub.Lab26.Models;
using CourseHub.Lab26.Repositories;

namespace CourseHub.Lab26.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;

        public RoleService(IRoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        public async Task<List<RoleResponseDto>> GetAllRolesAsync()
        {
            var roles = await _roleRepository.GetAllAsync();
            return _mapper.Map<List<RoleResponseDto>>(roles);
        }

        public async Task<RoleResponseDto?> GetRoleByIdAsync(int roleId)
        {
            var role = await _roleRepository.GetByIdAsync(roleId);
            return role == null ? null : _mapper.Map<RoleResponseDto>(role);
        }

        public async Task<RoleResponseDto?> GetRoleByNameAsync(string roleName)
        {
            var role = await _roleRepository.GetByNameAsync(roleName);
            return role == null ? null : _mapper.Map<RoleResponseDto>(role);
        }

        public async Task<RoleResponseDto> CreateRoleAsync(RoleCreateDto createDto)
        {
            var role = _mapper.Map<Role>(createDto);
            var created = await _roleRepository.AddAsync(role);
            return _mapper.Map<RoleResponseDto>(created);
        }

        public async Task<RoleResponseDto?> UpdateRoleAsync(int roleId, RoleUpdateDto updateDto)
        {
            var existingRole = await _roleRepository.GetByIdAsync(roleId);
            if (existingRole == null) return null;

            _mapper.Map(updateDto, existingRole);
            var updated = await _roleRepository.UpdateAsync(existingRole);
            return _mapper.Map<RoleResponseDto>(updated);
        }

        public async Task<bool> DeleteRoleAsync(int roleId)
        {
            return await _roleRepository.DeleteAsync(roleId);
        }
    }
}
