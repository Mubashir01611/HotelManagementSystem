using HotelAPI.IRepository.Base;

namespace HotelAPI.IRepository.Room
{
    public interface IRoomRepository : IBaseRepository<Rooms>
    {
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut);

    }
}