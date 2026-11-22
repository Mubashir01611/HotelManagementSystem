using Application.Interfaces.IServices;
using HotelAPI.DTOs.Room;
using MediatR;

namespace Application.Features.RoomFeatures.Query
{
    public class GetAvailableRoomsQuery : IRequest<IEnumerable<GetRoomDto>>
    {
        public DateTime CheckIn { get; }
        public DateTime CheckOut { get; }

        public GetAvailableRoomsQuery(DateTime checkIn, DateTime checkOut)
        {
            CheckIn = checkIn;
            CheckOut = checkOut;
        }

        public class GetAvailableRoomsQueryHandler : IRequestHandler<GetAvailableRoomsQuery, IEnumerable<GetRoomDto>>
        {
            private readonly IRoomService _roomService;

            public GetAvailableRoomsQueryHandler(IRoomService roomService)
            {
                _roomService = roomService;
            }

            public async Task<IEnumerable<GetRoomDto>> Handle(GetAvailableRoomsQuery request, CancellationToken cancellationToken)
            {
                return await _roomService.GetAvailableRooms(request.CheckIn, request.CheckOut);
            }
        }
    }
}
