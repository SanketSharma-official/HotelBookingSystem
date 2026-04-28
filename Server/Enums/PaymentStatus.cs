namespace HotelBookingSystem.Enums;

public enum PaymentStatus
{
    Pending,    // 0 - created, not yet paid
    Success,    // 1 - paid successfully
    Failed,     // 2 - payment attempt failed
    Refunded,   // 3 - was paid, now refunded
    Cancelled   // 4 - never attempted
}