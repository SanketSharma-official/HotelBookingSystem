namespace HotelBookingSystem.Repositories;

using HotelBookingSystem.Models;
using HotelBookingSystem.Data;
using Microsoft.EntityFrameworkCore;

public class RoomRepository : IRoomRepository
{
    private readonly AppDbContext _context;

    public RoomRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        return await _context.Rooms.FindAsync(id);
    }

    public async Task<Room?> GetByNumberAsync(string number)
    {
        return await _context.Rooms
            .FirstOrDefaultAsync(r => r.RoomNumber == number);
    }

    public async Task<IEnumerable<Room>> GetAllAsync()
    {
        return await _context.Rooms.ToListAsync();
    }

    public async Task<IEnumerable<Room>> GetByTypeAsync(string type)
    {
        return await _context.Rooms
            .Where(r => r.Type == type)
            .ToListAsync();
    }


    public async Task AddAsync(Room room)
    {
        await _context.Rooms.AddAsync(room);
    }

    
    // public void Update(Room room)
    // {
    //     _context.Entry(room).State = EntityState.Modified;
    // }

    
    // public void Delete(Room room)
    // {
    //     _context.Rooms.Remove(room);
    // }
}