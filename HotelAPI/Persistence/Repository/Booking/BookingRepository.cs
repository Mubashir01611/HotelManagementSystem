using HotelAPI.DBC;
using HotelAPI.IRepository.Booking;
using HotelAPI.Repository.Base;

namespace HotelAPI.Repository.Booking
{
    public class BookingRepository : BaseRepository<Bookings>, IBookingRepository
    {
        public BookingRepository(DataContext context) : base(context)
        {
        }
    }
}
