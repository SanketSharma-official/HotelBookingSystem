using HotelBookingSystem.Models;
using System;
using System.Collections.Generic;
using HotelBookingSystem.Enums;
namespace HotelBookingSystem.Repositories;
public interface IRoomRepository
{
    Task<Room?> GetByIdAsync(int id);
    Task<Room?> GetByNumberAsync(string number);
    Task<IEnumerable<Room>> GetAllAsync();
    Task<IEnumerable<Room>> GetByTypeAsync(string type);
    Task AddAsync(Room room);
    // void Update(Room room);
    // void Delete(Room room);
}


