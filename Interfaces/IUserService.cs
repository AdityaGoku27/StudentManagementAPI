using StudentManagementAPI1.DTOs;

namespace StudentManagementAPI1.Interfaces;

public interface IUserService
{
    void Register(RegisterUserDto registerUserDto);

    string Login(LoginUserDto loginUserDto);
}
