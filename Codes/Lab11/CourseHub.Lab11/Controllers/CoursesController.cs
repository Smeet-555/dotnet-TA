using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab11.Data;
using CourseHub.Lab11.Models;

namespace CourseHub.Lab11.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly CourseHubDbContext _context;

        public CoursesController(CourseHubDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> GetAll()
        {
            var courses = await _context.Courses
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetById(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null || course.IsDeleted)
                return NotFound();

            return Ok(course);
        }

        [HttpPost]
        public async Task<ActionResult<Course>> Post(Course course)
        {
            _context.Courses.Add(course);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = course.CourseId },
                course
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, Course course)
        {
            if (id != course.CourseId)
                return BadRequest();

            var existingCourse = await _context.Courses.FindAsync(id);

            if (existingCourse == null || existingCourse.IsDeleted)
                return NotFound();

            existingCourse.CourseCode = course.CourseCode;
            existingCourse.CourseTitle = course.CourseTitle;
            existingCourse.FacultyId = course.FacultyId;
            existingCourse.Credits = course.Credits;
            existingCourse.IsDeleted = course.IsDeleted;
            existingCourse.UpdatedAt = course.UpdatedAt;
            existingCourse.CreatedBy = course.CreatedBy;
            existingCourse.UpdatedBy = course.UpdatedBy;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null || course.IsDeleted)
                return NotFound();

            course.IsDeleted = true;
            course.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Lab 11 LINQ Exercises

        // Exercise 1: Retrieve all courses with all columns
        // Note: Existing GET /api/courses already performs this operation
        [HttpGet("linq/all-columns")]
        public async Task<ActionResult<IEnumerable<Course>>> GetCoursesWithAllColumns()
        {
            var courses = await _context.Courses
                .AsNoTracking()
                .ToListAsync();

            return Ok(courses);
        }

        // Exercise 2: Retrieve CourseCode and CourseTitle only
        [HttpGet("linq/code-title")]
        public async Task<ActionResult> GetCoursesCodeAndTitle()
        {
            var result = await _context.Courses
                .AsNoTracking()
                .Select(c => new
                {
                    c.CourseCode,
                    c.CourseTitle
                })
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 5: Courses with more than 3 credits
        [HttpGet("linq/credits-more-than-3")]
        public async Task<ActionResult> GetCoursesByCredits()
        {
            var result = await _context.Courses
                .AsNoTracking()
                .Where(c => c.Credits > 3)
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 6: Course title contains Programming
        [HttpGet("linq/title-contains-programming")]
        public async Task<ActionResult> GetCoursesTitleContainsProgramming()
        {
            var result = await _context.Courses
                .AsNoTracking()
                .Where(c => c.CourseTitle.Contains("Programming"))
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 7: Course code starts with 2401
        [HttpGet("linq/code-starts-2401")]
        public async Task<ActionResult> GetCoursesCodeStarts2401()
        {
            var result = await _context.Courses
                .AsNoTracking()
                .Where(c => c.CourseCode.StartsWith("2401"))
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 9: Courses ordered alphabetically
        [HttpGet("linq/title-ascending")]
        public async Task<ActionResult> GetCoursesTitleAscending()
        {
            var result = await _context.Courses
                .AsNoTracking()
                .OrderBy(c => c.CourseTitle)
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 13: Order Courses by Credits and CourseTitle
        [HttpGet("linq/credits-desc-title-asc")]
        public async Task<ActionResult> GetCoursesCreditsDescTitleAsc()
        {
            var result = await _context.Courses
                .AsNoTracking()
                .OrderByDescending(c => c.Credits)
                .ThenBy(c => c.CourseTitle)
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 14: Create DisplayName
        [HttpGet("linq/display-name")]
        public async Task<ActionResult> GetCoursesDisplayName()
        {
            var result = await _context.Courses
                .AsNoTracking()
                .Select(c => new
                {
                    DisplayName = c.CourseCode + " - " + c.CourseTitle
                })
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 19: Three most recently created non-deleted courses
        [HttpGet("linq/recent-three")]
        public async Task<ActionResult> GetRecentThreeCourses()
        {
            var result = await _context.Courses
                .AsNoTracking()
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAt)
                .Take(3)
                .Select(c => new
                {
                    c.CourseCode,
                    c.CourseTitle,
                    c.CreatedAt
                })
                .ToListAsync();

            return Ok(result);
        }

        // Lab 12 LINQ Exercises

        // Exercise 1: Count Total Non-Deleted Courses
        [HttpGet("linq/lab12/count-not-deleted")]
        public async Task<ActionResult> CountNotDeletedCourses()
        {
            var count = await _context.Courses
                .CountAsync(c => !c.IsDeleted);

            return Ok(new { count });
        }

        // Exercise 3: Total Credits Across All Courses
        [HttpGet("linq/lab12/total-credits")]
        public async Task<ActionResult> TotalCredits()
        {
            var totalCredits = await _context.Courses
                .SumAsync(c => c.Credits);

            return Ok(new { totalCredits });
        }

        // Exercise 6: Count Courses for Each Credits Value
        [HttpGet("linq/lab12/count-by-credits")]
        public async Task<ActionResult> CountByCredits()
        {
            var result = await _context.Courses
                .AsNoTracking()
                .GroupBy(c => c.Credits)
                .Select(g => new
                {
                    Credits = g.Key,
                    CourseCount = g.Count()
                })
                .OrderBy(x => x.Credits)
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 14: Courses Having More Than Two Assignments
        [HttpGet("linq/lab12/more-than-two-assignments")]
        public async Task<ActionResult> MoreThanTwoAssignments()
        {
            var grouped = await _context.Assignments
                .AsNoTracking()
                .Where(a => !a.IsDeleted)
                .GroupBy(a => a.CourseId)
                .Where(g => g.Count() > 2)
                .Select(g => new
                {
                    CourseId = g.Key,
                    AssignmentCount = g.Count()
                })
                .ToListAsync();

            var courseIds = grouped.Select(g => g.CourseId).ToList();

            var courses = await _context.Courses
                .AsNoTracking()
                .Where(c => courseIds.Contains(c.CourseId))
                .ToListAsync();

            var result = from g in grouped
                         join c in courses on g.CourseId equals c.CourseId
                         select new
                         {
                             c.CourseId,
                             c.CourseCode,
                             c.CourseTitle,
                             g.AssignmentCount
                         };

            return Ok(result.ToList());
        }

        // Exercise 15: Course Title with Faculty FullName
        [HttpGet("linq/lab12/course-faculty")]
        public async Task<ActionResult> CourseFaculty()
        {
            var result = await (
                from c in _context.Courses
                join u in _context.Users
                    on c.FacultyId equals u.UserId
                where !c.IsDeleted && !u.IsDeleted
                orderby u.FullName
                select new
                {
                    c.CourseTitle,
                    FacultyName = u.FullName
                }
            ).ToListAsync();

            return Ok(result);
        }

        // Exercise 18: Every Course with Assignment Titles
        [HttpGet("linq/lab12/courses-with-assignments")]
        public async Task<ActionResult> CoursesWithAssignments()
        {
            var result = await (
                from c in _context.Courses
                join a in _context.Assignments
                    on c.CourseId equals a.CourseId into assignments
                from a in assignments.DefaultIfEmpty()
                where !c.IsDeleted && (a == null || !a.IsDeleted)
                select new
                {
                    c.CourseId,
                    c.CourseTitle,
                    AssignmentTitle = a != null ? a.Title : null
                }
            ).ToListAsync();

            var grouped = result
                .GroupBy(x => new { x.CourseId, x.CourseTitle })
                .Select(g => new
                {
                    g.Key.CourseId,
                    g.Key.CourseTitle,
                    AssignmentTitles = g
                        .Where(x => x.AssignmentTitle != null)
                        .Select(x => x.AssignmentTitle)
                        .ToList()
                })
                .ToList();

            return Ok(grouped);
        }

        // Exercise 12: Check Any Past-Due Assignment and All Courses Have Credits of at Least 1
        [HttpGet("linq/lab12/any-all-check")]
        public async Task<ActionResult> AnyAllCheck()
        {
            var hasPastDueAssignment = await _context.Assignments
                .AnyAsync(a =>
                    !a.IsDeleted &&
                    a.DueDate < DateTime.UtcNow);

            var allCoursesHaveValidCredits = await _context.Courses
                .Where(c => !c.IsDeleted)
                .AllAsync(c => c.Credits >= 1);

            return Ok(new
            {
                hasPastDueAssignment,
                allCoursesHaveValidCredits
            });
        }
    }
}
