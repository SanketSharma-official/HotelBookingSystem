using HotelBookingSystem.Models;
using HotelBookingSystem.Repositories;
using HotelBookingSystem.DTO;
using HotelBookingSystem.Enums;
using HotelBookingSystem.Data;
using HotelBookingSystem.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace HotelBookingSystem.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepo;
    private readonly IBookingRepository _bookingRepo;
    private readonly AppDbContext       _context;

    public PaymentService(
        IPaymentRepository paymentRepo,
        IBookingRepository bookingRepo,
        AppDbContext context)
    {
        _paymentRepo = paymentRepo;
        _bookingRepo = bookingRepo;
        _context     = context;
    }

    public async Task<PaymentDto> ProcessPaymentAsync(int bookingId)
    {
        await using var tx = await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable);

        try
        {
            var booking = await _bookingRepo.GetByIdAsync(bookingId);

            if (booking == null)
                throw new NotFoundException($"Booking {bookingId} not found.");

            if (booking.Status == BookingStatus.Cancelled)
                throw new BadRequestException("Cannot pay for a cancelled booking.");

            if (booking.Status == BookingStatus.Confirmed)
                throw new BadRequestException("Booking has already been paid.");

            if (booking.TotalPrice <= 0)
                throw new BadRequestException("Booking has no valid price.");

            var payment = new Payment
            {
                BookingId = booking.Id,
                Amount    = booking.TotalPrice,
                Status    = PaymentStatus.Success
            };

            await _paymentRepo.AddAsync(payment);

            booking.Status = BookingStatus.Confirmed;
            _bookingRepo.Update(booking);

            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return MapToDto(payment);
        }
        catch (NotFoundException)   { await tx.RollbackAsync(); throw; }
        catch (BadRequestException) { await tx.RollbackAsync(); throw; }
        catch (DbUpdateConcurrencyException)
        {
            await tx.RollbackAsync();
            throw new ConcurrencyException("Payment conflict detected. Please retry.");
        }
        catch (Exception)
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<PaymentDto> RefundPaymentAsync(int paymentId)
    {
        await using var tx = await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable);

        try
        {
            var payment = await _paymentRepo.GetByIdAsync(paymentId);

            if (payment == null)
                throw new NotFoundException($"Payment {paymentId} not found.");

            if (payment.Status != PaymentStatus.Success)
                throw new BadRequestException("Only successful payments can be refunded.");

            payment.Status = PaymentStatus.Refunded;
            _paymentRepo.Update(payment);

            var booking = await _bookingRepo.GetByIdAsync(payment.BookingId);

            if (booking == null)
                throw new NotFoundException($"Booking {payment.BookingId} not found.");

            booking.Status = BookingStatus.Cancelled;
            _bookingRepo.Update(booking);

            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return MapToDto(payment);
        }
        catch (NotFoundException)   { await tx.RollbackAsync(); throw; }
        catch (BadRequestException) { await tx.RollbackAsync(); throw; }
        catch (DbUpdateConcurrencyException)
        {
            await tx.RollbackAsync();
            throw new ConcurrencyException("Refund conflict detected. Please retry.");
        }
        catch (Exception)
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync()
    {
        var payments = await _paymentRepo.GetAllAsync();
        return payments.Select(MapToDto);
    }

    public async Task<PaymentDto?> GetPaymentByIdAsync(int id)
    {
        var payment = await _paymentRepo.GetByIdAsync(id);
        return payment == null ? null : MapToDto(payment);
    }

    private static PaymentDto MapToDto(Payment p) => new()
    {
        Id        = p.Id,
        BookingId = p.BookingId,
        Amount    = p.Amount,
        Status    = p.Status
    };
}