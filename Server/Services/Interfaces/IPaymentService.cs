using HotelBookingSystem.DTO;

namespace HotelBookingSystem.Services;

public interface IPaymentService
{
    Task<PaymentDto>               ProcessPaymentAsync(int bookingId);
    Task<PaymentDto>               RefundPaymentAsync(int paymentId);
    Task<IEnumerable<PaymentDto>>  GetAllPaymentsAsync();
    Task<PaymentDto?>              GetPaymentByIdAsync(int id);
}