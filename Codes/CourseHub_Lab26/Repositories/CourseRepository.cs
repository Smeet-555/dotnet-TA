using CourseHub.Lab26.Data;
using CourseHub.Lab26.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.Lab26.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly CourseHubDbContext _context;

        public CourseRepository(CourseHubDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetAllAsync()
        {
            return await _context.Courses
                .Include(c => c.Faculty)
                .Where(c => !c.IsDeleted)
                .ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int courseId)
        {
            return await _context.Courses.FindAsync(courseId);
        }

        public async Task<Course?> GetByIdWithFacultyAsync(int courseId)
        {
            return await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseId == courseId && !c.IsDeleted);
        }

        public async Task<Course?> GetByCodeAsync(string code)
        {
            return await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseCode == code && !c.IsDeleted);
        }

        public async Task<Course?> GetEntityByIdAsync(int courseId)
        {
            return await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == courseId && !c.IsDeleted);
        }

        public async Task<Course> AddAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null || course.IsDeleted) return false;

            course.IsDeleted = true;
            course.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int courseId)
        {
            return await _context.Courses.AnyAsync(c => c.CourseId == courseId && !c.IsDeleted);
        }
    }
}
