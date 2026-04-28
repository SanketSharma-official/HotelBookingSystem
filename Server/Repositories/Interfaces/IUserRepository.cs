using HotelBookingSystem.Models;
using System;
using System.Collections.Generic;
using HotelBookingSystem.Enums;
namespace HotelBookingSystem.Repositories;
   public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetAllAsync();
    Task AddAsync(User user);
    void Update(User user);
    void Delete(User user);
    
}

