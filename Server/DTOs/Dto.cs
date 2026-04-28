using HotelBookingSystem.Enums;

namespace HotelBookingSystem.DTO;

// User
public class UserCreateDto
{
    public string Name     { get; set; } = string.Empty;
    public string Role     { get; set; } = string.Empty;
    public string Email    { get; set; } = string.Empty;
    public string PhoneNo  { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UserDto
{
    public int    Id      { get; set; }
    public string Name    { get; set; } = string.Empty;
    public string Email   { get; set; } = string.Empty;
    public string PhoneNo { get; set; } = string.Empty;
    public string Role    { get; set; } = string.Empty;
}

// Room
public class RoomCreateDto
{
    public string  RoomNumber   { get; set; } = string.Empty;
    public string  Type         { get; set; } = string.Empty;
    public decimal Price        { get; set; }
    public bool    IsAvailable  { get; set; }
}

public class RoomDto : RoomCreateDto
{
    public int Id { get; set; }
}

// Price breakdown — returned by PricingService, embedded in BookingDto
// Frontend displays this directly, no local calculation needed
public class PriceBreakdownDto
{
    public int     Nights            { get; set; }
    public decimal BasePricePerNight { get; set; }
    public string  SeasonName        { get; set; } = string.Empty;
    public decimal Multiplier        { get; set; }
    public decimal Total             { get; set; }
}

// Booking
public class BookingCreateDto
{
    public int      UserId    { get; set; }
    public int      RoomId    { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate   { get; set; }
}

public class BookingDto
{
    public int               Id             { get; set; }
    public int               UserId         { get; set; }
    public int               RoomId         { get; set; }
    public DateTime          StartDate      { get; set; }
    public DateTime          EndDate        { get; set; }
    public BookingStatus     Status         { get; set; }
    public decimal           TotalPrice     { get; set; }

    // Nested — frontend never needs to make extra calls
    public RoomDto?          Room           { get; set; }
    public PaymentDto?       Payment        { get; set; }
    public PriceBreakdownDto? PriceBreakdown { get; set; }
}

// Payment
public class PaymentCreateDto
{
    public int     BookingId { get; set; }
    public decimal Amount    { get; set; }
}

public class PaymentDto
{
    public int           Id        { get; set; }
    public int           BookingId { get; set; }
    public decimal       Amount    { get; set; }
    public PaymentStatus Status    { get; set; }
}

// Auth
public class LoginDto
{
    public string Email    { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}