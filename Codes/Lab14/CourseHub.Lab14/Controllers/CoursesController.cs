using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab14.Data;
using CourseHub.Lab14.Models;
using CourseHub.Lab14.Responses;

namespace CourseHub.Lab14.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly CourseHubDbContext _context;

        public CoursesController(CourseHubDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<Course>>>> GetAll()
        {
            var courses = await _context.Courses
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            var response = ApiResponse<List<Course>>.CreateSuccess(
                courses,
                "Courses retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Course>>> GetById(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null || course.IsDeleted)
            {
                var notFoundResponse = ApiResponse<Course>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<Course>.CreateSuccess(
                course,
                "Course retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<Course>>> Post(Course course)
        {
            _context.Courses.Add(course);

            await _context.SaveChangesAsync();

            var response = ApiResponse<Course>.CreateSuccess(
                course,
                "Course created successfully.",
                StatusCodes.Status201Created
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = course.CourseId },
                response
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<Course>>> UpdateById(int id, Course course)
        {
            if (id != course.CourseId)
            {
                var badRequestResponse = ApiResponse<Course>.CreateFailure(
                    "ID mismatch.",
                    StatusCodes.Status400BadRequest
                );
                return BadRequest(badRequestResponse);
            }

            var existingCourse = await _context.Courses.FindAsync(id);

            if (existingCourse == null || existingCourse.IsDeleted)
            {
                var notFoundResponse = ApiResponse<Course>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            existingCourse.CourseCode = course.CourseCode;
            existingCourse.CourseTitle = course.CourseTitle;
            existingCourse.FacultyId = course.FacultyId;
            existingCourse.Credits = course.Credits;
            existingCourse.IsDeleted = course.IsDeleted;
            existingCourse.UpdatedAt = course.UpdatedAt;
            existingCourse.CreatedBy = course.CreatedBy;
            existingCourse.UpdatedBy = course.UpdatedBy;

            await _context.SaveChangesAsync();

            var response = ApiResponse<Course>.CreateSuccess(
                existingCourse,
                "Course updated successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteById(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null || course.IsDeleted)
            {
                var notFoundResponse = ApiResponse<object>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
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

    }
}
