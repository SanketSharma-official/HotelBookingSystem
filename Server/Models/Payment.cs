using System.ComponentModel.DataAnnotations;
using HotelBookingSystem.Enums;

namespace HotelBookingSystem.Models;

public class Payment
{
    public int Id { get; set; }
    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; }
    public int BookingId { get; set; }

    public Booking Booking { get; set; }
    [Timestamp]
    public byte[] RowVersion { get; set; }

    public void Validate()
    {
        if (Amount <= 0)
            throw new ValidationException("Payment amount must be greater than 0.");

        if (BookingId <= 0)
            throw new ValidationException("Invalid BookingId.");

        if (!Enum.IsDefined(typeof(PaymentStatus), Status))
            throw new ValidationException("Invalid payment status.");
    }
}