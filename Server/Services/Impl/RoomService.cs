using HotelBookingSystem.Models;
using HotelBookingSystem.Repositories;
using HotelBookingSystem.DTO;
using HotelBookingSystem.Enums;
using HotelBookingSystem.Data;
using HotelBookingSystem.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository    _repo;
    private readonly IBookingRepository _bookingRepo;
    private readonly AppDbContext       _context;

    public RoomService(
        IRoomRepository repo,
        IBookingRepository bookingRepo,
        AppDbContext context)
    {
        _repo        = repo;
        _bookingRepo = bookingRepo;
        _context     = context;
    }

    public async Task<RoomDto?> GetRoomByIdAsync(int id)
    {
        var room = await _repo.GetByIdAsync(id);
        return room == null ? null : Map(room);
    }

    public async Task<RoomDto?> GetRoomByNumberAsync(string number)
    {
        var room = await _repo.GetByNumberAsync(number);
        return room == null ? null : Map(room);
    }

    public async Task<IEnumerable<RoomDto>> GetAllRoomsAsync()
    {
        var rooms = await _repo.GetAllAsync();
        return rooms.Select(Map);
    }

    public async Task<IEnumerable<RoomDto>> GetRoomsByTypeAsync(string type)
    {
        var rooms = await _repo.GetByTypeAsync(type);
        return rooms.Select(Map);
    }

    public async Task<RoomDto> AddRoomAsync(RoomCreateDto dto)
    {
        var existing = await _repo.GetByNumberAsync(dto.RoomNumber);

        if (existing != null)
            throw new ConflictException($"Room number '{dto.RoomNumber}' already exists.");

        var room = new Room
        {
            RoomNumber = dto.RoomNumber,
            Type       = dto.Type,
            Price      = dto.Price
        };

        await _repo.AddAsync(room);
        await _context.SaveChangesAsync();

        return Map(room);
    }

    // public async Task<bool> UpdateRoomAsync(RoomDto dto)
    // {
    //     var room = await _repo.GetByIdAsync(dto.Id);

    //     if (room == null)
    //         throw new NotFoundException($"Room {dto.Id} not found.");

    //     var numberTaken = await _repo.GetByNumberAsync(dto.RoomNumber);

    //     if (numberTaken != null && numberTaken.Id != dto.Id)
    //         throw new ConflictException($"Room number '{dto.RoomNumber}' is already in use.");

    //     room.RoomNumber = dto.RoomNumber;
    //     room.Type       = dto.Type;
    //     room.Price      = dto.Price;

    //     _repo.Update(room);

    //     try
    //     {
    //         await _context.SaveChangesAsync();
    //         return true;
    //     }
    //     catch (DbUpdateConcurrencyException)
    //     {
    //         throw new ConcurrencyException("Room was modified by another user. Please retry.");
    //     }
    // }

    // public async Task<bool> DeleteRoomAsync(int id)
    // {
    //     var room = await _repo.GetByIdAsync(id);

    //     if (room == null)
    //         throw new NotFoundException($"Room {id} not found.");

    //     _repo.Delete(room);
    //     await _context.SaveChangesAsync();

    //     return true;
    // }

    public async Task<IEnumerable<RoomDto>> GetAvailableRoomsAsync(
        string type, DateTime start, DateTime end)
    {
        var rooms    = await _repo.GetByTypeAsync(type);
        var bookings = await _bookingRepo.GetAllAsync();

        var bookedRoomIds = bookings
            .Where(b => b.Status != BookingStatus.Cancelled
                     && b.StartDate < end
                     && start < b.EndDate)
            .Select(b => b.RoomId)
            .Distinct()
            .ToHashSet();

        return rooms
            .Where(r => !bookedRoomIds.Contains(r.Id))
            .Select(Map);
    }

    private static RoomDto Map(Room r) => new()
    {
        Id          = r.Id,
        RoomNumber  = r.RoomNumber,
        Type        = r.Type,
        Price       = r.Price,
        IsAvailable = true
    };
}