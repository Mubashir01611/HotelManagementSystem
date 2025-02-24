using HotelAPI.DBC;
using HotelAPI.IRepository.Room;
using HotelAPI.Repository.Base;

namespace HotelAPI.Repository.Room
{
    public class RoomRepository : BaseRepository<Rooms>, IRoomRepository
    {
        public RoomRepository(DataContext context) : base(context)
        { }
    }
}
