using Application.Interfaces.IServices;
using AutoMapper;
using HotelAPI.DTOs.Booking;
using HotelAPI.Enum;
using HotelAPI.IRepository.Booking;
using HotelAPI.IRepository.Room;
using HotelAPI.IRepository.User;

namespace Persistence.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
         private readonly IUserRepository _userRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IMapper _mapper;

        public BookingService(IBookingRepository bookingRepository,IUserRepository userRepository,IRoomRepository roomRepository,IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _userRepository = userRepository;
            _roomRepository = roomRepository;
            _mapper = mapper;
        }

        public async Task<GetBookingDto> AddBooking(CreateBookingDto createBookingDto)
        {
            // Check if the user exists
            var user = await _userRepository.GetByIdAsync(createBookingDto.UserID);
            if (user == null)
            {
                throw new Exception("User with this ID does not exist.");
            }

            // Check if the room exists and is available
            var room = await _roomRepository.GetByIdAsync(createBookingDto.RoomID);
            if (room == null)
            {
                throw new Exception("Room with this ID does not exist.");
            }
            if (room.Status == RoomStatus.Booked || room.Status == RoomStatus.UnderMaintenance)
            {
                throw new Exception("Room is already booked");
            }

            // Create the booking
            var booking = _mapper.Map<Bookings>(createBookingDto);


            room.Status = RoomStatus.Booked;
            await _bookingRepository.AddAsync(booking);



            var bookingDtoResult = _mapper.Map<GetBookingDto>(booking);
            return bookingDtoResult;
        }

        public async Task<IEnumerable<GetBookingDto>> GetAllBookings()
        {
            var bookings = await _bookingRepository.GetAllAsync();
            return   _mapper.Map<IEnumerable<GetBookingDto>>(bookings);
        }

        public async Task<GetBookingDto> GetByIdBooking (int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                throw new Exception("Booking with this id is not Found");
            }
            var detailbooking = _mapper.Map<GetBookingDto>(booking);
            return  detailbooking;
        }

        public async Task<GetBookingDto> UpdateBooking(int id, UpdateBookingDto bookingDto)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null) throw new Exception("Booking with this id is not Found");
 
            _mapper.Map(bookingDto, booking);
            await _bookingRepository.UpdateAsync(booking);
            var bookingDtoResult = _mapper.Map<GetBookingDto>(booking);
            return bookingDtoResult;
        }

        public async Task DeleteBooking(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null) throw new Exception("Booking with this id is not Found");
            await _bookingRepository.DeleteAsync(booking);
        }
    }
}
