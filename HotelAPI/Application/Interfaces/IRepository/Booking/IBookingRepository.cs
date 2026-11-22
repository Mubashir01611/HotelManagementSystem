using HotelAPI.IRepository.Base;

namespace HotelAPI.IRepository.Booking
{
    public interface IBookingRepository : IBaseRepository<Bookings>
    {
        Task<IEnumerable<Bookings>> GetBookingsForUserAsync(int userId);
        Task<Bookings?> GetBookingWithDetailsAsync(int bookingId);
    }
}
