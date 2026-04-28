using Microsoft.AspNetCore.Mvc;
using HotelBookingSystem.Services;
using HotelBookingSystem.DTO;

namespace HotelBookingSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly JwtService _jwtService;

    public AuthController(IUserService userService, JwtService jwtService)
    {
        _userService = userService;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(UserCreateDto dto)
    {
        var user = await _userService.RegisterUserAsync(new UserCreateDto
        {
            Name = dto.Name,
            Email = dto.Email,
            PhoneNo = dto.PhoneNo,
            Password = dto.Password, // ❗ RAW PASSWORD ONLY
            Role = string.IsNullOrEmpty(dto.Role) ? "User" : dto.Role
        });

        return Ok(user);
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _userService.GetEntityByEmailAsync(dto.Email);

        if (user == null)
            return Unauthorized("Invalid email");

        bool isValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);

        if (!isValid)
            return Unauthorized("Invalid password");

        var token = _jwtService.GenerateToken(user);

        return Ok(new
        {
            token,
            user = new
            {
                user.Id,
                user.Name,
                user.Email,
                user.Role
            }
        });
    }
}