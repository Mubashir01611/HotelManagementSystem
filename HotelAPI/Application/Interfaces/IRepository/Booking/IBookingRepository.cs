using HotelAPI.IRepository.Base;

namespace HotelAPI.IRepository.Booking
{
    public interface IBookingRepository : IBaseRepository<Bookings>
    {
        Task<IEnumerable<Bookings>> GetBookingsForUserAsync(int userId);
        Task<IEnumerable<Bookings>> GetAllWithDetailsAsync();
        Task<Bookings?> GetBookingWithDetailsAsync(int bookingId);

        // Inserts or updates the booking unless another non-cancelled booking overlaps its dates.
        Task<bool> SaveIfRoomFreeAsync(Bookings booking);
    }
}
