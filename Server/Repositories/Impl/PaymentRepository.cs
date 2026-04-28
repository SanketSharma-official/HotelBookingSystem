namespace HotelBookingSystem.Repositories;

using HotelBookingSystem.Models;
using HotelBookingSystem.Data;
using Microsoft.EntityFrameworkCore;

public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _context;

    public PaymentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Payment?> GetByIdAsync(int id)
    {
        return await _context.Payments.FindAsync(id);
    }

    public async Task<IEnumerable<Payment>> GetAllAsync()
    {
        return await _context.Payments.ToListAsync();
    }

    public async Task AddAsync(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
    }


    public void Update(Payment payment)
    {
        _context.Payments.Update(payment);
    }

 
    public void Delete(Payment payment)
    {
        _context.Payments.Remove(payment);
    }
}