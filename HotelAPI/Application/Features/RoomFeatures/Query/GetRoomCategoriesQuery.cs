using Application.Interfaces.IServices;
using HotelAPI.DTOs.Room;
using MediatR;

namespace Application.Features.RoomFeatures.Query
{
    public class GetRoomCategoriesQuery : IRequest<IEnumerable<RoomCategoryDto>>
    {
        public DateTime? CheckIn { get; }
        public DateTime? CheckOut { get; }

        public GetRoomCategoriesQuery(DateTime? checkIn, DateTime? checkOut)
        {
            CheckIn = checkIn;
            CheckOut = checkOut;
        }

        public class GetRoomCategoriesQueryHandler : IRequestHandler<GetRoomCategoriesQuery, IEnumerable<RoomCategoryDto>>
        {
            private readonly IRoomService _roomService;

            public GetRoomCategoriesQueryHandler(IRoomService roomService)
            {
                _roomService = roomService;
            }

            public async Task<IEnumerable<RoomCategoryDto>> Handle(GetRoomCategoriesQuery request, CancellationToken cancellationToken)
            {
                return await _roomService.GetRoomCategories(request.CheckIn, request.CheckOut);
            }
        }
    }
}
