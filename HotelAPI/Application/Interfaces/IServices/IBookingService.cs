using Application.DTOs.Booking;
using HotelAPI.DTOs.Booking;
using HotelAPI.Enum;

namespace Application.Interfaces.IServices
{
    public interface IBookingService
    {
        Task<IEnumerable<AdminBookingDto>> GetAllBookings();
        Task<GetBookingDto> AddBooking(CreateBookingDto createBookingDto, int userId, int createdByUserId, BookingStatus initialStatus);
        Task EnsureCanBook(CreateBookingDto createBookingDto);
        Task<GetBookingByNameDto> GetBookingById(int bookingId, int requesterId, bool requesterIsAdmin);
        Task<GetBookingByNameDto> UpdateBooking(int id, UpdateBookingDto bookingDto, int requesterId, bool requesterIsAdmin);
        Task<AdminBookingDto> UpdateBookingStatus(int id, BookingStatus status);
        Task DeleteBooking(int id, int requesterId, bool requesterIsAdmin);
        Task<IEnumerable<GetBookingByNameDto>> GetBookingsForUser(int userId);
    }
}
