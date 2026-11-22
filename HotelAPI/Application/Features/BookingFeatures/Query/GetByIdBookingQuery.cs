using Application.DTOs.Booking;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Booking;
using MediatR;

namespace Application.Features.BookingFeatures.Query
{
    public class GetByIdBookingQuery : IRequest<GetBookingByNameDto>
    {
        public int Id { get; }
        public int RequesterId { get; }
        public bool RequesterIsAdmin { get; }

        public GetByIdBookingQuery(int id, int requesterId, bool requesterIsAdmin)
        {
            Id = id;
            RequesterId = requesterId;
            RequesterIsAdmin = requesterIsAdmin;
        }
        public class GetByIdQueryHandler : IRequestHandler<GetByIdBookingQuery, GetBookingByNameDto>
        {
            private readonly IBookingService _bookingService;
            public GetByIdQueryHandler(IBookingService bookingService)
            {
                _bookingService = bookingService;
            }
            public async Task<GetBookingByNameDto> Handle(GetByIdBookingQuery request, CancellationToken cancellationToken)
            {
                return await _bookingService.GetBookingById(request.Id, request.RequesterId, request.RequesterIsAdmin);
            }
        }
    }
}
