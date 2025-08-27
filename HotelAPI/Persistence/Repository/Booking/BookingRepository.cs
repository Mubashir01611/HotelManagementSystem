using AutoMapper;
using HotelAPI.DBC;
using HotelAPI.DTOs.Booking;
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
        public async Task<IEnumerable<Bookings>> GetBookingsByUserNameAsync(string userName)
        {
            return await _context.Bookings
                .Include(b => b.User) // Include user data if needed
                .Include(b=> b.Room)
                .Where(b => b.User.FullName == userName)
                .ToListAsync();
        }
        public async Task<Bookings?> GetBookingsByUserIdAsync(int bookingId)
        {
            return await _context.Bookings
                .Include(b => b.User) // Include user data if needed
                .Include(b => b.Room)
                .SingleOrDefaultAsync(b => b.BookingID == bookingId);
        }


    }
}
