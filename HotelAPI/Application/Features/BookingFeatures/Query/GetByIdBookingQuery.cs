using Application.Interfaces.IServices;
using HotelAPI.DTOs.Booking;
using MediatR;

namespace Application.Features.BookingFeatures.Query
{
    public class GetByIdBookingQuery : IRequest<GetBookingDto>
    {
        public int Id { get; }
        public  GetByIdBookingQuery(int id)
        {
            Id = id;
        }
        public class GetByIdQueryHandler : IRequestHandler<GetByIdBookingQuery, GetBookingDto>
        {
            private readonly IBookingService _bookingService;
            public GetByIdQueryHandler(IBookingService bookingService)
            {
                _bookingService = bookingService;
            }
            public async Task<GetBookingDto> Handle(GetByIdBookingQuery request, CancellationToken cancellationToken)
            {
                return await _bookingService.GetByIdBooking(request.Id);
            }
        }
    }
}
