using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab09.Data;
using CourseHub.Lab09.Models;

namespace CourseHub.Lab09.Controllers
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
            var assignments = await _context.Assignments.ToListAsync();

            return Ok(assignments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Assignment>> GetById(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);

            if (assignment == null)
                return NotFound();

            return Ok(assignment);
        }

        [HttpPost]
        public async Task<ActionResult<Assignment>> Post(Assignment assignment)
        {
            _context.Assignments.Add(assignment);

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

            if (existingAssignment == null)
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

            if (assignment == null)
                return NotFound();

            _context.Assignments.Remove(assignment);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
