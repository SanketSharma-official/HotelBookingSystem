using HotelBookingSystem.Models;
using System;
using System.Collections.Generic;
using HotelBookingSystem.Enums;
namespace HotelBookingSystem.Repositories
{
   
   public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(int id);
    Task<IEnumerable<Payment>> GetAllAsync();
    Task AddAsync(Payment payment);
    void Update(Payment payment);
    void Delete(Payment payment);
}

}
