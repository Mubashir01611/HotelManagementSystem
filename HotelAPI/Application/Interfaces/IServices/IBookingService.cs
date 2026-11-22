using Application.DTOs.Booking;
using HotelAPI.DTOs.Booking;

namespace Application.Interfaces.IServices
{
    public interface IBookingService
    {
        Task<IEnumerable<GetBookingDto>> GetAllBookings();
        Task<GetBookingDto> AddBooking(CreateBookingDto createBookingDto, int userId);
        Task<GetBookingByNameDto> GetBookingById(int bookingId, int requesterId, bool requesterIsAdmin);
        Task<GetBookingByNameDto> UpdateBooking(int id, UpdateBookingDto bookingDto, int requesterId, bool requesterIsAdmin);
        Task DeleteBooking(int id, int requesterId, bool requesterIsAdmin);
        Task<IEnumerable<GetBookingByNameDto>> GetBookingsForUser(int userId);
    }
}
