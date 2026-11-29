using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab09.Data;
using CourseHub.Lab09.Models;

namespace CourseHub.Lab09.Controllers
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Submission>>> GetAll()
        {
            var submissions = await _context.Submissions.ToListAsync();

            return Ok(submissions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Submission>> GetById(int id)
        {
            var submission = await _context.Submissions.FindAsync(id);

            if (submission == null)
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

            if (existingSubmission == null)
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

            if (submission == null)
                return NotFound();

            _context.Submissions.Remove(submission);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
