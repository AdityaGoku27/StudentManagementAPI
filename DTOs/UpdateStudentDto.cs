using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI1.DTOs;

public class UpdateStudentDto
{
    [Required]
    [StringLength(50)]
    public string Name { get; set; }

    [Required]
    [StringLength(50)]
    public string Course { get; set; }
}
