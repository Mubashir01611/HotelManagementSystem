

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

            public CreateBookingCommandHandler(IBookingService bookingService)
            {
                _bookingService = bookingService;
            }

            public async Task<GetBookingDto> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
            {
                return await _bookingService.AddBooking(request.CreateBooking);
            }
        }
    }
}
