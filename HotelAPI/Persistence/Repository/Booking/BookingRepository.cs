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
            // Assuming there's a User navigation property in your Bookings entity
            return await _context.Bookings
                .Include(b => b.User) // Include user data if needed
                .Where(b => b.User.FullName == userName)
                .ToListAsync();
        }


    }
}
