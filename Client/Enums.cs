namespace HotelBookingSystem.Enums;

public enum BookingStatus
{
    Pending,    // 0 — created, awaiting payment
    Confirmed,  // 1 — payment received
    Cancelled,  // 2 — cancelled by user or admin
    Completed   // 3 — stay finished
}

public enum PaymentStatus
{
    Pending,    // 0 — not yet attempted
    Success,    // 1 — paid successfully
    Failed,     // 2 — payment attempt failed
    Refunded,   // 3 — was paid, now refunded
    Cancelled   // 4 — never attempted / voided
}