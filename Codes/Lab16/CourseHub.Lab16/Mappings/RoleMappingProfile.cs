using AutoMapper;
using CourseHub.Lab16.DTOs.Roles;
using CourseHub.Lab16.Models;

namespace CourseHub.Lab16.Mappings
{
    public class RoleMappingProfile : Profile
    {
        public RoleMappingProfile()
        {
            // Request DTO to Entity
            CreateMap<RoleCreateDto, Role>()
                .ForMember(dest => dest.RoleId, opt => opt.Ignore())
                .ForMember(dest => dest.Users, opt => opt.Ignore());

            CreateMap<RoleUpdateDto, Role>()
                .ForMember(dest => dest.RoleId, opt => opt.Ignore())
                .ForMember(dest => dest.Users, opt => opt.Ignore());

            // Entity to Response DTO
            CreateMap<Role, RoleResponseDto>();
        }
    }
}
