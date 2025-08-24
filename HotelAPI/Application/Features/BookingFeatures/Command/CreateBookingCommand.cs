

using Application.Interfaces.IBackgroundService;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Booking;
using MediatR;

namespace Application.Features.BookingFeatures.Command
{
    public class CreateBookingCommand : IRequest<GetBookingDto>
    {
        public CreateBookingDto CreateBooking { get; }

        public CreateBookingCommand(CreateBookingDto createBooking)
        {
            CreateBooking = createBooking;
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
                var newBooking = await _bookingService.AddBooking(request.CreateBooking);
                if(newBooking != null)
                {
                    _backgroundJobService.EnqueueBookingConfirmationEmail(request.CreateBooking.BookingUid);
                }
                return newBooking;
            }
        }
    }
}
