using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using MediatR;

namespace Application.Features.RoomFeatures.Command
{
    public class DeleteRoomCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public DeleteRoomCommand(int id)
        {
            Id = id;
        }

        public class DeleteRoomCommandHandler : IRequestHandler<DeleteRoomCommand, Unit>
        {
            private readonly IRoomService _roomService;
            public DeleteRoomCommandHandler(IRoomService roomService)
            {
                _roomService = roomService;
            }
            public async Task<Unit> Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
            {
                await _roomService.DeleteRoom(request.Id);
                return Unit.Value;
            }
        }
    }
}
