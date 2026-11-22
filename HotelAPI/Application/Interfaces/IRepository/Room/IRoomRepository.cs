using HotelAPI.IRepository.Base;

namespace HotelAPI.IRepository.Room
{
    public interface IRoomRepository : IBaseRepository<Rooms>
    {
        Task<IEnumerable<Rooms>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut);
    }
}
