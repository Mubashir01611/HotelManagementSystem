using AutoMapper;
using HotelAPI.DBC;
using HotelAPI.DTOs.Booking;
using HotelAPI.Enum;
using HotelAPI.IRepository.Booking;
using HotelAPI.IRepository.User;
using HotelAPI.Repository.Base;
using HotelAPI.Repository.User;
using Microsoft.EntityFrameworkCore;

namespace HotelAPI.Repository.Booking
{
    public class BookingRepository : BaseRepository<Bookings>, IBookingRepository
    {
        private readonly DataContext _context;
 
        public BookingRepository(DataContext context,IMapper mapper) : base(context)
        {
            _context = context;
         }
        public async Task<IEnumerable<Bookings>> GetBookingsForUserAsync(int userId)
        {
            return await _context.Bookings
                .Include(b => b.Room)
                .Where(b => b.UserID == userId)
                .ToListAsync();
        }
        public async Task<IEnumerable<Bookings>> GetAllWithDetailsAsync()
        {
            return await _context.Bookings
                .IgnoreQueryFilters()
                .Include(b => b.User)
                .Include(b => b.Room)
                .Include(b => b.CreatedBy)
                .OrderByDescending(b => b.CheckInDate)
                .ToListAsync();
        }
        public async Task<Bookings?> GetBookingWithDetailsAsync(int bookingId)
        {
            return await _context.Bookings
                .IgnoreQueryFilters()
                .Include(b => b.User)
                .Include(b => b.Room)
                .SingleOrDefaultAsync(b => b.BookingID == bookingId);
        }

        public async Task<bool> SaveIfRoomFreeAsync(Bookings booking)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            // Locking the room row serializes concurrent bookings for the same room until commit.
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT RoomID FROM Rooms WITH (UPDLOCK, ROWLOCK) WHERE RoomID = {booking.RoomID}");

            var overlaps = await _context.Bookings.AnyAsync(b =>
                b.RoomID == booking.RoomID &&
                b.BookingID != booking.BookingID &&
                b.Status != BookingStatus.Cancelled &&
                b.CheckInDate < booking.CheckOutDate &&
                booking.CheckInDate < b.CheckOutDate);
            if (overlaps) return false;

            if (booking.BookingID == 0) _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }

    }
}
