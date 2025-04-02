using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Room;
using MediatR;

namespace Application.Features.RoomFeatures.Command
{
    public class CreateRoomCommand : IRequest<GetRoomDto>
    {
        public CreateRoomDto CreateRoom { get; set; }
        public CreateRoomCommand(CreateRoomDto createRoomDto)
        {
            CreateRoom = createRoomDto;
        }

        public class CreateRoomCommandHandler : IRequestHandler<CreateRoomCommand, GetRoomDto>
        {
            private readonly IRoomService _roomService;
            public CreateRoomCommandHandler(IRoomService roomService)
            {
                _roomService = roomService;
            }
            public async Task<GetRoomDto> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
            {
                return await _roomService.AddRoom(request.CreateRoom);
            }
        }
    }
}
