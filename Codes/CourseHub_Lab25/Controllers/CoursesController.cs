using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CourseHub.Lab25.DTOs.Assignments;
using CourseHub.Lab25.DTOs.Courses;
using CourseHub.Lab25.Responses;
using CourseHub.Lab25.Services;

namespace CourseHub.Lab25.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly IValidator<CourseCreateDto> _validator;
        private readonly IValidator<CourseUpdateDto> _updateValidator;
        private readonly IAuthorizationService _authorizationService;

        public CoursesController(
            ICourseService courseService,
            IValidator<CourseCreateDto> validator,
            IValidator<CourseUpdateDto> updateValidator,
            IAuthorizationService authorizationService)
        {
            _courseService = courseService;
            _validator = validator;
            _updateValidator = updateValidator;
            _authorizationService = authorizationService;
        }

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<CourseResponseDto>>>> GetAll([FromHeader(Name = "X-Client-Source")] string? clientSource = null)
        {
            var courses = await _courseService.GetAllCoursesAsync();

            var message = string.IsNullOrEmpty(clientSource)
                ? "Courses retrieved successfully."
                : $"Courses retrieved successfully for client: {clientSource}.";

            var response = ApiResponse<List<CourseResponseDto>>.CreateSuccess(
                courses,
                message,
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("{courseId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<CourseResponseDto>>> GetById([FromRoute] int courseId)
        {
            var courseDto = await _courseService.GetCourseByIdAsync(courseId);

            if (courseDto == null)
            {
                var notFoundResponse = ApiResponse<CourseResponseDto>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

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

            var createdCourse = await _courseService.CreateCourseAsync(courseCreateDto);

            var response = ApiResponse<CourseResponseDto>.CreateSuccess(
                createdCourse,
                "Course created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { courseId = createdCourse.CourseId },
                response
            );
        }

        [HttpPut("{courseId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<CourseResponseDto>>> UpdateById([FromRoute] int courseId, [FromBody] CourseUpdateDto courseUpdateDto)
        {
            var existingCourseEntity = await _courseService.GetCourseEntityByIdAsync(courseId);

            if (existingCourseEntity == null)
            {
                var notFoundResponse = ApiResponse<CourseResponseDto>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            // Enforce course ownership policy (Lab 23)
            var authorizationResult = await _authorizationService.AuthorizeAsync(User, existingCourseEntity, "CourseOwnership");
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

            var updatedCourse = await _courseService.UpdateCourseAsync(courseId, courseUpdateDto);

            var response = ApiResponse<CourseResponseDto>.CreateSuccess(
                updatedCourse,
                "Course updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpDelete("{courseId:int:min(1)}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById([FromRoute] int courseId)
        {
            var existingCourseEntity = await _courseService.GetCourseEntityByIdAsync(courseId);

            if (existingCourseEntity == null)
            {
                var notFoundResponse = ApiResponse<object>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            // Enforce course ownership policy (Lab 23)
            var authorizationResult = await _authorizationService.AuthorizeAsync(User, existingCourseEntity, "CourseOwnership");
            if (!authorizationResult.Succeeded)
            {
                var forbiddenResponse = ApiResponse<object>.CreateFailure(
                    "You do not have permission to delete this course.",
                    StatusCodes.Status403Forbidden
                );
                return StatusCode(StatusCodes.Status403Forbidden, forbiddenResponse);
            }

            await _courseService.DeleteCourseAsync(courseId);

            var response = ApiResponse<object>.CreateSuccess(
                null,
                "Course deleted successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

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

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("code/{code:regex(^[[0-9]][[0-9]][[0-9]][[0-9]][[A-Za-z]][[A-Za-z]][[0-9]][[0-9]][[0-9]]$)}")]
        public async Task<ActionResult<ApiResponse<CourseResponseDto>>> GetByCode([FromRoute] string code)
        {
            var courseDto = await _courseService.GetCourseByCodeAsync(code);

            if (courseDto == null)
            {
                var notFoundResponse = ApiResponse<CourseResponseDto>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<CourseResponseDto>.CreateSuccess(
                courseDto,
                "Course retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("{courseId:int:min(1)}/assignments")]
        public async Task<ActionResult<ApiResponse<List<AssignmentResponseDto>>>> GetCourseAssignments([FromRoute] int courseId)
        {
            var assignmentDtos = await _courseService.GetCourseAssignmentsAsync(courseId);

            if (assignmentDtos == null)
            {
                var notFoundResponse = ApiResponse<List<AssignmentResponseDto>>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<List<AssignmentResponseDto>>.CreateSuccess(
                assignmentDtos,
                "Assignments retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }
    }
}
