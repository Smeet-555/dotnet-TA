using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab10.Data;
using CourseHub.Lab10.Models;

namespace CourseHub.Lab10.Controllers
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
    }
}
