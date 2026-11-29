using System.Collections.Generic;
using System.Threading.Tasks;
using CourseHub.Lab25.DTOs.Assignments;
using CourseHub.Lab25.DTOs.Courses;
using CourseHub.Lab25.Models;

namespace CourseHub.Lab25.Services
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
