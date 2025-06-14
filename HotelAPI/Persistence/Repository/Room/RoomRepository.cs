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

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut)
        {
            return !await _context.Bookings
                .AnyAsync(b => b.RoomID == roomId &&
                    b.Status != Enum.BookingStatus.Cancelled &&
                    b.CheckOutDate > checkIn &&
                    b.CheckInDate < checkOut);
        }
    }
}
