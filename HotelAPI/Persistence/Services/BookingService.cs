using Application.DTOs.Booking;
using Application.Interfaces.IServices;
using AutoMapper;
using HotelAPI.DTOs.Booking;
using HotelAPI.DTOs.Room;
using HotelAPI.Enum;
using HotelAPI.IRepository.Base;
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
                throw new Exception("Invalid User.");
            }

            // Check if the room exists and is available
            var room = await _roomRepository.GetByIdAsync(createBookingDto.RoomID);
            if (room != null)
            {
                if (room.Status == RoomStatus.Booked || room.Status == RoomStatus.UnderMaintenance)
                {
                    throw new Exception("Room is already booked");
                }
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
            var bookingDto =  bookings.Select(booking => new GetBookingDto
            {
                id = booking.BookingUid,
                UserID = booking.UserID,
                RoomID = booking.RoomID,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                Status = booking.Status,
                TotalAmount = booking.TotalAmount,
                CreatedAt = booking.CreatedAt

            }).ToList();
            return   _mapper.Map<IEnumerable<GetBookingDto>>(bookings);
        }

        public async Task<GetBookingByNameDto> GetBookingById(int bookingId)
        {
            var booking = await _bookingRepository.GetBookingsByUserIdAsync(bookingId);
           
            if (booking == null)
            {
                throw new KeyNotFoundException($"Booking with ID {bookingId} not found.");
            }
            
            var detailBookingDto = new GetBookingByNameDto
            {
                bookingIntegerId = booking.BookingID,
                UserID = booking.UserID,
                RoomID = booking.RoomID,
                RoomNumber = Convert.ToInt32(booking.Room.RoomNumber),
                PricePerNight = booking.Room.PricePerNight,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                TotalAmount = booking.TotalAmount,
            };

            return detailBookingDto;
        }
        public async Task<IEnumerable<GetBookingByNameDto>> GetBookingByName(string name)
        {
            var checkUser = await _userRepository.UserExists(name);
            if (!checkUser)
            {
                throw new Exception(name + " User not found");
            }

            var bookings = await _bookingRepository.GetBookingsByUserNameAsync(name);

            Console.WriteLine(bookings);
            var bookingByNameDto = bookings.Select(b => new GetBookingByNameDto
            {
                bookingIntegerId = b.BookingID,
                UserID = b.UserID,
                RoomID = b.RoomID,
                RoomNumber = Convert.ToInt32(b.Room.RoomNumber),
                RoomType = b.Room.RoomType,
                CheckInDate = b.CheckInDate,
                CheckOutDate = b.CheckOutDate,
                Status = b.Status,
                TotalAmount = b.TotalAmount,
                CreatedAt = b.CreatedAt
            }).ToList();


           return bookingByNameDto;
        }

        public async Task<GetBookingByNameDto> UpdateBooking(int id, UpdateBookingDto bookingDto)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null) throw new Exception("Booking with this id is not Found");

            booking.CheckInDate = bookingDto.CheckInDate;
            booking.CheckOutDate = bookingDto.CheckOutDate;
            booking.TotalAmount = bookingDto.TotalAmount;

           // _mapper.Map(bookingDto, booking);
            await _bookingRepository.UpdateAsync(booking);
            var bookingDtoResult = new GetBookingByNameDto
            {
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                TotalAmount = booking.TotalAmount,

            };
            return bookingDtoResult;
        }

        public async Task DeleteBooking(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null) throw new Exception("Booking with this id is not Found");
            // Check if the room exists and is available
            var room = await _roomRepository.GetByIdAsync(booking.RoomID);
            if (room == null)
            {
                throw new Exception("Room with this ID does not exist.");
            }
            room.Status = RoomStatus.Available;
            await _bookingRepository.DeleteAsync(booking);

        }
    }
}
