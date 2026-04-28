using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HotelBookingSystem.Services;
using HotelBookingSystem.DTO;
using HotelBookingSystem.Exceptions;

namespace HotelBookingSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomController(IRoomService roomService)
        => _roomService = roomService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetAllRooms()
    {
        try
        {
            var rooms = await _roomService.GetAllRoomsAsync();
            return Ok(rooms);
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RoomDto>> GetRoomById(int id)
    {
        try
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            return room == null ? NotFound() : Ok(room);
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpGet("number/{roomNumber}")]
    public async Task<ActionResult<RoomDto>> GetRoomByNumber(string roomNumber)
    {
        try
        {
            var room = await _roomService.GetRoomByNumberAsync(roomNumber);
            return room == null ? NotFound() : Ok(room);
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpGet("type/{type}")]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetRoomsByType(string type)
    {
        try
        {
            var rooms = await _roomService.GetRoomsByTypeAsync(type);
            return Ok(rooms);
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<RoomDto>> AddRoom([FromBody] RoomCreateDto dto)
    {
        try
        {
            var created = await _roomService.AddRoomAsync(dto);
            return CreatedAtAction(nameof(GetRoomById), new { id = created.Id }, created);
        }
        catch (ConflictException ex) { return Conflict(ex.Message); }
        catch (Exception ex)         { return BadRequest(ex.Message); }
    }

    // [HttpPut("{id}")]
    // [Authorize(Roles = "Admin")]
    // public async Task<IActionResult> UpdateRoom(int id, [FromBody] RoomDto dto)
    // {
    //     if (id != dto.Id)
    //         return BadRequest("Room ID mismatch.");

    //     try
    //     {
    //         await _roomService.UpdateRoomAsync(dto);
    //         return NoContent();
    //     }
    //     catch (NotFoundException ex)    { return NotFound(ex.Message); }
    //     catch (ConflictException ex)    { return Conflict(ex.Message); }
    //     catch (ConcurrencyException ex) { return Conflict(ex.Message); }
    //     catch (Exception ex)            { return BadRequest(ex.Message); }
    // }

    // [HttpDelete("{id}")]
    // [Authorize(Roles = "Admin")]
    // public async Task<IActionResult> DeleteRoom(int id)
    // {
    //     try
    //     {
    //         await _roomService.DeleteRoomAsync(id);
    //         return NoContent();
    //     }
    //     catch (NotFoundException ex) { return NotFound(ex.Message); }
    //     catch (Exception ex)         { return BadRequest(ex.Message); }
    // }
}