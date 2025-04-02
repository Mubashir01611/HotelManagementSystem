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
    public class GetAllRoomsQuery : IRequest<IEnumerable<GetRoomDto>>
    {
       
        public class Getallroomsqueryhandler : IRequestHandler<GetAllRoomsQuery, IEnumerable<GetRoomDto>>
        {
            private readonly IRoomService _roomService;
            public Getallroomsqueryhandler(IRoomService roomService)
            {
                _roomService = roomService;
            }
            public async Task<IEnumerable<GetRoomDto>> Handle(GetAllRoomsQuery request, CancellationToken cancellationToken)
            {
                return await _roomService.GetAllRooms();
            }
        }

    }
}
