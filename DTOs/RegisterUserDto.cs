using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI1.DTOs;

public class RegisterUserDto
{
    [Required]
    [StringLength(50)]
    public string Username { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [MinLength(6)]
    public string Password { get; set; }
}
