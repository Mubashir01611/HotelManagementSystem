using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Booking;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Booking;
using MediatR;

namespace Application.Features.BookingFeatures.Command
{
    public class UpdateBookingCommand : IRequest<GetBookingByNameDto>
    {
        public UpdateBookingDto UpdateBooking { get; }
        public int Id { get; }
        public int RequesterId { get; }
        public bool RequesterIsAdmin { get; }

        public UpdateBookingCommand(UpdateBookingDto updateBookingDto, int id, int requesterId, bool requesterIsAdmin)
        {
            UpdateBooking = updateBookingDto;
            Id = id;
            RequesterId = requesterId;
            RequesterIsAdmin = requesterIsAdmin;
        }
        public class UpdateBookingCommandHandler : IRequestHandler<UpdateBookingCommand , GetBookingByNameDto>
        {
            private readonly IBookingService _bookingService;
            public UpdateBookingCommandHandler(IBookingService bookingService)
            {
                _bookingService = bookingService;
            }
            public async Task<GetBookingByNameDto> Handle(UpdateBookingCommand request, CancellationToken cancellationToken)
            {
                return await _bookingService.UpdateBooking(request.Id, request.UpdateBooking, request.RequesterId, request.RequesterIsAdmin);
            }
        }
    }
}
