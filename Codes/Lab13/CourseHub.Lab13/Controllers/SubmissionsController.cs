using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab13.Data;
using CourseHub.Lab13.Models;

namespace CourseHub.Lab13.Controllers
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
        public async Task<ActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? minScore = null,
            [FromQuery] int? maxScore = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = null)
        {
            const int maxPageSize = 100;

            if (pageNumber <= 0)
                return BadRequest("Page number must be greater than zero.");

            if (pageSize <= 0)
                return BadRequest("Page size must be greater than zero.");

            if (pageSize > maxPageSize)
                pageSize = maxPageSize;

            if (minScore.HasValue && maxScore.HasValue && minScore > maxScore)
                return BadRequest("minScore cannot be greater than maxScore.");

            var query = _context.Submissions
                .Where(s => !s.IsDeleted)
                .AsQueryable();

            if (minScore.HasValue || maxScore.HasValue)
            {
                query = query.Where(s => s.MarksObtained.HasValue);

                if (minScore.HasValue)
                {
                    query = query.Where(s => s.MarksObtained >= minScore.Value);
                }

                if (maxScore.HasValue)
                {
                    query = query.Where(s => s.MarksObtained <= maxScore.Value);
                }
            }

            var totalRecords = await query.CountAsync();

            query = sortBy?.ToLower() switch
            {
                "submissionid" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.SubmissionId)
                    : query.OrderBy(s => s.SubmissionId),
                "status" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.Status).ThenBy(s => s.SubmissionId)
                    : query.OrderBy(s => s.Status).ThenBy(s => s.SubmissionId),
                "submittedat" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.SubmittedAt).ThenBy(s => s.SubmissionId)
                    : query.OrderBy(s => s.SubmittedAt).ThenBy(s => s.SubmissionId),
                "marksobtained" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.MarksObtained).ThenBy(s => s.SubmissionId)
                    : query.OrderBy(s => s.MarksObtained).ThenBy(s => s.SubmissionId),
                _ => query.OrderBy(s => s.SubmissionId)
            };

            var skipRecords = (pageNumber - 1) * pageSize;
            var data = await query
                .Skip(skipRecords)
                .Take(pageSize)
                .ToListAsync();

            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            return Ok(new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data
            });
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

    }
}
