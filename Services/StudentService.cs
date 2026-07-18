using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI1.Interfaces;
using StudentManagementAPI1.Models;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI1.Data;
using StudentManagementAPI1.DTOs;

namespace StudentManagementAPI1.Services;

public class StudentService : IStudentService
{
    private readonly AppDbContext _context;

    public StudentService(AppDbContext context)
    {
        _context = context;
    }

    public List<StudentDto> GetStudents(int page, int pageSize)
    {

        List<StudentDto> result = new List<StudentDto>();

        List<Student> students = _context.Students.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        foreach (Student student in students)
        {
            StudentDto dto = new StudentDto();

            dto.Id = student.Id;
            dto.Name = student.Name;
            dto.Course = student.Course;

            result.Add(dto);
        }
        return result;
    }

    public StudentDto GetStudentById(int id)
    {
        Student student = _context.Students.FirstOrDefault(student => student.Id == id);

        if (student == null)
        {
            return null;
        }

        StudentDto dto = new StudentDto();

        dto.Id = student.Id;
        dto.Name = student.Name;
        dto.Course = student.Course;

        return dto;
    }

    public StudentDto CreateStudent(CreateStudentDto studentDto)
    {
        Student student = new Student();

        student.Name = studentDto.Name;
        student.Course = studentDto.Course;

        _context.Students.Add(student);
        _context.SaveChanges();

        StudentDto dto = new StudentDto();

        dto.Id = student.Id;
        dto.Name = student.Name;
        dto.Course = student.Course;

        return dto;
    }

    public StudentDto UpdateStudent(int id, UpdateStudentDto studentDto)
    {
        Student student = _context.Students.FirstOrDefault(student => student.Id == id);

        if (student == null)
        {
            return null;
        }
        student.Name = studentDto.Name;
        student.Course = studentDto.Course;

        _context.SaveChanges();

        StudentDto dto = new StudentDto();

        dto.Id = student.Id;
        dto.Name = student.Name;
        dto.Course = student.Course;

        return dto;
    }

    public string DeleteStudent(int id)
    {
        Student student = _context.Students.FirstOrDefault(student => student.Id == id);

        if (student == null)
        {
            return "Student not found";
        }

        _context.Students.Remove(student);

        _context.SaveChanges();
        return "Student Deleted";
    }

}
