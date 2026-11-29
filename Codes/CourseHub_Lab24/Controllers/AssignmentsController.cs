using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab24.Data;
using CourseHub.Lab24.DTOs.Assignments;
using CourseHub.Lab24.Models;
using CourseHub.Lab24.Responses;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;

namespace CourseHub.Lab24.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentsController : ControllerBase
    {
        private readonly CourseHubDbContext _context;
        private readonly IMapper _mapper;
        private readonly IValidator<AssignmentCreateDto> _validator;
        private readonly IValidator<AssignmentUpdateDto> _updateValidator;
        private readonly IValidator<BulkAssignmentRequestDto> _bulkValidator;

        public AssignmentsController(CourseHubDbContext context, IMapper mapper, IValidator<AssignmentCreateDto> validator, IValidator<AssignmentUpdateDto> updateValidator, IValidator<BulkAssignmentRequestDto> bulkValidator)
        {
            _context = context;
            _mapper = mapper;
            _validator = validator;
            _updateValidator = updateValidator;
            _bulkValidator = bulkValidator;
        }

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? status = null,
            [FromQuery] int? courseId = null,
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

            var query = _context.Assignments
                .Include(a => a.Course)
                .Where(a => !a.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                var statusLower = status.ToLower();
                if (statusLower == "upcoming")
                {
                    query = query.Where(a => a.DueDate >= DateTime.UtcNow);
                }
                else if (statusLower == "overdue")
                {
                    query = query.Where(a => a.DueDate < DateTime.UtcNow);
                }
                else
                {
                    var badRequestResponse = ApiResponse<object>.CreateFailure(
                        "Invalid status value. Use 'Upcoming' or 'Overdue'.",
                        StatusCodes.Status400BadRequest
                    );
                    return BadRequest(badRequestResponse);
                }
            }

            if (courseId.HasValue)
            {
                query = query.Where(a => a.CourseId == courseId.Value);
            }

            var totalRecords = await query.CountAsync();

            query = sortBy?.ToLower() switch
            {
                "assignmentid" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.AssignmentId)
                    : query.OrderBy(a => a.AssignmentId),
                "title" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.Title).ThenBy(a => a.AssignmentId)
                    : query.OrderBy(a => a.Title).ThenBy(a => a.AssignmentId),
                "duedate" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.DueDate).ThenBy(a => a.AssignmentId)
                    : query.OrderBy(a => a.DueDate).ThenBy(a => a.AssignmentId),
                "maxmarks" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.MaxMarks).ThenBy(a => a.AssignmentId)
                    : query.OrderBy(a => a.MaxMarks).ThenBy(a => a.AssignmentId),
                "createdat" => sortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(a => a.CreatedAt).ThenBy(a => a.AssignmentId)
                    : query.OrderBy(a => a.CreatedAt).ThenBy(a => a.AssignmentId),
                _ => query.OrderBy(a => a.AssignmentId)
            };

            var skipRecords = (pageNumber - 1) * pageSize;
            var data = await query
                .Skip(skipRecords)
                .Take(pageSize)
                .ToListAsync();

            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            var assignmentDtos = _mapper.Map<List<AssignmentResponseDto>>(data);

            var paginationData = new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data = assignmentDtos
            };

            var response = ApiResponse<object>.CreateSuccess(
                paginationData,
                "Assignments retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("{assignmentId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<AssignmentResponseDto>>> GetById([FromRoute] int assignmentId)
        {
            var assignment = await _context.Assignments
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.AssignmentId == assignmentId && !a.IsDeleted);

            if (assignment == null)
            {
                var notFoundResponse = ApiResponse<AssignmentResponseDto>.CreateFailure(
                    "Assignment not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var assignmentDto = _mapper.Map<AssignmentResponseDto>(assignment);

            var response = ApiResponse<AssignmentResponseDto>.CreateSuccess(
                assignmentDto,
                "Assignment retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<AssignmentResponseDto>>> Post([FromBody] AssignmentCreateDto assignmentCreateDto)
        {
            var validationResult = await _validator.ValidateAsync(assignmentCreateDto);

            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<AssignmentResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var assignment = _mapper.Map<Assignment>(assignmentCreateDto);

            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var studentRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == "Student");

            if (studentRole == null)
            {
                var errorResponse = ApiResponse<AssignmentResponseDto>.CreateFailure(
                    "Student role not found.",
                    StatusCodes.Status500InternalServerError
                );
                return StatusCode(500, errorResponse);
            }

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

            var assignmentWithCourse = await _context.Assignments
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.AssignmentId == assignment.AssignmentId);

            var assignmentDto = _mapper.Map<AssignmentResponseDto>(assignmentWithCourse);

            var response = ApiResponse<AssignmentResponseDto>.CreateSuccess(
                assignmentDto,
                "Assignment created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { assignmentId = assignment.AssignmentId },
                response
            );
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpPut("{assignmentId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<AssignmentResponseDto>>> UpdateById([FromRoute] int assignmentId, [FromBody] AssignmentUpdateDto assignmentUpdateDto)
        {
            var existingAssignment = await _context.Assignments.FindAsync(assignmentId);

            if (existingAssignment == null || existingAssignment.IsDeleted)
            {
                var notFoundResponse = ApiResponse<AssignmentResponseDto>.CreateFailure(
                    "Assignment not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var validationResult = await _updateValidator.ValidateAsync(assignmentUpdateDto);

            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<AssignmentResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            _mapper.Map(assignmentUpdateDto, existingAssignment);

            await _context.SaveChangesAsync();

            var assignmentWithCourse = await _context.Assignments
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.AssignmentId == assignmentId);

            var assignmentDto = _mapper.Map<AssignmentResponseDto>(assignmentWithCourse);

            var response = ApiResponse<AssignmentResponseDto>.CreateSuccess(
                assignmentDto,
                "Assignment updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpDelete("{assignmentId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById([FromRoute] int assignmentId)
        {
            var assignment = await _context.Assignments.FindAsync(assignmentId);

            if (assignment == null || assignment.IsDeleted)
            {
                var notFoundResponse = ApiResponse<object>.CreateFailure(
                    "Assignment not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            assignment.IsDeleted = true;
            assignment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var response = ApiResponse<object>.CreateSuccess(
                null,
                "Assignment deleted successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpPost("validate-bulk")]
        public async Task<ActionResult<ApiResponse<object>>> ValidateBulk([FromBody] BulkAssignmentRequestDto bulkRequest)
        {
            var validationResult = await _bulkValidator.ValidateAsync(bulkRequest);

            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<object>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var response = ApiResponse<object>.CreateSuccess(
                bulkRequest,
                "Bulk assignment validation passed.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

    }
}
