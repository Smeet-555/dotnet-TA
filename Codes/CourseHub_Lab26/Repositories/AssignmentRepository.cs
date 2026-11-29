using CourseHub.Lab26.Data;
using CourseHub.Lab26.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Lab26.Repositories
{
    public class AssignmentRepository : IAssignmentRepository
    {
        private readonly CourseHubDbContext _context;

        public AssignmentRepository(CourseHubDbContext context)
        {
            _context = context;
        }

        public async Task<(List<Assignment> Items, int TotalRecords)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            int? courseId,
            string? title)
        {
            var query = _context.Assignments
                .Include(a => a.Course)
                .Where(a => !a.IsDeleted)
                .AsQueryable();

            if (courseId.HasValue)
                query = query.Where(a => a.CourseId == courseId.Value);

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(a => a.Title.Contains(title.Trim()));

            var totalRecords = await query.CountAsync();

            query = sortBy?.ToLower() switch
            {
                "assignmentid" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.AssignmentId)
                    : query.OrderBy(a => a.AssignmentId),
                "title" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.Title).ThenBy(a => a.AssignmentId)
                    : query.OrderBy(a => a.Title).ThenBy(a => a.AssignmentId),
                "maxmarks" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.MaxMarks).ThenBy(a => a.AssignmentId)
                    : query.OrderBy(a => a.MaxMarks).ThenBy(a => a.AssignmentId),
                "duedate" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.DueDate).ThenBy(a => a.AssignmentId)
                    : query.OrderBy(a => a.DueDate).ThenBy(a => a.AssignmentId),
                "createdat" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.CreatedAt).ThenBy(a => a.AssignmentId)
                    : query.OrderBy(a => a.CreatedAt).ThenBy(a => a.AssignmentId),
                _ => query.OrderBy(a => a.AssignmentId)
            };

            var skipRecords = (pageNumber - 1) * pageSize;
            var data = await query.Skip(skipRecords).Take(pageSize).ToListAsync();

            return (data, totalRecords);
        }

        public async Task<Assignment?> GetByIdAsync(int assignmentId)
        {
            return await _context.Assignments.FindAsync(assignmentId);
        }

        public async Task<Assignment?> GetByIdWithCourseAsync(int assignmentId)
        {
            return await _context.Assignments
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.AssignmentId == assignmentId && !a.IsDeleted);
        }

        public async Task<Assignment?> GetEntityByIdAsync(int assignmentId)
        {
            return await _context.Assignments
                .FirstOrDefaultAsync(a => a.AssignmentId == assignmentId && !a.IsDeleted);
        }

        public async Task<Assignment> AddAsync(Assignment assignment)
        {
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();
            return assignment;
        }

        public async Task<List<Assignment>> AddRangeAsync(List<Assignment> assignments)
        {
            _context.Assignments.AddRange(assignments);
            await _context.SaveChangesAsync();
            return assignments;
        }

        public async Task<List<Assignment>> GetByIdsWithCourseAsync(List<int> ids)
        {
            return await _context.Assignments
                .Include(a => a.Course)
                .Where(a => ids.Contains(a.AssignmentId))
                .ToListAsync();
        }

        public async Task<List<Assignment>> GetByCourseIdAsync(int courseId)
        {
            return await _context.Assignments
                .Include(a => a.Course)
                .Where(a => a.CourseId == courseId && !a.IsDeleted)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int assignmentId)
        {
            var assignment = await _context.Assignments.FindAsync(assignmentId);
            if (assignment == null || assignment.IsDeleted) return false;

            assignment.IsDeleted = true;
            assignment.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int assignmentId)
        {
            return await _context.Assignments.AnyAsync(a => a.AssignmentId == assignmentId && !a.IsDeleted);
        }
    }
}
