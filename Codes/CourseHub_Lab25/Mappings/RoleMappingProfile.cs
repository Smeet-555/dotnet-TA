using AutoMapper;
using CourseHub.Lab25.DTOs.Roles;
using CourseHub.Lab25.Models;

namespace CourseHub.Lab25.Mappings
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
