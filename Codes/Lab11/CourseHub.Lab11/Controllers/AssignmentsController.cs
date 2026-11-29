using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab11.Data;
using CourseHub.Lab11.Models;

namespace CourseHub.Lab11.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentsController : ControllerBase
    {
        private readonly CourseHubDbContext _context;

        public AssignmentsController(CourseHubDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Assignment>>> GetAll()
        {
            var assignments = await _context.Assignments
                .Where(a => !a.IsDeleted)
                .ToListAsync();

            return Ok(assignments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Assignment>> GetById(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);

            if (assignment == null || assignment.IsDeleted)
                return NotFound();

            return Ok(assignment);
        }

        [HttpPost]
        public async Task<ActionResult<Assignment>> Post(Assignment assignment)
        {
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var studentRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == "Student");

            if (studentRole == null)
                return StatusCode(500, "Student role not found.");

            var students = await _context.Users
                .Where(u => u.RoleId == studentRole.RoleId && !u.IsDeleted)
                .ToListAsync();

            var submissions = students.Select(student => new Submission
            {
                AssignmentId = assignment.AssignmentId,
                StudentId = student.UserId,
                FilePath = string.Empty,
                Status = "Pending",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            _context.Submissions.AddRange(submissions);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = assignment.AssignmentId },
                assignment
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, Assignment assignment)
        {
            if (id != assignment.AssignmentId)
                return BadRequest();

            var existingAssignment = await _context.Assignments.FindAsync(id);

            if (existingAssignment == null || existingAssignment.IsDeleted)
                return NotFound();

            existingAssignment.CourseId = assignment.CourseId;
            existingAssignment.Title = assignment.Title;
            existingAssignment.Description = assignment.Description;
            existingAssignment.DueDate = assignment.DueDate;
            existingAssignment.MaxMarks = assignment.MaxMarks;
            existingAssignment.IsDeleted = assignment.IsDeleted;
            existingAssignment.UpdatedAt = assignment.UpdatedAt;
            existingAssignment.CreatedBy = assignment.CreatedBy;
            existingAssignment.UpdatedBy = assignment.UpdatedBy;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);

            if (assignment == null || assignment.IsDeleted)
                return NotFound();

            assignment.IsDeleted = true;
            assignment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Lab 11 LINQ Exercises

        // Exercise 4: Retrieve Assignment Titles as strings
        [HttpGet("linq/titles")]
        public async Task<ActionResult<IEnumerable<string>>> GetAssignmentsTitles()
        {
            var result = await _context.Assignments
                .AsNoTracking()
                .Where(a => !a.IsDeleted)
                .Select(a => a.Title)
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 10: Assignments ordered by latest DueDate first
        [HttpGet("linq/latest-due-first")]
        public async Task<ActionResult> GetAssignmentsLatestDueFirst()
        {
            var result = await _context.Assignments
                .AsNoTracking()
                .Where(a => !a.IsDeleted)
                .OrderByDescending(a => a.DueDate)
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 12: Assignments due in the next 7 days
        [HttpGet("linq/due-next-seven-days")]
        public async Task<ActionResult> GetAssignmentsDueNextSevenDays()
        {
            var today = DateTime.UtcNow;
            var nextSevenDays = today.AddDays(7);

            var result = await _context.Assignments
                .AsNoTracking()
                .Where(a =>
                    !a.IsDeleted &&
                    a.DueDate >= today &&
                    a.DueDate <= nextSevenDays)
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 15: Calculate PassMarks
        [HttpGet("linq/pass-marks")]
        public async Task<ActionResult> GetAssignmentsPassMarks()
        {
            var result = await _context.Assignments
                .AsNoTracking()
                .Where(a => !a.IsDeleted)
                .Select(a => new
                {
                    a.Title,
                    a.MaxMarks,
                    PassMarks = a.MaxMarks * 0.4m
                })
                .ToListAsync();

            return Ok(result);
        }

        // Lab 12 LINQ Exercises

        // Exercise 4: Highest and Lowest MaxMarks
        [HttpGet("linq/lab12/min-max-marks")]
        public async Task<ActionResult> MinMaxMarks()
        {
            var highest = await _context.Assignments
                .AsNoTracking()
                .Select(a => (int?)a.MaxMarks)
                .MaxAsync();

            var lowest = await _context.Assignments
                .AsNoTracking()
                .Select(a => (int?)a.MaxMarks)
                .MinAsync();

            return Ok(new
            {
                highest,
                lowest
            });
        }

        // Exercise 5: Earliest and Latest DueDate for One Course
        [HttpGet("linq/lab12/due-date-range")]
        public async Task<ActionResult> DueDateRange([FromQuery] int courseId)
        {
            var assignments = await _context.Assignments
                .AsNoTracking()
                .Where(a => !a.IsDeleted && a.CourseId == courseId)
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

        // Exercise 9: Number of Assignments for Each Course
        [HttpGet("linq/lab12/count-by-course")]
        public async Task<ActionResult> CountByCourse()
        {
            var result = await _context.Assignments
                .AsNoTracking()
                .Where(a => !a.IsDeleted)
                .GroupBy(a => a.CourseId)
                .Select(g => new
                {
                    CourseId = g.Key,
                    AssignmentCount = g.Count()
                })
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 13: Average Marks for Each Assignment
        [HttpGet("linq/lab12/average-marks-by-assignment")]
        public async Task<ActionResult> AverageMarksByAssignment()
        {
            var grouped = await _context.Submissions
                .AsNoTracking()
                .Where(s =>
                    !s.IsDeleted &&
                    s.Status == "Graded" &&
                    s.MarksObtained.HasValue)
                .GroupBy(s => s.AssignmentId)
                .Select(g => new
                {
                    AssignmentId = g.Key,
                    AverageMarks = g.Average(s => s.MarksObtained)
                })
                .ToListAsync();

            var assignmentIds = grouped.Select(g => g.AssignmentId).ToList();

            var assignments = await _context.Assignments
                .AsNoTracking()
                .Where(a => assignmentIds.Contains(a.AssignmentId))
                .ToListAsync();

            var result = from g in grouped
                         join a in assignments on g.AssignmentId equals a.AssignmentId
                         select new
                         {
                             a.AssignmentId,
                             AssignmentTitle = a.Title,
                             g.AverageMarks
                         };

            return Ok(result.ToList());
        }

        // Exercise 16: Assignment Title with Course and Faculty Details
        [HttpGet("linq/lab12/assignment-course-faculty")]
        public async Task<ActionResult> AssignmentCourseFaculty()
        {
            var result = await (
                from a in _context.Assignments
                join c in _context.Courses
                    on a.CourseId equals c.CourseId
                join u in _context.Users
                    on c.FacultyId equals u.UserId
                where !a.IsDeleted &&
                      !c.IsDeleted &&
                      !u.IsDeleted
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

        // Exercise 17: Submission Summary for Each Assignment
        [HttpGet("linq/lab12/submission-summary")]
        public async Task<ActionResult> SubmissionSummary()
        {
            var assignments = await _context.Assignments
                .AsNoTracking()
                .Where(a => !a.IsDeleted)
                .Select(a => new
                {
                    a.AssignmentId,
                    AssignmentTitle = a.Title
                })
                .ToListAsync();

            var result = new List<object>();

            foreach (var assignment in assignments)
            {
                var submissions = await _context.Submissions
                    .AsNoTracking()
                    .Where(s => !s.IsDeleted && s.AssignmentId == assignment.AssignmentId)
                    .ToListAsync();

                var totalSubmissions = submissions.Count;
                var gradedCount = submissions.Count(s => s.Status == "Graded");
                var highestMarks = submissions
                    .Where(s => s.MarksObtained.HasValue)
                    .Select(s => s.MarksObtained)
                    .Max();

                result.Add(new
                {
                    assignment.AssignmentId,
                    assignment.AssignmentTitle,
                    totalSubmissions,
                    gradedCount,
                    highestMarks
                });
            }

            return Ok(result);
        }
    }
}
