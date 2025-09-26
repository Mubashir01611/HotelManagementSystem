using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Room;
using MediatR;

namespace Application.Features.RoomFeatures.Query
{
    public class GetRoomByIdQuery : IRequest<GetRoomDto>
    {
        public int Id { get; set; }
        public GetRoomByIdQuery(int id)
        {
            Id = id;
        }
        public class GetRoomByIdQueryHandler : IRequestHandler<GetRoomByIdQuery, GetRoomDto>
        {
            private readonly IRoomService _roomService;
            public GetRoomByIdQueryHandler(IRoomService roomService)
            {
                _roomService = roomService;
            }
            public async Task<GetRoomDto> Handle(GetRoomByIdQuery request, CancellationToken cancellationToken)
            {
                return await _roomService.GetRoomById(request.Id);
            }
        }
    }
}
