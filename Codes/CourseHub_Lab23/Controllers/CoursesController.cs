using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab23.Data;
using CourseHub.Lab23.DTOs.Courses;
using CourseHub.Lab23.DTOs.Assignments;
using CourseHub.Lab23.Models;
using CourseHub.Lab23.Responses;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;

namespace CourseHub.Lab23.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly CourseHubDbContext _context;
        private readonly IMapper _mapper;
        private readonly IValidator<CourseCreateDto> _validator;
        private readonly IValidator<CourseUpdateDto> _updateValidator;
        private readonly IAuthorizationService _authorizationService;

        public CoursesController(
            CourseHubDbContext context,
            IMapper mapper,
            IValidator<CourseCreateDto> validator,
            IValidator<CourseUpdateDto> updateValidator,
            IAuthorizationService authorizationService)
        {
            _context = context;
            _mapper = mapper;
            _validator = validator;
            _updateValidator = updateValidator;
            _authorizationService = authorizationService;
        }

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<CourseResponseDto>>>> GetAll([FromHeader(Name = "X-Client-Source")] string? clientSource = null)
        {
            var courses = await _context.Courses
                .Include(c => c.Faculty)
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            var courseDtos = _mapper.Map<List<CourseResponseDto>>(courses);

            var message = clientSource != null
                ? $"Courses retrieved successfully. Client source: {clientSource}"
                : "Courses retrieved successfully. Client source not provided.";

            var response = ApiResponse<List<CourseResponseDto>>.CreateSuccess(
                courseDtos,
                message,
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("{courseId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<CourseResponseDto>>> GetById([FromRoute] int courseId)
        {
            var course = await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseId == courseId && !c.IsDeleted);

            if (course == null)
            {
                var notFoundResponse = ApiResponse<CourseResponseDto>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var courseDto = _mapper.Map<CourseResponseDto>(course);

            var response = ApiResponse<CourseResponseDto>.CreateSuccess(
                courseDto,
                "Course retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<CourseResponseDto>>> Post([FromBody] CourseCreateDto courseCreateDto)
        {
            var validationResult = await _validator.ValidateAsync(courseCreateDto);

            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<CourseResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var course = _mapper.Map<Course>(courseCreateDto);

            _context.Courses.Add(course);

            await _context.SaveChangesAsync();

            var courseWithFaculty = await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseId == course.CourseId);

            var courseDto = _mapper.Map<CourseResponseDto>(courseWithFaculty);

            var response = ApiResponse<CourseResponseDto>.CreateSuccess(
                courseDto,
                "Course created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { courseId = course.CourseId },
                response
            );
        }

        [HttpPut("{courseId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<CourseResponseDto>>> UpdateById([FromRoute] int courseId, [FromBody] CourseUpdateDto courseUpdateDto)
        {
            var existingCourse = await _context.Courses.FindAsync(courseId);

            if (existingCourse == null || existingCourse.IsDeleted)
            {
                var notFoundResponse = ApiResponse<CourseResponseDto>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            // Enforce course ownership policy
            var authorizationResult = await _authorizationService.AuthorizeAsync(User, existingCourse, "CourseOwnership");
            if (!authorizationResult.Succeeded)
            {
                var forbiddenResponse = ApiResponse<CourseResponseDto>.CreateFailure(
                    "You do not have permission to modify this course.",
                    StatusCodes.Status403Forbidden
                );
                return StatusCode(StatusCodes.Status403Forbidden, forbiddenResponse);
            }

            var validationContext = new ValidationContext<CourseUpdateDto>(courseUpdateDto);
            validationContext.RootContextData["CurrentCourseId"] = courseId;

            var validationResult = await _updateValidator.ValidateAsync(validationContext);

            if (!validationResult.IsValid)
            {
                var badRequestResponse = ApiResponse<CourseResponseDto>.CreateFailure(
                    string.Join("; ", validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            _mapper.Map(courseUpdateDto, existingCourse);

            await _context.SaveChangesAsync();

            var courseWithFaculty = await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseId == courseId);

            var courseDto = _mapper.Map<CourseResponseDto>(courseWithFaculty);

            var response = ApiResponse<CourseResponseDto>.CreateSuccess(
                courseDto,
                "Course updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpDelete("{courseId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById([FromRoute] int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);

            if (course == null || course.IsDeleted)
            {
                var notFoundResponse = ApiResponse<object>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            // Enforce course ownership policy
            var authorizationResult = await _authorizationService.AuthorizeAsync(User, course, "CourseOwnership");
            if (!authorizationResult.Succeeded)
            {
                var forbiddenResponse = ApiResponse<object>.CreateFailure(
                    "You do not have permission to delete this course.",
                    StatusCodes.Status403Forbidden
                );
                return StatusCode(StatusCodes.Status403Forbidden, forbiddenResponse);
            }

            course.IsDeleted = true;
            course.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var response = ApiResponse<object>.CreateSuccess(
                null,
                "Course deleted successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        // POST /api/courses/form
        // Demonstrates [FromForm] binding for form-data
        [Authorize(Roles = "Admin,Faculty")]
        [HttpPost("form")]
        [Consumes("multipart/form-data", "application/x-www-form-urlencoded")]
        public ActionResult<ApiResponse<CourseCreateDto>> FormExample([FromForm] CourseCreateDto courseCreateDto)
        {
            if (!ModelState.IsValid)
            {
                var badRequestResponse = ApiResponse<CourseCreateDto>.CreateFailure(
                    "Invalid form data.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var response = ApiResponse<CourseCreateDto>.CreateSuccess(
                courseCreateDto,
                "Form binding successful. Form data received.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        // GET /api/courses/code/{code}
        // Course lookup by course code using regex constraint
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("code/{code:regex(^[[0-9]][[0-9]][[0-9]][[0-9]][[A-Za-z]][[A-Za-z]][[0-9]][[0-9]][[0-9]]$)}")]
        public async Task<ActionResult<ApiResponse<CourseResponseDto>>> GetByCode([FromRoute] string code)
        {
            var course = await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseCode == code && !c.IsDeleted);

            if (course == null)
            {
                var notFoundResponse = ApiResponse<CourseResponseDto>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var courseDto = _mapper.Map<CourseResponseDto>(course);

            var response = ApiResponse<CourseResponseDto>.CreateSuccess(
                courseDto,
                "Course retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        // GET /api/courses/{courseId}/assignments
        // Nested route for course assignments
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("{courseId:int:min(1)}/assignments")]
        public async Task<ActionResult<ApiResponse<List<AssignmentResponseDto>>>> GetCourseAssignments([FromRoute] int courseId)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == courseId && !c.IsDeleted);

            if (course == null)
            {
                var notFoundResponse = ApiResponse<List<AssignmentResponseDto>>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var assignments = await _context.Assignments
                .Include(a => a.Course)
                .Where(a => a.CourseId == courseId && !a.IsDeleted)
                .ToListAsync();

            var assignmentDtos = _mapper.Map<List<AssignmentResponseDto>>(assignments);

            var response = ApiResponse<List<AssignmentResponseDto>>.CreateSuccess(
                assignmentDtos,
                "Assignments retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

    }
}
