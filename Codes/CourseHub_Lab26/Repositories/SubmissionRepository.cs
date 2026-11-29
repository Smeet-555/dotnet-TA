using CourseHub.Lab26.Data;
using CourseHub.Lab26.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Lab26.Repositories
{
    public class SubmissionRepository : ISubmissionRepository
    {
        private readonly CourseHubDbContext _context;

        public SubmissionRepository(CourseHubDbContext context)
        {
            _context = context;
        }

        public async Task<(List<Submission> Items, int TotalRecords)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            int? assignmentId,
            int? studentId,
            string? status)
        {
            var query = _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .Where(s => !s.IsDeleted)
                .AsQueryable();

            if (assignmentId.HasValue)
                query = query.Where(s => s.AssignmentId == assignmentId.Value);

            if (studentId.HasValue)
                query = query.Where(s => s.StudentId == studentId.Value);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(s => s.Status == status.Trim());

            var totalRecords = await query.CountAsync();

            query = sortBy?.ToLower() switch
            {
                "submissionid" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.SubmissionId)
                    : query.OrderBy(s => s.SubmissionId),
                "status" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.Status).ThenBy(s => s.SubmissionId)
                    : query.OrderBy(s => s.Status).ThenBy(s => s.SubmissionId),
                "marksobtained" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.MarksObtained).ThenBy(s => s.SubmissionId)
                    : query.OrderBy(s => s.MarksObtained).ThenBy(s => s.SubmissionId),
                "submittedat" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.SubmittedAt).ThenBy(s => s.SubmissionId)
                    : query.OrderBy(s => s.SubmittedAt).ThenBy(s => s.SubmissionId),
                "createdat" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.CreatedAt).ThenBy(s => s.SubmissionId)
                    : query.OrderBy(s => s.CreatedAt).ThenBy(s => s.SubmissionId),
                _ => query.OrderBy(s => s.SubmissionId)
            };

            var skipRecords = (pageNumber - 1) * pageSize;
            var data = await query.Skip(skipRecords).Take(pageSize).ToListAsync();

            return (data, totalRecords);
        }

        public async Task<Submission?> GetByIdAsync(int submissionId)
        {
            return await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.SubmissionId == submissionId && !s.IsDeleted);
        }

        public async Task<Submission?> GetEntityByIdAsync(int submissionId)
        {
            return await _context.Submissions.FindAsync(submissionId);
        }

        public async Task<Submission?> GetByIdWithDetailsAsync(int submissionId)
        {
            return await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.SubmissionId == submissionId);
        }

        public async Task<List<Submission>> GetByAssignmentIdAsync(int assignmentId)
        {
            return await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .Where(s => s.AssignmentId == assignmentId && !s.IsDeleted)
                .ToListAsync();
        }

        public async Task<Submission> AddAsync(Submission submission)
        {
            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();
            return submission;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int submissionId)
        {
            var submission = await _context.Submissions.FindAsync(submissionId);
            if (submission == null || submission.IsDeleted) return false;

            submission.IsDeleted = true;
            submission.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
