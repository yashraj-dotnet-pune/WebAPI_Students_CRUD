using StudentApi.Models;
using System.Collections.Generic;

namespace StudentApi.Repositories
{
    public interface IStudentRepository
    {
        IEnumerable<Student> GetAllStudents();
        Student GetStudentById(int id);
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        void UpdateCourse(int id, string course);
        void DeleteStudent(int id);
    }
}
