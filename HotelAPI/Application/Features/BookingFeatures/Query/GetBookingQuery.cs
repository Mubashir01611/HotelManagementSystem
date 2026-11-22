using Application.DTOs.Booking;
using Application.Interfaces.IServices;
using MediatR;

namespace Application.Features.BookingFeatures.Query
{
    public class GetBookingQuery : IRequest<IEnumerable<AdminBookingDto>>
    {
        public class GetBookingQueryHandler : IRequestHandler<GetBookingQuery, IEnumerable<AdminBookingDto>>
        {
            private readonly IBookingService _bookingService;
            public GetBookingQueryHandler(IBookingService bookingService)
            {
                _bookingService = bookingService;
            }
            public async Task<IEnumerable<AdminBookingDto>> Handle(GetBookingQuery request, CancellationToken cancellationToken)
            {
                return await _bookingService.GetAllBookings();
            }
        }

    }
}
