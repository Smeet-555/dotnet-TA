using CourseHub.Lab26.Models;

namespace CourseHub.Lab26.Repositories
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllAsync();
        Task<Course?> GetByIdAsync(int courseId);
        Task<Course?> GetByIdWithFacultyAsync(int courseId);
        Task<Course?> GetByCodeAsync(string code);
        Task<Course?> GetEntityByIdAsync(int courseId);
        Task<Course> AddAsync(Course course);
        Task SaveChangesAsync();
        Task<bool> DeleteAsync(int courseId);
        Task<bool> ExistsAsync(int courseId);
    }
}
