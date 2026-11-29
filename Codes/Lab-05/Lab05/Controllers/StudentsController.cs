using Microsoft.AspNetCore.Mvc;
using Lab05.Data;
using Lab05.Models;

namespace Lab05.Controllers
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
            if (id <= 0)
            {
                return BadRequest("Invalid student ID.");
            }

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
            if (id <= 0)
            {
                return BadRequest("Invalid student ID.");
            }

            foreach (Student student in StudentData.Students)
            {
                if (student.Id == id)
                {
                    return Ok(student.Subjects);
                }
            }
            return NotFound("Student not found.");
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            if (student == null || student.Id <= 0 || string.IsNullOrEmpty(student.Name) || student.Subjects == null)
            {
                return BadRequest("Invalid student details.");
            }

            foreach (Subject subject in student.Subjects)
            {
                if (subject.Id <= 0 || string.IsNullOrEmpty(subject.Name))
                {
                    return BadRequest("Invalid student details.");
                }
            }

            foreach (Student existingStudent in StudentData.Students)
            {
                if (existingStudent.Id == student.Id)
                {
                    return Conflict("Student with this ID already exists.");
                }
            }

            StudentData.Students.Add(student);
            return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid student ID.");
            }

            if (student == null || student.Id <= 0 || string.IsNullOrEmpty(student.Name) || student.Subjects == null)
            {
                return BadRequest("Invalid student details.");
            }

            if (student.Id != id)
            {
                return BadRequest("Student ID mismatch.");
            }

            int index = -1;
            for (int i = 0; i < StudentData.Students.Count; i++)
            {
                if (StudentData.Students[i].Id == id)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                return NotFound("Student not found.");
            }

            StudentData.Students[index].Name = student.Name;
            StudentData.Students[index].Subjects = student.Subjects;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid student ID.");
            }

            int index = -1;
            for (int i = 0; i < StudentData.Students.Count; i++)
            {
                if (StudentData.Students[i].Id == id)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                return NotFound("Student not found.");
            }

            StudentData.Students.RemoveAt(index);
            return NoContent();
        }
    }
}
