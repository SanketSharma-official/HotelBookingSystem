using System.ComponentModel.DataAnnotations;
using HotelBookingSystem.Enums;

namespace HotelBookingSystem.Models;

public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public int RoomId { get; set; }

    public User User { get; set; }
    public Room Room { get; set; }
    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }
    public BookingStatus Status { get; set; }

    public decimal TotalPrice { get; set; }

    public Payment Payment { get; set; }
    [Timestamp]
    public byte[] RowVersion { get; set; }

    public void ValidateDates()
    {
        if (EndDate <= StartDate)
            throw new ValidationException("EndDate must be after StartDate.");

        if (StartDate < DateTime.UtcNow.Date)
            throw new ValidationException("StartDate cannot be in the past.");
    }
}