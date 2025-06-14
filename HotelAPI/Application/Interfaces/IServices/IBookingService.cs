using Application.DTOs.Booking;
using HotelAPI.DTOs.Booking; 

namespace Application.Interfaces.IServices
{
    public interface IBookingService
    {
        Task<IEnumerable<GetBookingDto>> GetAllBookings();
        Task<GetBookingDto> AddBooking(CreateBookingDto createBookingDto);
        Task<GetBookingDto> GetByIdBooking(int id);
        Task<GetBookingDto> UpdateBooking(int id, UpdateBookingDto bookingDto);
        Task DeleteBooking(int id);

        Task<GetBookingDto> NewHotelBooking(HotelBookingRequestDto hotelBookingRequestDto);
        Task<IEnumerable<GetBookingDto>> GetBookingByName(string name);
        }
}
