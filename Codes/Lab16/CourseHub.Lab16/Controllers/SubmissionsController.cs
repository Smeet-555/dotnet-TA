using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab16.Data;
using CourseHub.Lab16.DTOs.Submissions;
using CourseHub.Lab16.Models;
using CourseHub.Lab16.Responses;

namespace CourseHub.Lab16.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubmissionsController : ControllerBase
    {
        private readonly CourseHubDbContext _context;
        private readonly IMapper _mapper;

        public SubmissionsController(CourseHubDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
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

            // Custom validation: minScore cannot be greater than maxScore
            if (minScore.HasValue && maxScore.HasValue && minScore > maxScore)
            {
                ModelState.AddModelError(nameof(minScore), "Minimum score cannot be greater than maximum score.");
                ModelState.AddModelError(nameof(maxScore), "Maximum score cannot be less than minimum score.");
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var query = _context.Submissions
                .Include(s => s.Assignment)
                    .ThenInclude(a => a.Course)
                .Include(s => s.Student)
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

            var submissionDtos = _mapper.Map<List<SubmissionResponseDto>>(data);

            var paginationData = new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data = submissionDtos
            };

            var response = ApiResponse<object>.CreateSuccess(
                paginationData,
                "Submissions retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<SubmissionResponseDto>>> GetById([FromRoute] int id)
        {
            var submission = await _context.Submissions
                .Include(s => s.Assignment)
                    .ThenInclude(a => a.Course)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.SubmissionId == id && !s.IsDeleted);

            if (submission == null)
            {
                var notFoundResponse = ApiResponse<SubmissionResponseDto>.CreateFailure(
                    "Submission not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var submissionDto = _mapper.Map<SubmissionResponseDto>(submission);

            var response = ApiResponse<SubmissionResponseDto>.CreateSuccess(
                submissionDto,
                "Submission retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<SubmissionResponseDto>>> Post([FromBody] SubmissionCreateDto submissionCreateDto)
        {
            var submission = _mapper.Map<Submission>(submissionCreateDto);

            _context.Submissions.Add(submission);

            await _context.SaveChangesAsync();

            var submissionWithDetails = await _context.Submissions
                .Include(s => s.Assignment)
                    .ThenInclude(a => a.Course)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.SubmissionId == submission.SubmissionId);

            var submissionDto = _mapper.Map<SubmissionResponseDto>(submissionWithDetails);

            var response = ApiResponse<SubmissionResponseDto>.CreateSuccess(
                submissionDto,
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
        public async Task<ActionResult<ApiResponse<SubmissionResponseDto>>> UpdateById([FromRoute] int id, [FromBody] SubmissionUpdateDto submissionUpdateDto)
        {
            var existingSubmission = await _context.Submissions.FindAsync(id);

            if (existingSubmission == null || existingSubmission.IsDeleted)
            {
                var notFoundResponse = ApiResponse<SubmissionResponseDto>.CreateFailure(
                    "Submission not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            _mapper.Map(submissionUpdateDto, existingSubmission);

            await _context.SaveChangesAsync();

            var submissionWithDetails = await _context.Submissions
                .Include(s => s.Assignment)
                    .ThenInclude(a => a.Course)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.SubmissionId == id);

            var submissionDto = _mapper.Map<SubmissionResponseDto>(submissionWithDetails);

            var response = ApiResponse<SubmissionResponseDto>.CreateSuccess(
                submissionDto,
                "Submission updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById([FromRoute] int id)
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
