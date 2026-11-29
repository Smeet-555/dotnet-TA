using AutoMapper;
using CourseHub.Lab18.DTOs.Submissions;
using CourseHub.Lab18.Models;

namespace CourseHub.Lab18.Mappings
{
    public class SubmissionMappingProfile : Profile
    {
        public SubmissionMappingProfile()
        {
            // Request DTO to Entity
            CreateMap<SubmissionCreateDto, Submission>()
                .ForMember(dest => dest.SubmissionId, opt => opt.Ignore())
                .ForMember(dest => dest.MarksObtained, opt => opt.Ignore())
                .ForMember(dest => dest.Remarks, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Submitted"))
                .ForMember(dest => dest.GradedAt, opt => opt.Ignore())
                .ForMember(dest => dest.GradedBy, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Assignment, opt => opt.Ignore())
                .ForMember(dest => dest.Student, opt => opt.Ignore())
                .ForMember(dest => dest.GradedByUser, opt => opt.Ignore());

            CreateMap<SubmissionUpdateDto, Submission>()
                .ForMember(dest => dest.SubmissionId, opt => opt.Ignore())
                .ForMember(dest => dest.AssignmentId, opt => opt.Ignore())
                .ForMember(dest => dest.StudentId, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Assignment, opt => opt.Ignore())
                .ForMember(dest => dest.Student, opt => opt.Ignore())
                .ForMember(dest => dest.GradedByUser, opt => opt.Ignore());

            // Entity to Response DTO
            CreateMap<Submission, SubmissionResponseDto>()
                .ForMember(dest => dest.AssignmentTitle, opt => opt.MapFrom(src => src.Assignment.Title))
                .ForMember(dest => dest.StudentFullName, opt => opt.MapFrom(src => src.Student.FullName))
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Assignment.Course.CourseTitle));
        }
    }
}
