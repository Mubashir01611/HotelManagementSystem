using Application.Interfaces.IServices;
using HotelAPI.DTOs.Booking;
using MediatR;

namespace Application.Features.BookingFeatures.Query
{
    public class GetBookingQuery : IRequest<IEnumerable<GetBookingDto>>
    {
        public class GetBookingQueryHandler : IRequestHandler<GetBookingQuery, IEnumerable<GetBookingDto>>
        {
            private readonly IBookingService _bookingService;
            public GetBookingQueryHandler(IBookingService bookingService)
            {
                _bookingService = bookingService;
            }
            public async Task<IEnumerable<GetBookingDto>> Handle(GetBookingQuery request, CancellationToken cancellationToken)
            {
                return await  _bookingService.GetAllBookings();
            }
        }

    }
}
