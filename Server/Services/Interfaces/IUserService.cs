using HotelBookingSystem.Models;
using System;
using System.Collections.Generic;
using HotelBookingSystem.DTO;

namespace HotelBookingSystem.Services;
public interface IUserService
{
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto> RegisterUserAsync(UserCreateDto dto);
    Task<bool> UpdateUserAsync(UserDto dto);
    Task<bool> DeleteUserAsync(int id);
    Task<User?> GetEntityByEmailAsync(string email);
}
