using StudentManagementAPI1.Models;
using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI1.Interfaces;
using StudentManagementAPI1.Configuration;
using Microsoft.Extensions.Options;
using StudentManagementAPI1.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Cryptography.Xml;

namespace StudentManagementAPI1.Controllers;
[ApiController]
[Route("students")]
public class StudentController : ControllerBase
{
    private readonly IStudentService _studentService;
    private readonly BankSettings _bankSettings;

    public StudentController(IStudentService studentService, IOptions<BankSettings> bankSettings)
    {
        _studentService = studentService;
        _bankSettings = bankSettings.Value;
    }

    [HttpGet]
    public ActionResult<List<StudentDto>> GetStudents(int page = 1, int pageSize = 10)
    {
        List<StudentDto> students = _studentService.GetStudents(page, pageSize);

        return Ok(students);
    }

    [HttpGet("{id}")]
    public ActionResult<StudentDto> GetStudentById(int id)
    {
        StudentDto student = _studentService.GetStudentById(id);
        
        if (student == null)
        {
            return NotFound();
        }

        return Ok(student);
    }

    [HttpPost]
    public ActionResult<StudentDto> CreateStudent(CreateStudentDto studentDto)
    {
        StudentDto createdStudent = _studentService.CreateStudent(studentDto);

        return CreatedAtAction(nameof(GetStudentById), new { id = createdStudent.Id }, createdStudent);
    }

    [HttpPut("{id}")]
    public ActionResult<StudentDto> UpdateStudent(int id, UpdateStudentDto studentDto)
    {
        StudentDto updatedStudent = _studentService.UpdateStudent(id, studentDto);

        if (updatedStudent == null)
        {
            return NotFound();
        }
        return Ok(updatedStudent);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult DeleteStudent(int id)
    {
        string result = _studentService.DeleteStudent(id);

        if (result == "Student not found")
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("bank")]
    public string GetBankName()
    {
        return _bankSettings.BankName;
    }
}