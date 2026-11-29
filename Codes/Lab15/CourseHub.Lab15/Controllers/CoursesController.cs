using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab15.Data;
using CourseHub.Lab15.DTOs.Courses;
using CourseHub.Lab15.Models;
using CourseHub.Lab15.Responses;

namespace CourseHub.Lab15.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly CourseHubDbContext _context;
        private readonly IMapper _mapper;

        public CoursesController(CourseHubDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<CourseResponseDto>>>> GetAll()
        {
            var courses = await _context.Courses
                .Include(c => c.Faculty)
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            var courseDtos = _mapper.Map<List<CourseResponseDto>>(courses);

            var response = ApiResponse<List<CourseResponseDto>>.CreateSuccess(
                courseDtos,
                "Courses retrieved successfully.",
                StatusCodes.Status200OK
            );

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<CourseResponseDto>>> GetById(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseId == id && !c.IsDeleted);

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

        [HttpPost]
        public async Task<ActionResult<ApiResponse<CourseResponseDto>>> Post(CourseCreateDto courseCreateDto)
        {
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
                new { id = course.CourseId },
                response
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<CourseResponseDto>>> UpdateById(int id, CourseUpdateDto courseUpdateDto)
        {
            var existingCourse = await _context.Courses.FindAsync(id);

            if (existingCourse == null || existingCourse.IsDeleted)
            {
                var notFoundResponse = ApiResponse<CourseResponseDto>.CreateFailure(
                    "Course not found.",
                    StatusCodes.Status404NotFound
                );
                return NotFound(notFoundResponse);
            }

            _mapper.Map(courseUpdateDto, existingCourse);

            await _context.SaveChangesAsync();

            var courseWithFaculty = await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseId == id);

            var courseDto = _mapper.Map<CourseResponseDto>(courseWithFaculty);

            var response = ApiResponse<CourseResponseDto>.CreateSuccess(
                courseDto,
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
