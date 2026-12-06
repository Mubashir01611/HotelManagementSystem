using Application.DTOs.Booking;
using Application.Exceptions;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Booking;
using HotelAPI.Enum;
using HotelAPI.IRepository.Booking;
using HotelAPI.IRepository.Room;
using HotelAPI.IRepository.User;

namespace Persistence.Services
{
    public class BookingService : IBookingService
    {
        private const string RoomTakenMessage = "Room is already booked for the selected dates.";

        private readonly IBookingRepository _bookingRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRoomRepository _roomRepository;

        public BookingService(IBookingRepository bookingRepository, IUserRepository userRepository, IRoomRepository roomRepository)
        {
            _bookingRepository = bookingRepository;
            _userRepository = userRepository;
            _roomRepository = roomRepository;
        }

        public async Task<GetBookingDto> AddBooking(CreateBookingDto createBookingDto, int userId, int createdByUserId, BookingStatus initialStatus)
        {
            if (initialStatus is not (BookingStatus.Pending or BookingStatus.confirmed))
                throw new BadRequestException("A new booking can only start as Pending or Confirmed.");
            if (await _userRepository.GetByIdAsync(userId) == null)
                throw new NotFoundException("User not found.");

            if (createBookingDto.RoomID == 0 && createBookingDto.RoomType is { } roomType)
                return await AddBookingForRoomType(createBookingDto, roomType, userId, createdByUserId, initialStatus);

            var room = await GetBookableRoom(createBookingDto);
            var booking = NewBooking(room, createBookingDto, userId, createdByUserId, initialStatus);

            if (!await _bookingRepository.SaveIfRoomFreeAsync(booking))
                throw new ConflictException(RoomTakenMessage);

            return ToDto(booking);
        }

        // Guest books a category: take the cheapest free room of that type. If a concurrent booking grabs it
        // first, SaveIfRoomFreeAsync says no and we try the next one.
        private async Task<GetBookingDto> AddBookingForRoomType(CreateBookingDto dto, RoomType roomType, int userId, int createdByUserId, BookingStatus initialStatus)
        {
            ValidateDates(dto.CheckInDate, dto.CheckOutDate);

            var candidates = (await _roomRepository.GetAvailableRoomsAsync(dto.CheckInDate.Date, dto.CheckOutDate.Date))
                .Where(r => r.RoomType == roomType)
                .OrderBy(r => r.PricePerNight).ThenBy(r => r.RoomNumber)
                .ToList();

            foreach (var room in candidates)
            {
                var booking = NewBooking(room, dto, userId, createdByUserId, initialStatus);
                if (await _bookingRepository.SaveIfRoomFreeAsync(booking))
                    return ToDto(booking);
            }
            throw new ConflictException($"No {roomType} rooms are available for the selected dates.");
        }

        private static Bookings NewBooking(Rooms room, CreateBookingDto dto, int userId, int createdByUserId, BookingStatus status) => new()
        {
            UserID = userId,
            RoomID = room.RoomID,
            CheckInDate = dto.CheckInDate.Date,
            CheckOutDate = dto.CheckOutDate.Date,
            Status = status,
            TotalAmount = CalculateTotal(dto.CheckInDate, dto.CheckOutDate, room.PricePerNight),
            CreatedByUserId = createdByUserId
        };

        // Non-locking pre-check; SaveIfRoomFreeAsync still makes the final, locked decision.
        public async Task EnsureCanBook(CreateBookingDto createBookingDto)
        {
            await GetBookableRoom(createBookingDto);
            var free = await _roomRepository.GetAvailableRoomsAsync(createBookingDto.CheckInDate.Date, createBookingDto.CheckOutDate.Date);
            if (!free.Any(r => r.RoomID == createBookingDto.RoomID))
                throw new ConflictException(RoomTakenMessage);
        }

        private async Task<Rooms> GetBookableRoom(CreateBookingDto createBookingDto)
        {
            var room = await _roomRepository.GetByIdAsync(createBookingDto.RoomID)
                ?? throw new NotFoundException($"Room {createBookingDto.RoomID} not found.");
            if (room.Status != RoomStatus.Available)
                throw new ConflictException("Room is not open for booking.");
            ValidateDates(createBookingDto.CheckInDate, createBookingDto.CheckOutDate);
            return room;
        }

        public async Task<IEnumerable<AdminBookingDto>> GetAllBookings()
        {
            var bookings = await _bookingRepository.GetAllWithDetailsAsync();
            return bookings.Select(ToAdminDto).ToList();
        }

        public async Task<AdminBookingDto> UpdateBookingStatus(int id, BookingStatus status)
        {
            if (!System.Enum.IsDefined(status))
                throw new BadRequestException("Unknown booking status.");

            var booking = await _bookingRepository.GetBookingWithDetailsAsync(id)
                ?? throw new NotFoundException($"Booking {id} not found.");

            booking.Status = status;
            if (status == BookingStatus.Cancelled)
                await _bookingRepository.UpdateAsync(booking);
            else if (!await _bookingRepository.SaveIfRoomFreeAsync(booking))
                throw new ConflictException("Another booking now holds this room for these dates.");

            return ToAdminDto(booking);
        }

        public async Task<GetBookingByNameDto> GetBookingById(int bookingId, int requesterId, bool requesterIsAdmin)
        {
            var booking = await GetAccessibleBooking(bookingId, requesterId, requesterIsAdmin);
            return ToDetailDto(booking);
        }

        public async Task<IEnumerable<GetBookingByNameDto>> GetBookingsForUser(int userId)
        {
            var bookings = await _bookingRepository.GetBookingsForUserAsync(userId);
            return bookings.Select(ToDetailDto).ToList();
        }

        public async Task<GetBookingByNameDto> UpdateBooking(int id, UpdateBookingDto bookingDto, int requesterId, bool requesterIsAdmin)
        {
            var booking = await GetAccessibleBooking(id, requesterId, requesterIsAdmin);
            EnsureCustomerCanChange(booking, requesterIsAdmin);

            var checkInUnchanged = bookingDto.CheckInDate.Date == booking.CheckInDate.Date;
            ValidateDates(bookingDto.CheckInDate, bookingDto.CheckOutDate, allowPastCheckIn: checkInUnchanged);

            booking.CheckInDate = bookingDto.CheckInDate.Date;
            booking.CheckOutDate = bookingDto.CheckOutDate.Date;
            booking.TotalAmount = CalculateTotal(bookingDto.CheckInDate, bookingDto.CheckOutDate, booking.Room.PricePerNight);

            if (!await _bookingRepository.SaveIfRoomFreeAsync(booking))
                throw new ConflictException(RoomTakenMessage);
            return ToDetailDto(booking);
        }

        public async Task DeleteBooking(int id, int requesterId, bool requesterIsAdmin)
        {
            var booking = await GetAccessibleBooking(id, requesterId, requesterIsAdmin);
            EnsureCustomerCanChange(booking, requesterIsAdmin);

            await _bookingRepository.DeleteAsync(booking);
        }

        // Non-owners get 404 rather than 403 so booking IDs can't be probed for existence.
        private async Task<Bookings> GetAccessibleBooking(int bookingId, int requesterId, bool requesterIsAdmin)
        {
            var booking = await _bookingRepository.GetBookingWithDetailsAsync(bookingId);
            if (booking == null || (!requesterIsAdmin && booking.UserID != requesterId))
                throw new NotFoundException($"Booking {bookingId} not found.");
            return booking;
        }

        private static void EnsureCustomerCanChange(Bookings booking, bool requesterIsAdmin)
        {
            if (!requesterIsAdmin && booking.Status != BookingStatus.Pending)
                throw new ConflictException("Only pending bookings can be changed. Please contact the hotel.");
        }

        private static void ValidateDates(DateTime checkIn, DateTime checkOut, bool allowPastCheckIn = false)
        {
            if (checkOut.Date <= checkIn.Date)
                throw new BadRequestException("Check-out date must be after check-in date.");
            if (!allowPastCheckIn && checkIn.Date < DateTime.Today)
                throw new BadRequestException("Check-in date cannot be in the past.");
        }

        private static decimal CalculateTotal(DateTime checkIn, DateTime checkOut, decimal pricePerNight)
            => (checkOut.Date - checkIn.Date).Days * pricePerNight;

        private static GetBookingDto ToDto(Bookings booking) => new()
        {
            id = booking.BookingUid,
            bookingIntegerId = booking.BookingID,
            UserID = booking.UserID,
            RoomID = booking.RoomID,
            CheckInDate = booking.CheckInDate,
            CheckOutDate = booking.CheckOutDate,
            Status = booking.Status,
            TotalAmount = booking.TotalAmount,
            CreatedAt = booking.CreatedAt
        };

        private static AdminBookingDto ToAdminDto(Bookings booking) => new()
        {
            BookingIntegerId = booking.BookingID,
            UserID = booking.UserID,
            GuestName = booking.User.FullName,
            GuestEmail = booking.User.Email,
            GuestDeleted = booking.User.IsDeleted,
            CreatedByUserId = booking.CreatedByUserId,
            CreatedByName = booking.CreatedBy?.FullName,
            RoomID = booking.RoomID,
            RoomNumber = booking.Room.RoomNumber,
            RoomType = booking.Room.RoomType,
            CheckInDate = booking.CheckInDate,
            CheckOutDate = booking.CheckOutDate,
            Status = booking.Status,
            TotalAmount = booking.TotalAmount,
            CreatedAt = booking.CreatedAt
        };

        private static GetBookingByNameDto ToDetailDto(Bookings booking) => new()
        {
            id = booking.BookingUid,
            bookingIntegerId = booking.BookingID,
            UserID = booking.UserID,
            RoomID = booking.RoomID,
            RoomNumber = booking.Room.RoomNumber,
            PricePerNight = booking.Room.PricePerNight,
            RoomType = booking.Room.RoomType,
            CheckInDate = booking.CheckInDate,
            CheckOutDate = booking.CheckOutDate,
            Status = booking.Status,
            TotalAmount = booking.TotalAmount,
            CreatedAt = booking.CreatedAt
        };
    }
}
