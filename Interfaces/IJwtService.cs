using StudentManagementAPI1.Models;
namespace StudentManagementAPI1.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
