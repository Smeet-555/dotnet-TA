using AutoMapper;
using CourseHub.Lab22.DTOs.Users;
using CourseHub.Lab22.Models;

namespace CourseHub.Lab22.Mappings
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            // Request DTO to Entity
            CreateMap<UserCreateDto, User>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.FacultyCourses, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedCourses, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedCourses, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAssignments, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAssignments, opt => opt.Ignore())
                .ForMember(dest => dest.StudentSubmissions, opt => opt.Ignore())
                .ForMember(dest => dest.GradedSubmissions, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshTokens, opt => opt.Ignore());

            CreateMap<UserUpdateDto, User>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.FacultyCourses, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedCourses, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedCourses, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAssignments, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAssignments, opt => opt.Ignore())
                .ForMember(dest => dest.StudentSubmissions, opt => opt.Ignore())
                .ForMember(dest => dest.GradedSubmissions, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshTokens, opt => opt.Ignore());

            // Entity to Response DTO
            CreateMap<User, UserResponseDto>()
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.RoleName));
        }
    }
}
