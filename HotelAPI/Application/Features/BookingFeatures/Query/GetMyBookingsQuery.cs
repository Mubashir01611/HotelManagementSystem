using Application.DTOs.Booking;
using Application.Interfaces.IServices;
using MediatR;

namespace Application.Features.BookingFeatures.Query
{
    public class GetMyBookingsQuery : IRequest<IEnumerable<GetBookingByNameDto>>
    {
        public int UserId { get; }

        public GetMyBookingsQuery(int userId)
        {
            UserId = userId;
        }

        public class GetMyBookingsQueryHandler : IRequestHandler<GetMyBookingsQuery, IEnumerable<GetBookingByNameDto>>
        {
            private readonly IBookingService _bookingService;

            public GetMyBookingsQueryHandler(IBookingService bookingService)
            {
                _bookingService = bookingService;
            }

            public async Task<IEnumerable<GetBookingByNameDto>> Handle(GetMyBookingsQuery request, CancellationToken cancellationToken)
            {
                return await _bookingService.GetBookingsForUser(request.UserId);
            }
        }
    }
}
