using HotelAPI.DBC;
using HotelAPI.IRepository.Room;
using HotelAPI.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace HotelAPI.Repository.Room
{
    public class RoomRepository : BaseRepository<Rooms>, IRoomRepository
    {
        private readonly DataContext _context;

        public RoomRepository(DataContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Rooms>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut)
        {
            return await _context.Rooms
                .Where(r => r.Status == Enum.RoomStatus.Available &&
                    !r.Bookings.Any(b =>
                        b.Status != Enum.BookingStatus.Cancelled &&
                        b.CheckInDate < checkOut &&
                        checkIn < b.CheckOutDate))
                .ToListAsync();
        }
    }
}
