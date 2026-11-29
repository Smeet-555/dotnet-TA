using CourseHub.Lab26.Models;

namespace CourseHub.Lab26.Repositories
{
    public interface ISubmissionRepository
    {
        Task<(List<Submission> Items, int TotalRecords)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            int? assignmentId,
            int? studentId,
            string? status);

        Task<Submission?> GetByIdAsync(int submissionId);
        Task<Submission?> GetEntityByIdAsync(int submissionId);
        Task<List<Submission>> GetByAssignmentIdAsync(int assignmentId);
        Task<Submission> AddAsync(Submission submission);
        Task<Submission?> GetByIdWithDetailsAsync(int submissionId);
        Task SaveChangesAsync();
        Task<bool> DeleteAsync(int submissionId);
    }
}
