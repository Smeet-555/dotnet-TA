using CourseHub.Lab26.Models;

namespace CourseHub.Lab26.Repositories
{
    public interface IAssignmentRepository
    {
        Task<(List<Assignment> Items, int TotalRecords)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            int? courseId,
            string? title);

        Task<Assignment?> GetByIdAsync(int assignmentId);
        Task<Assignment?> GetByIdWithCourseAsync(int assignmentId);
        Task<Assignment?> GetEntityByIdAsync(int assignmentId);
        Task<Assignment> AddAsync(Assignment assignment);
        Task<List<Assignment>> AddRangeAsync(List<Assignment> assignments);
        Task<List<Assignment>> GetByIdsWithCourseAsync(List<int> ids);
        Task<List<Assignment>> GetByCourseIdAsync(int courseId);
        Task SaveChangesAsync();
        Task<bool> DeleteAsync(int assignmentId);
        Task<bool> ExistsAsync(int assignmentId);
    }
}
