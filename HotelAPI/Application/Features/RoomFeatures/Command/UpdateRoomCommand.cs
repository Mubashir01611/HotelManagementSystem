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
    public class UpdateRoomCommand : IRequest<GetRoomDto>
    {
        public UpdateRoomDto UpdateRoom { get; }
        public int Id { get; }
        public UpdateRoomCommand(UpdateRoomDto updateRoomDto,int id)
        {
            UpdateRoom = updateRoomDto;
            Id = id;
        }

        public class UpdateRoomCommandHandler : IRequestHandler<UpdateRoomCommand, GetRoomDto>
        {
            private readonly IRoomService _roomService;
            public UpdateRoomCommandHandler(IRoomService roomService)
            {
                _roomService = roomService;
            }
            public async Task<GetRoomDto> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
            {
                return await _roomService.UpdateRoom(request.Id, request.UpdateRoom);
            }
        }
    }
}
