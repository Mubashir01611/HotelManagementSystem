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

        public UpdateBookingCommand(UpdateBookingDto updateBookingDto, int id)
        {
            UpdateBooking = updateBookingDto;
            Id = id;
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
                return await _bookingService.UpdateBooking(request.Id, request.UpdateBooking);
            }
        }
    }
}
