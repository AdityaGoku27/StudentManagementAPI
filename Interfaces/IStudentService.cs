using StudentManagementAPI1.DTOs;
using StudentManagementAPI1.Models;

namespace StudentManagementAPI1.Interfaces;

public interface IStudentService
{
    List<StudentDto> GetStudents(int page, int pageSize);
    StudentDto GetStudentById(int id);

    StudentDto CreateStudent(CreateStudentDto studentDto);
    StudentDto UpdateStudent(int id, UpdateStudentDto studentDto);
    string DeleteStudent(int id);
    
}
