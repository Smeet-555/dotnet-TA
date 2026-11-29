using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab14.Data;
using CourseHub.Lab14.Models;
using CourseHub.Lab14.Responses;

namespace CourseHub.Lab14.Controllers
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
                "Assignments retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Assignment>>> GetById(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);

            if (assignment == null || assignment.IsDeleted)
            {
                var notFoundResponse = ApiResponse<Assignment>.CreateFailure(
                    "Assignment not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<Assignment>.CreateSuccess(
                assignment,
                "Assignment retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<Assignment>>> Post(Assignment assignment)
        {
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var studentRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == "Student");

            if (studentRole == null)
            {
                var errorResponse = ApiResponse<Assignment>.CreateFailure(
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

            var response = ApiResponse<Assignment>.CreateSuccess(
                assignment,
                "Assignment created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = assignment.AssignmentId },
                response
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<Assignment>>> UpdateById(int id, Assignment assignment)
        {
            if (id != assignment.AssignmentId)
            {
                var badRequestResponse = ApiResponse<Assignment>.CreateFailure(
                    "ID mismatch.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var existingAssignment = await _context.Assignments.FindAsync(id);

            if (existingAssignment == null || existingAssignment.IsDeleted)
            {
                var notFoundResponse = ApiResponse<Assignment>.CreateFailure(
                    "Assignment not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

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

            var response = ApiResponse<Assignment>.CreateSuccess(
                existingAssignment,
                "Assignment updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);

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

    }
}
