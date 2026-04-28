using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HotelBookingSystem.Services;
using HotelBookingSystem.DTO;
using HotelBookingSystem.Exceptions;
using System.Security.Claims;

namespace HotelBookingSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly IRoomService    _roomService;

    public BookingController(IBookingService bookingService, IRoomService roomService)
    {
        _bookingService = bookingService;
        _roomService    = roomService;
    }

    [HttpGet("user/{id}")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetBookingsByUser(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            return Unauthorized("Invalid token.");

        var currentUserId = int.Parse(userIdClaim.Value);
        var isAdmin       = User.IsInRole("Admin");

        if (!isAdmin && currentUserId != id)
            return Forbid();

        try
        {
            var bookings = await _bookingService.GetBookingsByUserAsync(id);
            return Ok(bookings);
        }
        catch (NotFoundException ex) { return NotFound(ex.Message); }
        catch (Exception ex)         { return BadRequest(ex.Message); }
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<BookingDto>> GetBookingById(int id)
    {
        try
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            return booking == null ? NotFound() : Ok(booking);
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetAllBookings()
    {
        try
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(bookings);
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<BookingDto>> CreateBooking([FromBody] BookingCreateDto dto)
    {
        try
        {
            var created = await _bookingService.CreateBookingAsync(dto);
            return CreatedAtAction(nameof(GetBookingById), new { id = created.Id }, created);
        }
        catch (NotFoundException ex)    { return NotFound(ex.Message); }
        catch (ConflictException ex)    { return Conflict(ex.Message); }
        catch (ConcurrencyException ex) { return Conflict(ex.Message); }
        catch (Exception ex)            { return BadRequest(ex.Message); }
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateBooking(int id, [FromBody] BookingDto dto)
    {
        if (id != dto.Id)
            return BadRequest("Booking ID mismatch.");

        try
        {
            await _bookingService.UpdateBookingAsync(dto);
            return NoContent();
        }
        catch (NotFoundException ex)    { return NotFound(ex.Message); }
        catch (ConcurrencyException ex) { return Conflict(ex.Message); }
        catch (Exception ex)            { return BadRequest(ex.Message); }
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> CancelBooking(int id)
    {
        try
        {
            await _bookingService.CancelBookingAsync(id);
            return NoContent();
        }
        catch (NotFoundException ex)    { return NotFound(ex.Message); }
        catch (BadRequestException ex)  { return BadRequest(ex.Message); }
        catch (ConcurrencyException ex) { return Conflict(ex.Message); }
        catch (Exception ex)            { return BadRequest(ex.Message); }
    }

    [HttpGet("available-rooms")]
    [Authorize]
    public async Task<IActionResult> GetAvailableRooms(string type, DateTime start, DateTime end)
    {
        try
        {
            var rooms = await _roomService.GetAvailableRoomsAsync(type, start, end);
            return Ok(rooms);
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
}