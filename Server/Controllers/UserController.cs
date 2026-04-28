using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HotelBookingSystem.Services;
using HotelBookingSystem.DTO;
using HotelBookingSystem.Exceptions;
using System.Security.Claims;

namespace HotelBookingSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
        => _userService = userService;

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers()
    {
        try
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<UserDto>> GetUserById(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            return Unauthorized();

        var currentUserId = int.Parse(userIdClaim.Value);
        var isAdmin       = User.IsInRole("Admin");

        if (!isAdmin && currentUserId != id)
            return Forbid();

        try
        {
            var user = await _userService.GetUserByIdAsync(id);
            return user == null ? NotFound() : Ok(user);
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UserDto dto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            return Unauthorized();

        var currentUserId = int.Parse(userIdClaim.Value);
        var isAdmin       = User.IsInRole("Admin");

        if (!isAdmin && currentUserId != id)
            return Forbid();

        if (id != dto.Id)
            return BadRequest("User ID mismatch.");

        try
        {
            await _userService.UpdateUserAsync(dto);
            return NoContent();
        }
        catch (NotFoundException ex)    { return NotFound(ex.Message); }
        catch (ConflictException ex)    { return Conflict(ex.Message); }
        catch (ConcurrencyException ex) { return Conflict(ex.Message); }
        catch (Exception ex)            { return BadRequest(ex.Message); }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        try
        {
            await _userService.DeleteUserAsync(id);
            return NoContent();
        }
        catch (NotFoundException ex) { return NotFound(ex.Message); }
        catch (Exception ex)         { return BadRequest(ex.Message); }
    }
}