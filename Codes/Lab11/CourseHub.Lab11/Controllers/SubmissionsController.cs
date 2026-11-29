using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab11.Data;
using CourseHub.Lab11.Models;

namespace CourseHub.Lab11.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubmissionsController : ControllerBase
    {
        private readonly CourseHubDbContext _context;

        public SubmissionsController(CourseHubDbContext context)
        {
            _context = context;
        }

        public class EvaluateSubmissionRequest
        {
            public int MarksObtained { get; set; }
            public string? Remarks { get; set; }
            public int GradedBy { get; set; }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Submission>>> GetAll()
        {
            var submissions = await _context.Submissions
                .Where(s => !s.IsDeleted)
                .ToListAsync();

            return Ok(submissions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Submission>> GetById(int id)
        {
            var submission = await _context.Submissions.FindAsync(id);

            if (submission == null || submission.IsDeleted)
                return NotFound();

            return Ok(submission);
        }

        [HttpPost]
        public async Task<ActionResult<Submission>> Post(Submission submission)
        {
            _context.Submissions.Add(submission);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = submission.SubmissionId },
                submission
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, Submission submission)
        {
            if (id != submission.SubmissionId)
                return BadRequest();

            var existingSubmission = await _context.Submissions.FindAsync(id);

            if (existingSubmission == null || existingSubmission.IsDeleted)
                return NotFound();

            existingSubmission.AssignmentId = submission.AssignmentId;
            existingSubmission.StudentId = submission.StudentId;
            existingSubmission.FilePath = submission.FilePath;
            existingSubmission.MarksObtained = submission.MarksObtained;
            existingSubmission.Remarks = submission.Remarks;
            existingSubmission.Status = submission.Status;
            existingSubmission.SubmittedAt = submission.SubmittedAt;
            existingSubmission.GradedAt = submission.GradedAt;
            existingSubmission.GradedBy = submission.GradedBy;
            existingSubmission.IsDeleted = submission.IsDeleted;
            existingSubmission.UpdatedAt = submission.UpdatedAt;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var submission = await _context.Submissions.FindAsync(id);

            if (submission == null || submission.IsDeleted)
                return NotFound();

            submission.IsDeleted = true;
            submission.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id:int}/evaluate")]
        public async Task<ActionResult> EvaluateSubmission(
            int id,
            [FromBody] EvaluateSubmissionRequest request)
        {
            var submission = await _context.Submissions.FindAsync(id);

            if (submission == null || submission.IsDeleted)
                return NotFound();

            var assignment = await _context.Assignments.FindAsync(submission.AssignmentId);
            if (assignment == null || assignment.IsDeleted)
                return NotFound("Assignment not found.");

            submission.MarksObtained = request.MarksObtained;
            submission.Remarks = request.Remarks;
            submission.GradedBy = request.GradedBy;
            submission.GradedAt = DateTime.UtcNow;
            submission.Status = "Graded";
            submission.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(submission);
        }

        [HttpPatch("{id:int}/status")]
        public async Task<ActionResult> ChangeSubmissionStatus(
            int id,
            [FromBody] string newStatus)
        {
            var submission = await _context.Submissions.FindAsync(id);

            if (submission == null || submission.IsDeleted)
                return NotFound();

            var allowedStatuses = new[] { "Pending", "Submitted", "Graded", "Late" };
            if (!allowedStatuses.Contains(newStatus))
                return BadRequest("Invalid status value.");

            submission.Status = newStatus;
            submission.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(submission);
        }

        // Lab 11 LINQ Exercises

        // Exercise 16: Distinct Submission Statuses
        [HttpGet("linq/distinct-statuses")]
        public async Task<ActionResult<IEnumerable<string>>> GetDistinctStatuses()
        {
            var result = await _context.Submissions
                .AsNoTracking()
                .Where(s => !s.IsDeleted)
                .Select(s => s.Status)
                .Distinct()
                .OrderBy(status => status)
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 17: Late or ungraded submissions
        [HttpGet("linq/late-or-ungraded")]
        public async Task<ActionResult> GetLateOrUngraded()
        {
            var result = await _context.Submissions
                .AsNoTracking()
                .Where(s =>
                    !s.IsDeleted &&
                    (s.Status == "Late" || s.MarksObtained == null))
                .Select(s => new
                {
                    s.SubmissionId,
                    s.Status,
                    s.MarksObtained
                })
                .ToListAsync();

            return Ok(result);
        }

        // Exercise 18: Top 5 highest-mark submissions
        [HttpGet("linq/top-five-marks")]
        public async Task<ActionResult> GetTopFiveMarks()
        {
            var result = await _context.Submissions
                .AsNoTracking()
                .Where(s =>
                    !s.IsDeleted &&
                    s.MarksObtained != null)
                .OrderByDescending(s => s.MarksObtained)
                .Take(5)
                .Select(s => new
                {
                    s.SubmissionId,
                    s.StudentId,
                    s.MarksObtained
                })
                .ToListAsync();

            return Ok(result);
        }

        // Lab 12 LINQ Exercises

        // Exercise 2: Count Late Submissions
        [HttpGet("linq/lab12/count-late")]
        public async Task<ActionResult> CountLate()
        {
            var count = await _context.Submissions
                .CountAsync(s => s.Status == "Late");

            return Ok(new { count });
        }

        // Exercise 8: Count Submissions for Each Status
        [HttpGet("linq/lab12/count-by-status")]
        public async Task<ActionResult> CountByStatus()
        {
            var result = await _context.Submissions
                .AsNoTracking()
                .Where(s => !s.IsDeleted)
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

        // Exercise 11: Average Marks of Graded Submissions
        [HttpGet("linq/lab12/average-graded-marks")]
        public async Task<ActionResult> AverageGradedMarks()
        {
            var query = _context.Submissions
                .Where(s =>
                    !s.IsDeleted &&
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

        // Exercise 19: Graded Submission Details
        [HttpGet("linq/lab12/graded-submission-details")]
        public async Task<ActionResult> GradedSubmissionDetails()
        {
            var result = await (
                from s in _context.Submissions
                join u in _context.Users
                    on s.StudentId equals u.UserId
                join a in _context.Assignments
                    on s.AssignmentId equals a.AssignmentId
                join c in _context.Courses
                    on a.CourseId equals c.CourseId
                where s.Status == "Graded" &&
                      !s.IsDeleted &&
                      !a.IsDeleted &&
                      !c.IsDeleted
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
    }
}
