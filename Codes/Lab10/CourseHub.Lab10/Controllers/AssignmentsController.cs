using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab10.Data;
using CourseHub.Lab10.Models;

namespace CourseHub.Lab10.Controllers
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
        public async Task<ActionResult<IEnumerable<Assignment>>> GetAll()
        {
            var assignments = await _context.Assignments
                .Where(a => !a.IsDeleted)
                .ToListAsync();

            return Ok(assignments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Assignment>> GetById(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);

            if (assignment == null || assignment.IsDeleted)
                return NotFound();

            return Ok(assignment);
        }

        [HttpPost]
        public async Task<ActionResult<Assignment>> Post(Assignment assignment)
        {
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();

            var studentRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == "Student");

            if (studentRole == null)
                return StatusCode(500, "Student role not found.");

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

            return CreatedAtAction(
                nameof(GetById),
                new { id = assignment.AssignmentId },
                assignment
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, Assignment assignment)
        {
            if (id != assignment.AssignmentId)
                return BadRequest();

            var existingAssignment = await _context.Assignments.FindAsync(id);

            if (existingAssignment == null || existingAssignment.IsDeleted)
                return NotFound();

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

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);

            if (assignment == null || assignment.IsDeleted)
                return NotFound();

            assignment.IsDeleted = true;
            assignment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
