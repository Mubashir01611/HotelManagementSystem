

using Application.Interfaces.IBackgroundService;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Booking;
using HotelAPI.Enum;
using MediatR;

namespace Application.Features.BookingFeatures.Command
{
    public class CreateBookingCommand : IRequest<GetBookingDto>
    {
        public CreateBookingDto CreateBooking { get; }
        public int UserId { get; }

        public CreateBookingCommand(CreateBookingDto createBooking, int userId)
        {
            CreateBooking = createBooking;
            UserId = userId;
        }

        public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, GetBookingDto>
        {
            private readonly IBookingService _bookingService;
            private readonly IBackgroundJobService _backgroundJobService;

            public CreateBookingCommandHandler(IBookingService bookingService,IBackgroundJobService backgroundJobService)
            {
                _bookingService = bookingService;
                _backgroundJobService = backgroundJobService;
            }

            public async Task<GetBookingDto> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
            {
                var newBooking = await _bookingService.AddBooking(request.CreateBooking, request.UserId, request.UserId, BookingStatus.Pending);
                _backgroundJobService.EnqueueBookingConfirmationEmail(newBooking.id);
                return newBooking;
            }
        }
    }
}
