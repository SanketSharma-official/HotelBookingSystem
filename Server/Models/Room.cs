using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models;

public class Room
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    [Timestamp]
    public byte[] RowVersion { get; set; }
}