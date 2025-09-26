using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using MediatR;

namespace Application.Features.BookingFeatures.Command
{
    public class DeleteBookingCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public DeleteBookingCommand(int id)
        {
            Id = id;
        }

    }

    public class DeleteBookingCommandHandler : IRequestHandler<DeleteBookingCommand, Unit>
    {
        private readonly IBookingService _bookingService;
        public DeleteBookingCommandHandler(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }
        public async Task<Unit> Handle(DeleteBookingCommand request, CancellationToken cancellationToken)
        {
            await _bookingService.DeleteBooking(request.Id);
            return Unit.Value;
        }
    }
}
