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
    public class CreateHotelBookingCommand : IRequest<GetBookingDto>
    {
        public HotelBookingRequestDto HotelBookingRequest { get; }


        public CreateHotelBookingCommand(HotelBookingRequestDto hotelBookingRequestDto)
        { 
            HotelBookingRequest = hotelBookingRequestDto;
        }


        public class CreateHotelBookingCommandHandler : IRequestHandler<CreateHotelBookingCommand, GetBookingDto>
        {
            private readonly IBookingService _bookingService;

            public CreateHotelBookingCommandHandler(IBookingService bookingService)
            {
                _bookingService = bookingService;
            }

            public async Task<GetBookingDto> Handle(CreateHotelBookingCommand request, CancellationToken cancellationToken)
            {
                return await _bookingService.NewHotelBooking(request.HotelBookingRequest);
            }
        }
    }
}
