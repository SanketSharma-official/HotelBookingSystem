using HotelBookingSystem.Models;
using HotelBookingSystem.Repositories;
using HotelBookingSystem.DTO;
using HotelBookingSystem.Enums;
using HotelBookingSystem.Data;
using HotelBookingSystem.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace HotelBookingSystem.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository  _repo;
    private readonly IRoomRepository     _roomRepo;
    private readonly IPaymentRepository  _paymentRepo;
    private readonly PricingService      _pricing;
    private readonly AppDbContext        _context;

    public BookingService(
        IBookingRepository repo,
        IRoomRepository roomRepo,
        IPaymentRepository paymentRepo,
        PricingService pricing,
        AppDbContext context)
    {
        _repo        = repo;
        _roomRepo    = roomRepo;
        _paymentRepo = paymentRepo;
        _pricing     = pricing;
        _context     = context;
    }

    public async Task<BookingDto> CreateBookingAsync(BookingCreateDto dto)
    {
        await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            var room = await _roomRepo.GetByIdAsync(dto.RoomId);
            if (room == null) throw new NotFoundException($"Room {dto.RoomId} not found.");

            var conflict = await _repo.ExistsOverlapAsync(dto.RoomId, dto.StartDate, dto.EndDate);
            if (conflict) throw new ConflictException("Room is already booked for the selected dates.");

            var breakdown = _pricing.Calculate(room, dto.StartDate, dto.EndDate);

            var booking = new Booking
            {
                UserId     = dto.UserId,
                RoomId     = dto.RoomId,
                StartDate  = dto.StartDate,
                EndDate    = dto.EndDate,
                Status     = BookingStatus.Pending,
                TotalPrice = breakdown.Total
            };

            await _repo.AddAsync(booking);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return MapToDto(booking, room, null, breakdown);
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<BookingDto?> GetBookingByIdAsync(int id)
    {
        var b = await _context.Bookings
            .Include(x => x.Room)
            .Include(x => x.Payment)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (b == null) return null;

        var breakdown = b.Room != null ? _pricing.Calculate(b.Room, b.StartDate, b.EndDate) : null;
        return MapToDto(b, b.Room, b.Payment, breakdown);
    }

    public async Task<IEnumerable<BookingDto>> GetAllBookingsAsync()
    {
        var bookings = await _context.Bookings
            .Include(b => b.Room)
            .Include(b => b.Payment)
            .ToListAsync();

        return await MapManyAsync(bookings);
    }

    public async Task<IEnumerable<BookingDto>> GetBookingsByUserAsync(int userId)
    {
        var bookings = await _context.Bookings
            .Include(b => b.Room)
            .Include(b => b.Payment)
            .Where(b => b.UserId == userId)
            .ToListAsync();

        return await MapManyAsync(bookings);
    }

    public async Task<bool> CancelBookingAsync(int id)
    {
        await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            var b = await _context.Bookings.Include(x => x.Payment).FirstOrDefaultAsync(x => x.Id == id);
            if (b == null) throw new NotFoundException($"Booking {id} not found.");
            if (b.Status == BookingStatus.Cancelled) throw new BadRequestException("Booking is already cancelled.");

            if (b.Payment != null && b.Payment.Status == PaymentStatus.Success)
            {
                b.Payment.Status = PaymentStatus.Refunded;
                _paymentRepo.Update(b.Payment);
            }

            b.Status = BookingStatus.Cancelled;
            _repo.Update(b);

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            return true;
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<bool> UpdateBookingAsync(BookingDto dto)
    {
        var b = await _context.Bookings.Include(x => x.Payment).FirstOrDefaultAsync(x => x.Id == dto.Id);
        if (b == null) throw new NotFoundException($"Booking {dto.Id} not found.");

        b.StartDate  = dto.StartDate;
        b.EndDate    = dto.EndDate;
        b.Status     = dto.Status;
        b.TotalPrice = dto.TotalPrice;

        _repo.Update(b);
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task<IEnumerable<BookingDto>> MapManyAsync(IEnumerable<Booking> bookings)
    {
        var result = new List<BookingDto>();
        foreach (var b in bookings)
        {
            var breakdown = b.Room != null ? _pricing.Calculate(b.Room, b.StartDate, b.EndDate) : null;
            result.Add(MapToDto(b, b.Room, b.Payment, breakdown));
        }
        return result;
    }

    private static BookingDto MapToDto(Booking b, Room? room, Payment? payment, PriceBreakdownDto? breakdown) => new()
    {
        Id         = b.Id,
        UserId     = b.UserId,
        RoomId     = b.RoomId,
        StartDate  = b.StartDate,
        EndDate    = b.EndDate,
        Status     = b.Status,
        TotalPrice = b.TotalPrice,
        Room = room == null ? null : new RoomDto
        {
            Id         = room.Id,
            RoomNumber = room.RoomNumber,
            Type       = room.Type,
            Price      = room.Price
        },
        Payment = payment == null ? null : new PaymentDto
        {
            Id        = payment.Id,
            BookingId = payment.BookingId,
            Amount    = payment.Amount,
            Status    = payment.Status
        },
        PriceBreakdown = breakdown
    };
}
