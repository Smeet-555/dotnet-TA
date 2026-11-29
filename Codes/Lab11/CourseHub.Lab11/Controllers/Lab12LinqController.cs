using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab11.Data;

namespace CourseHub.Lab11.Controllers
{
    [ApiController]
    [Route("api/linq/lab12")]
    public class Lab12LinqController : ControllerBase
    {
        private readonly CourseHubDbContext _context;

        public Lab12LinqController(CourseHubDbContext context)
        {
            _context = context;
        }

        // Q1 – Count non-deleted Courses
        [HttpGet("courses/not-deleted/count")]
        public async Task<ActionResult> CountNotDeletedCourses()
        {
            var count = await _context.Courses
                .CountAsync(c => !c.IsDeleted);

            return Ok(new { count });
        }

        // Q2 – Count Late Submissions
        [HttpGet("submissions/late/count")]
        public async Task<ActionResult> CountLateSubmissions()
        {
            var count = await _context.Submissions
                .CountAsync(s => s.Status == "Late");

            return Ok(new { count });
        }

        // Q3 – Total Credits
        [HttpGet("courses/credits/total")]
        public async Task<ActionResult> TotalCredits()
        {
            var totalCredits = await _context.Courses
                .SumAsync(c => c.Credits);

            return Ok(new { totalCredits });
        }

        // Q4 – Highest and Lowest Assignment MaxMarks
        [HttpGet("assignments/max-marks")]
        public async Task<ActionResult> GetMinMaxMarks()
        {
            var highest = await _context.Assignments
                .Select(a => (int?)a.MaxMarks)
                .MaxAsync();

            var lowest = await _context.Assignments
                .Select(a => (int?)a.MaxMarks)
                .MinAsync();

            return Ok(new
            {
                highest,
                lowest
            });
        }

        // Q5 – Earliest and Latest DueDate for one Course
        [HttpGet("courses/{courseId}/assignments/due-dates")]
        public async Task<ActionResult> GetCourseAssignmentDueDates(int courseId)
        {
            var assignments = await _context.Assignments
                .Where(a => a.CourseId == courseId)
                .Select(a => a.DueDate)
                .ToListAsync();

            if (!assignments.Any())
            {
                return Ok(new
                {
                    earliest = (DateTime?)null,
                    latest = (DateTime?)null
                });
            }

            var earliest = assignments.Min();
            var latest = assignments.Max();

            return Ok(new
            {
                earliest,
                latest
            });
        }

        // Q6 – Count Courses for Each Credits Value
        [HttpGet("courses/count-by-credits")]
        public async Task<ActionResult> CountCoursesByCredits()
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

        // Q7 – Count Users for Each RoleId
        [HttpGet("users/count-by-role")]
        public async Task<ActionResult> CountUsersByRole()
        {
            var result = await _context.Users
                .AsNoTracking()
                .GroupBy(u => u.RoleId)
                .Select(g => new
                {
                    RoleId = g.Key,
                    UserCount = g.Count()
                })
                .OrderBy(x => x.RoleId)
                .ToListAsync();

            return Ok(result);
        }

        // Q8 – Count Submissions for Each Status
        [HttpGet("submissions/count-by-status")]
        public async Task<ActionResult> CountSubmissionsByStatus()
        {
            var result = await _context.Submissions
                .AsNoTracking()
                .GroupBy(s => s.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    SubmissionCount = g.Count()
                })
                .OrderBy(x => x.Status)
                .ToListAsync();

            return Ok(result);
        }

        // Q9 – Count Assignments for Each CourseId
        [HttpGet("assignments/count-by-course")]
        public async Task<ActionResult> CountAssignmentsByCourse()
        {
            var result = await _context.Assignments
                .AsNoTracking()
                .GroupBy(a => a.CourseId)
                .Select(g => new
                {
                    CourseId = g.Key,
                    AssignmentCount = g.Count()
                })
                .OrderBy(x => x.CourseId)
                .ToListAsync();

            return Ok(result);
        }

        // Q10 – Retrieve User FullName with RoleName
        [HttpGet("users-with-roles")]
        public async Task<ActionResult> GetUsersWithRoles()
        {
            var result = await (
                from u in _context.Users
                join r in _context.Roles
                    on u.RoleId equals r.RoleId
                select new
                {
                    u.FullName,
                    r.RoleName
                }
            ).ToListAsync();

            return Ok(result);
        }

        // Q11 – Average Marks of Graded Submissions
        [HttpGet("submissions/graded/average-marks")]
        public async Task<ActionResult> GetAverageGradedMarks()
        {
            var query = _context.Submissions
                .Where(s =>
                    s.Status == "Graded" &&
                    s.MarksObtained.HasValue);

            var hasAny = await query.AnyAsync();

            if (!hasAny)
            {
                return Ok(new { average = (decimal?)null });
            }

            var average = await query.AverageAsync(s => s.MarksObtained);

            return Ok(new { average });
        }

        // Q12 – Check Past-Due Assignments and Course Credits
        [HttpGet("assignments-and-courses/status-check")]
        public async Task<ActionResult> GetAssignmentsAndCoursesStatus()
        {
            var hasPastDueAssignment = await _context.Assignments
                .AnyAsync(a => a.DueDate < DateTime.UtcNow);

            var allCoursesHaveValidCredits = await _context.Courses
                .AllAsync(c => c.Credits >= 1);

            return Ok(new
            {
                hasPastDueAssignment,
                allCoursesHaveValidCredits
            });
        }

        // Q13 – Average Marks for Each Assignment
        [HttpGet("assignments/graded-average-marks")]
        public async Task<ActionResult> GetAverageMarksByAssignment()
        {
            var result = await _context.Submissions
                .AsNoTracking()
                .Where(s =>
                    s.Status == "Graded" &&
                    s.MarksObtained.HasValue)
                .GroupBy(s => s.AssignmentId)
                .Select(g => new
                {
                    AssignmentId = g.Key,
                    AverageMarks = g.Average(s => s.MarksObtained)
                })
                .OrderBy(x => x.AssignmentId)
                .ToListAsync();

            return Ok(result);
        }

        // Q14 – Courses Having More Than Two Assignments
        [HttpGet("courses/with-more-than-two-assignments")]
        public async Task<ActionResult> GetCoursesWithMoreThanTwoAssignments()
        {
            var grouped = await _context.Assignments
                .AsNoTracking()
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
                             c.CourseTitle,
                             g.AssignmentCount
                         };

            return Ok(result.ToList());
        }

        // Q15 – Course Title with Faculty FullName
        [HttpGet("courses-with-faculty")]
        public async Task<ActionResult> GetCoursesWithFaculty()
        {
            var result = await (
                from c in _context.Courses
                join u in _context.Users
                    on c.FacultyId equals u.UserId
                orderby u.FullName
                select new
                {
                    c.CourseTitle,
                    FacultyName = u.FullName
                }
            ).ToListAsync();

            return Ok(result);
        }

        // Q16 – Assignment Title with Course and Faculty Details
        [HttpGet("assignments-with-course-faculty")]
        public async Task<ActionResult> GetAssignmentsWithCourseFaculty()
        {
            var result = await (
                from a in _context.Assignments
                join c in _context.Courses
                    on a.CourseId equals c.CourseId
                join u in _context.Users
                    on c.FacultyId equals u.UserId
                select new
                {
                    AssignmentTitle = a.Title,
                    c.CourseTitle,
                    c.CourseCode,
                    FacultyName = u.FullName
                }
            ).ToListAsync();

            return Ok(result);
        }

        // Q17 – Assignment Submission Summary
        [HttpGet("assignments/submission-summary")]
        public async Task<ActionResult> GetAssignmentSubmissionSummary()
        {
            var result = await (
                from a in _context.Assignments
                join s in _context.Submissions
                    on a.AssignmentId equals s.AssignmentId into submissions
                from s in submissions.DefaultIfEmpty()
                group s by new { a.AssignmentId, a.Title } into g
                select new
                {
                    AssignmentId = g.Key.AssignmentId,
                    AssignmentTitle = g.Key.Title,
                    TotalSubmissions = g.Count(x => x != null),
                    GradedCount = g.Count(x => x != null && x.Status == "Graded"),
                    HighestMarks = g
                        .Where(x => x != null && x.MarksObtained.HasValue)
                        .Select(x => x.MarksObtained)
                        .Max()
                }
            ).ToListAsync();

            return Ok(result);
        }

        // Q18 – Every Course with Assignment Titles
        [HttpGet("courses-with-assignment-titles")]
        public async Task<ActionResult> GetCoursesWithAssignmentTitles()
        {
            var result = await (
                from c in _context.Courses
                join a in _context.Assignments
                    on c.CourseId equals a.CourseId into assignments
                from a in assignments.DefaultIfEmpty()
                select new
                {
                    c.CourseId,
                    c.CourseTitle,
                    AssignmentTitle = a != null ? a.Title : null
                }
            ).ToListAsync();

            return Ok(result);
        }

        // Q19 – Graded Submission Student and Course Details
        [HttpGet("submissions/graded-details")]
        public async Task<ActionResult> GetGradedSubmissionDetails()
        {
            var result = await (
                from s in _context.Submissions
                join u in _context.Users
                    on s.StudentId equals u.UserId
                join a in _context.Assignments
                    on s.AssignmentId equals a.AssignmentId
                join c in _context.Courses
                    on a.CourseId equals c.CourseId
                where s.Status == "Graded"
                select new
                {
                    StudentName = u.FullName,
                    AssignmentTitle = a.Title,
                    c.CourseTitle,
                    s.MarksObtained
                }
            ).ToListAsync();

            return Ok(result);
        }

        // Q20 – Faculty Course Count and Submission Count
        [HttpGet("faculty/course-submission-summary")]
        public async Task<ActionResult> GetFacultyCourseSubmissionSummary()
        {
            var faculty = await (
                from u in _context.Users
                join r in _context.Roles
                    on u.RoleId equals r.RoleId
                where r.RoleName == "Faculty"
                select new
                {
                    FacultyId = u.UserId,
                    FacultyName = u.FullName
                }
            ).ToListAsync();

            var result = new List<object>();

            foreach (var f in faculty)
            {
                var courseCount = await _context.Courses
                    .CountAsync(c => c.FacultyId == f.FacultyId);

                var courseIds = await _context.Courses
                    .Where(c => c.FacultyId == f.FacultyId)
                    .Select(c => c.CourseId)
                    .ToListAsync();

                var assignmentIds = await _context.Assignments
                    .Where(a => courseIds.Contains(a.CourseId))
                    .Select(a => a.AssignmentId)
                    .ToListAsync();

                var submissionCount = await _context.Submissions
                    .CountAsync(s => assignmentIds.Contains(s.AssignmentId));

                result.Add(new
                {
                    f.FacultyId,
                    f.FacultyName,
                    CourseCount = courseCount,
                    SubmissionCount = submissionCount
                });
            }

            return Ok(result);
        }
    }
}
