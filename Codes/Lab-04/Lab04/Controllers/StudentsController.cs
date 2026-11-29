using Microsoft.AspNetCore.Mvc;
using Lab04.Data;
using Lab04.Models;

namespace Lab04.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(StudentData.Students);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            foreach (Student student in StudentData.Students)
            {
                if (student.Id == id)
                {
                    return Ok(student);
                }
            }
            return NotFound("Student not found.");
        }

        [HttpGet("{id}/subjects")]
        public IActionResult GetStudentSubjects(int id)
        {
            foreach (Student student in StudentData.Students)
            {
                if (student.Id == id)
                {
                    return Ok(student.Subjects);
                }
            }
            return NotFound("Student not found.");
        }
    }
}
