using System.Collections.Generic;
using System.Threading.Tasks;
using CourseHub.Lab26.DTOs.Assignments;
using CourseHub.Lab26.DTOs.Courses;
using CourseHub.Lab26.Models;

namespace CourseHub.Lab26.Services
{
    public interface ICourseService
    {
        Task<List<CourseResponseDto>> GetAllCoursesAsync();
        Task<CourseResponseDto?> GetCourseByIdAsync(int courseId);
        Task<Course?> GetCourseEntityByIdAsync(int courseId);
        Task<CourseResponseDto?> GetCourseByCodeAsync(string code);
        Task<CourseResponseDto> CreateCourseAsync(CourseCreateDto createDto);
        Task<CourseResponseDto?> UpdateCourseAsync(int courseId, CourseUpdateDto updateDto);
        Task<bool> DeleteCourseAsync(int courseId);
        Task<List<AssignmentResponseDto>?> GetCourseAssignmentsAsync(int courseId);
    }
}
