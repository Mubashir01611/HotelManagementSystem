using Application.DTOs.Booking;
using Application.Interfaces.IServices;
using AutoMapper;
using HotelAPI.DTOs.Booking;
using HotelAPI.DTOs.Room;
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

        public async Task<GetBookingDto> NewHotelBooking(HotelBookingRequestDto hotelBookingRequestDto)
        {
            // Validate input dates
            //if (hotelBookingRequestDto.CheckIn >= hotelBookingRequestDto.CheckOut)
            //{
            //    throw new ArgumentException("Check-out date must be after check-in date");
            //}

            //if (hotelBookingRequestDto.CheckIn < DateTime.Today)
            //{
            //    throw new ArgumentException("Check-in date cannot be in the past");
            //}

            // Check if the user exists
            var user = await _userRepository.GetByIdAsync(hotelBookingRequestDto.UserID);
            if (user == null)
            {
                throw new KeyNotFoundException("User with this ID does not exist.");
            }

            // Check if the room exists and is available for the requested dates
            var room = await _roomRepository.GetByIdAsync(hotelBookingRequestDto.RoomID);
            if (room == null)
            {
                throw new KeyNotFoundException("Room with this ID does not exist.");
            }

            // Check room availability for the dates
            var isRoomAvailable = await _roomRepository.IsRoomAvailableAsync(
                hotelBookingRequestDto.RoomID,
                hotelBookingRequestDto.CheckIn,
                hotelBookingRequestDto.CheckOut);

            if (!isRoomAvailable)
            {
                throw new InvalidOperationException("Room is not available for the selected dates");
            }

            // Calculate total amount based on stay duration and room price
            var stayDuration = (hotelBookingRequestDto.CheckOut - hotelBookingRequestDto.CheckIn).Days;
            var totalAmount = room.PricePerNight * stayDuration;

            // Create the booking
            var booking = new Bookings
            {
                UserID = hotelBookingRequestDto.UserID,
                RoomID = hotelBookingRequestDto.RoomID,
                CheckInDate = hotelBookingRequestDto.CheckIn,
                CheckOutDate = hotelBookingRequestDto.CheckOut,
                Status = BookingStatus.confirmed, // or Pending if payment is required
                TotalAmount = totalAmount,
                CreatedAt = DateTime.UtcNow
            };

            // Update room status if immediate booking is required
            if (room.Status == RoomStatus.Available)
            {
                room.Status = RoomStatus.Booked;
                await _roomRepository.UpdateAsync(room);
            }

            await _bookingRepository.AddAsync(booking);
          //  await _bookingRepository.SaveChangesAsync(); // Ensure this is called if your repository pattern requires it

            // Optionally: Trigger payment process or send confirmation email here

            return _mapper.Map<GetBookingDto>(booking);

        }
        public async Task<IEnumerable<GetBookingDto>> GetAllBookings()
        {
            var bookings = await _bookingRepository.GetAllAsync();
            var bookingDto =  bookings.Select(booking => new GetBookingDto
            {
                id = booking.BookingID,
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
        public async Task<IEnumerable<GetBookingDto>> GetBookingByName(string name)
        {
            var checkUser = await _userRepository.UserExists(name);
            if (!checkUser)
            {
                throw new Exception(name + " User not found");
            }

            var bookings = await _bookingRepository.GetBookingsByUserNameAsync(name);

            // Use AutoMapper to map from Bookings to GetBookingDto
            //return  _mapper.Map<IEnumerable<GetBookingDto>>(bookings);

            return bookings.Select(b => new GetBookingDto
            {
                id = b.BookingID,
                UserID = b.UserID,
                RoomID = b.RoomID,
                CheckInDate = b.CheckInDate,
                CheckOutDate = b.CheckOutDate,
                //  Status = b.Status,
                TotalAmount = b.TotalAmount,
                CreatedAt = b.CreatedAt
            }).ToList();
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
