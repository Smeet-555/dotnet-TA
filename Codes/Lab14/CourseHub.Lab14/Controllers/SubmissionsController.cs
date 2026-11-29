using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab14.Data;
using CourseHub.Lab14.Models;
using CourseHub.Lab14.Responses;

namespace CourseHub.Lab14.Controllers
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
        public async Task<ActionResult<ApiResponse<object>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? minScore = null,
            [FromQuery] int? maxScore = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = null)
        {
            const int maxPageSize = 100;

            if (pageNumber <= 0)
            {
                var badRequestResponse = ApiResponse<object>.CreateFailure(
                    "Page number must be greater than zero.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            if (pageSize <= 0)
            {
                var badRequestResponse = ApiResponse<object>.CreateFailure(
                    "Page size must be greater than zero.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            if (pageSize > maxPageSize)
                pageSize = maxPageSize;

            if (minScore.HasValue && maxScore.HasValue && minScore > maxScore)
            {
                var badRequestResponse = ApiResponse<object>.CreateFailure(
                    "minScore cannot be greater than maxScore.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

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

            var paginationData = new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data
            };

            var response = ApiResponse<object>.CreateSuccess(
                paginationData,
                "Submissions retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Submission>>> GetById(int id)
        {
            var submission = await _context.Submissions.FindAsync(id);

            if (submission == null || submission.IsDeleted)
            {
                var notFoundResponse = ApiResponse<Submission>.CreateFailure(
                    "Submission not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<Submission>.CreateSuccess(
                submission,
                "Submission retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<Submission>>> Post(Submission submission)
        {
            _context.Submissions.Add(submission);

            await _context.SaveChangesAsync();

            var response = ApiResponse<Submission>.CreateSuccess(
                submission,
                "Submission created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = submission.SubmissionId },
                response
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<Submission>>> UpdateById(int id, Submission submission)
        {
            if (id != submission.SubmissionId)
            {
                var badRequestResponse = ApiResponse<Submission>.CreateFailure(
                    "ID mismatch.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var existingSubmission = await _context.Submissions.FindAsync(id);

            if (existingSubmission == null || existingSubmission.IsDeleted)
            {
                var notFoundResponse = ApiResponse<Submission>.CreateFailure(
                    "Submission not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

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

            var response = ApiResponse<Submission>.CreateSuccess(
                existingSubmission,
                "Submission updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById(int id)
        {
            var submission = await _context.Submissions.FindAsync(id);

            if (submission == null || submission.IsDeleted)
            {
                var notFoundResponse = ApiResponse<object>.CreateFailure(
                    "Submission not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            submission.IsDeleted = true;
            submission.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var response = ApiResponse<object>.CreateSuccess(
                null,
                "Submission deleted successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

    }
}
