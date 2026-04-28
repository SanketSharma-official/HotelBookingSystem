namespace HotelBookingSystem.Services;

using HotelBookingSystem.DTO;

public interface IBookingService
{
    Task<BookingDto> CreateBookingAsync(BookingCreateDto dto);

    Task<BookingDto?> GetBookingByIdAsync(int id);

    Task<IEnumerable<BookingDto>> GetAllBookingsAsync();

    Task<IEnumerable<BookingDto>> GetBookingsByUserAsync(int userId);

    Task<bool> CancelBookingAsync(int id);

    Task<bool> UpdateBookingAsync(BookingDto dto);

    // Task<bool> DeleteBookingAsync(int id);
}