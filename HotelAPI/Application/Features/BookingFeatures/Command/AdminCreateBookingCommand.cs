using Application.DTOs.Booking;
using Application.Exceptions;
using Application.Interfaces.IBackgroundService;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Booking;
using MediatR;

namespace Application.Features.BookingFeatures.Command
{
    public class AdminCreateBookingCommand : IRequest<GetBookingDto>
    {
        public AdminCreateBookingDto Request { get; }
        public int StaffUserId { get; }

        public AdminCreateBookingCommand(AdminCreateBookingDto request, int staffUserId)
        {
            Request = request;
            StaffUserId = staffUserId;
        }

        public class AdminCreateBookingCommandHandler : IRequestHandler<AdminCreateBookingCommand, GetBookingDto>
        {
            private readonly IBookingService _bookingService;
            private readonly IUserService _userService;
            private readonly IBackgroundJobService _backgroundJobService;

            public AdminCreateBookingCommandHandler(IBookingService bookingService, IUserService userService, IBackgroundJobService backgroundJobService)
            {
                _bookingService = bookingService;
                _userService = userService;
                _backgroundJobService = backgroundJobService;
            }

            public async Task<GetBookingDto> Handle(AdminCreateBookingCommand command, CancellationToken cancellationToken)
            {
                var request = command.Request;
                if ((request.UserId is null) == (request.NewGuest is null))
                    throw new BadRequestException("Choose an existing guest or enter a new guest, not both.");

                var stay = new CreateBookingDto
                {
                    RoomID = request.RoomID,
                    CheckInDate = request.CheckInDate,
                    CheckOutDate = request.CheckOutDate
                };

                // Validate the room and dates before creating a new guest account, so a rejected booking doesn't leave an orphan account behind.
                await _bookingService.EnsureCanBook(stay);
                var guestId = request.UserId ?? await _userService.CreateGuest(request.NewGuest!);

                var booking = await _bookingService.AddBooking(stay, guestId, command.StaffUserId, request.Status);
                _backgroundJobService.EnqueueBookingConfirmationEmail(booking.id);
                return booking;
            }
        }
    }
}
