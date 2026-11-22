using Application.DTOs.Booking;
using Application.Interfaces.IServices;
using HotelAPI.Enum;
using MediatR;

namespace Application.Features.BookingFeatures.Command
{
    public class UpdateBookingStatusCommand : IRequest<AdminBookingDto>
    {
        public int Id { get; }
        public BookingStatus Status { get; }

        public UpdateBookingStatusCommand(int id, BookingStatus status)
        {
            Id = id;
            Status = status;
        }

        public class UpdateBookingStatusCommandHandler : IRequestHandler<UpdateBookingStatusCommand, AdminBookingDto>
        {
            private readonly IBookingService _bookingService;

            public UpdateBookingStatusCommandHandler(IBookingService bookingService)
            {
                _bookingService = bookingService;
            }

            public async Task<AdminBookingDto> Handle(UpdateBookingStatusCommand request, CancellationToken cancellationToken)
            {
                return await _bookingService.UpdateBookingStatus(request.Id, request.Status);
            }
        }
    }
}
