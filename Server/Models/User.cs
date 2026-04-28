namespace HotelBookingSystem.Models;
using HotelBookingSystem.Enums;
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    // public string Role { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string PhoneNo {get; set;} = string.Empty;
    public string Password{get; set;}
    public string Role{get; set;} = "User";
    public ICollection<Booking> Bookings { get; set; }  =  new List<Booking>();
}