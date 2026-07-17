using StudentManagementAPI1.DTOs;
using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI1.Interfaces;

namespace StudentManagementAPI1.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterUserDto registerUserDto)
    {
        _userService.Register(registerUserDto);

        return Ok("User Registered Successfully");
    }

    [HttpPost("login")]
    public IActionResult Login(LoginUserDto loginUserDto)
    {
        string token = _userService.Login(loginUserDto);
        return Ok(token);
    }

}
