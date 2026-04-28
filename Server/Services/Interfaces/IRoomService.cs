using HotelBookingSystem.Models;
using System;
using System.Collections.Generic;
using HotelBookingSystem.DTO;
using HotelBookingSystem.Enums;
namespace HotelBookingSystem.Services;
 public interface IRoomService
{
    Task<RoomDto?> GetRoomByIdAsync(int id);
    Task<RoomDto?> GetRoomByNumberAsync(string number);
    Task<IEnumerable<RoomDto>> GetAllRoomsAsync();
    Task<IEnumerable<RoomDto>> GetRoomsByTypeAsync(string type);
    Task<RoomDto> AddRoomAsync(RoomCreateDto dto);
    // Task<bool> UpdateRoomAsync(RoomDto dto);
    // Task<bool> DeleteRoomAsync(int id);
    Task<IEnumerable<RoomDto>> GetAvailableRoomsAsync(string type, DateTime start, DateTime end);
}


