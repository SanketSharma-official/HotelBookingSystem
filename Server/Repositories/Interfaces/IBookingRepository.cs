// namespace HotelBookingSystem.Repositories;

// using System.Collections;
// using HotelBookingSystem.Models;
using HotelBookingSystem.Models;
using System;
using System.Collections.Generic;
using HotelBookingSystem.Enums;

namespace HotelBookingSystem.Repositories;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(int id);

    Task<IEnumerable<Booking>> GetAllAsync();

    Task<IEnumerable<Booking>> GetByUserIdAsync(int userId);

    Task AddAsync(Booking booking);

    void Update(Booking booking);
    //no need for hard deletes for now
    // void Remove(Booking booking);

    Task<bool> ExistsOverlapAsync(int roomId, DateTime startDate, DateTime endDate);
}


