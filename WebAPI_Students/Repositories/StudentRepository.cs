using StudentApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentApi.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private static List<Student> _students = new List<Student>
        {
            new Student { StudentId = 1, Name = "Alice", Course = "Math" },
            new Student { StudentId = 2, Name = "Bob", Course = "Science" },
        };

        public IEnumerable<Student> GetAllStudents()
        {
            return _students;
        }

        public Student GetStudentById(int id)
        {
            return _students.FirstOrDefault(s => s.StudentId == id);
        }

        public void AddStudent(Student student)
        {
            _students.Add(student);
        }

        public void UpdateStudent(Student updatedStudent)
        {
            var student = GetStudentById(updatedStudent.StudentId);
            if (student != null)
            {
                student.Name = updatedStudent.Name;
                student.Course = updatedStudent.Course;
            }
        }

        public void UpdateCourse(int id, string course)
        {
            var student = GetStudentById(id);
            if (student != null)
            {
                student.Course = course;
            }
        }

        public void DeleteStudent(int id)
        {
            var student = GetStudentById(id);
            if (student != null)
            {
                _students.Remove(student);
            }
        }
    }
}
