using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab13.Data;
using CourseHub.Lab13.Models;

namespace CourseHub.Lab13.Controllers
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
        public async Task<ActionResult<IEnumerable<Course>>> GetAll()
        {
            var courses = await _context.Courses
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetById(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null || course.IsDeleted)
                return NotFound();

            return Ok(course);
        }

        [HttpPost]
        public async Task<ActionResult<Course>> Post(Course course)
        {
            _context.Courses.Add(course);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = course.CourseId },
                course
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, Course course)
        {
            if (id != course.CourseId)
                return BadRequest();

            var existingCourse = await _context.Courses.FindAsync(id);

            if (existingCourse == null || existingCourse.IsDeleted)
                return NotFound();

            existingCourse.CourseCode = course.CourseCode;
            existingCourse.CourseTitle = course.CourseTitle;
            existingCourse.FacultyId = course.FacultyId;
            existingCourse.Credits = course.Credits;
            existingCourse.IsDeleted = course.IsDeleted;
            existingCourse.UpdatedAt = course.UpdatedAt;
            existingCourse.CreatedBy = course.CreatedBy;
            existingCourse.UpdatedBy = course.UpdatedBy;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null || course.IsDeleted)
                return NotFound();

            course.IsDeleted = true;
            course.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
