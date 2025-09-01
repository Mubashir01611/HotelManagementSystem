using Application.DTOs.Booking;
using HotelAPI.DTOs.Booking; 

namespace Application.Interfaces.IServices
{
    public interface IBookingService
    {
        Task<IEnumerable<GetBookingDto>> GetAllBookings();
        Task<GetBookingDto> AddBooking(CreateBookingDto createBookingDto);
        Task<GetBookingByNameDto> GetBookingById(int bookingId);
        Task<GetBookingByNameDto> UpdateBooking(int id, UpdateBookingDto bookingDto);
        Task DeleteBooking(int id);

        Task<IEnumerable<GetBookingByNameDto>> GetBookingByName(string name);
        }
}
