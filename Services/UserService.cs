using StudentManagementAPI1.Models;
using StudentManagementAPI1.DTOs;
using StudentManagementAPI1.Interfaces;
using StudentManagementAPI1.Data;
using Microsoft.AspNetCore.Identity;

namespace StudentManagementAPI1.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IJwtService _jwtService;

    public UserService(AppDbContext context, IPasswordHasher<User> passwordHasher, IJwtService jwtService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public void Register(RegisterUserDto registerUserDto)
    {
        User user = new User();

        user.Username = registerUserDto.Username;
        user.Email = registerUserDto.Email;
        user.Password = _passwordHasher.HashPassword(user, registerUserDto.Password);
        user.Role = "Student";

        _context.Users.Add(user);
        _context.SaveChanges();
    }

    public string Login(LoginUserDto loginUserDto)
    {
        User user = _context.Users.FirstOrDefault(user => user.Email == loginUserDto.Email);

        if (user == null)
        {
            throw new Exception("Invalid Email or Password"); 
        }

        PasswordVerificationResult result = _passwordHasher.VerifyHashedPassword(user, user.Password, loginUserDto.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            throw new Exception("Invalid Email or Password");
        }

        string token = _jwtService.GenerateToken(user);
        return token;
    }
}
