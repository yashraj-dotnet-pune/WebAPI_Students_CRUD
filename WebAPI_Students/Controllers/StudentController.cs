using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;
using StudentApi.Repositories;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repository;

        public StudentController(IStudentRepository repository)
        {
            _repository = repository;
        }

        // GET api/student/all
        [HttpGet("all/{dummy}")]
        public IActionResult GetAllStudents([FromRoute] string dummy)
        {
            var students = _repository.GetAllStudents();
            return Ok(students);
        }

        // GET api/student?id=1
        [HttpGet]
        public IActionResult GetStudentById([FromQuery] int id)
        {
            var student = _repository.GetStudentById(id);
            if (student == null)
                return NotFound();
            return Ok(student);
        }

        // POST api/student
        [HttpPost]
        public IActionResult AddStudent([FromBody] Student student)
        {
            _repository.AddStudent(student);
            return CreatedAtAction(nameof(GetStudentById), new { id = student.StudentId }, student);
        }

        // PUT api/student
        [HttpPut]
        public IActionResult UpdateStudent([FromBody] Student student)
        {
            var existing = _repository.GetStudentById(student.StudentId);
            if (existing == null)
                return NotFound();

            _repository.UpdateStudent(student);
            return NoContent();
        }

        // PATCH api/student/1/course
        [HttpPatch("{id}/course")]
        public IActionResult UpdateCourse(int id, [FromBody] string course)
        {
            var existing = _repository.GetStudentById(id);
            if (existing == null)
                return NotFound();

            _repository.UpdateCourse(id, course);
            return NoContent();
        }

        // DELETE api/student/1
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var existing = _repository.GetStudentById(id);
            if (existing == null)
                return NotFound();

            _repository.DeleteStudent(id);
            return NoContent();
        }
    }
}
