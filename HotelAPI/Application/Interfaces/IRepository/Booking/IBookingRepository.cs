using HotelAPI.DTOs.Booking;
using HotelAPI.IRepository.Base;

namespace HotelAPI.IRepository.Booking
{
    public interface IBookingRepository : IBaseRepository<Bookings>
    {
        Task<IEnumerable<Bookings>> GetBookingsByUserNameAsync(string userName);
        Task<Bookings?> GetBookingsByUserIdAsync(int bookingId);
    }
}
