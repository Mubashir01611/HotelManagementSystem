using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelAPI.DTOs.Room;

namespace Application.Interfaces.IServices
{
    public interface IRoomService
    {
        Task<GetRoomDto> AddRoom(CreateRoomDto createRoomDto);
        Task<IEnumerable<GetRoomDto>> GetAllRooms();
        Task<IEnumerable<GetRoomDto>> GetAvailableRooms(DateTime checkIn, DateTime checkOut);
        Task<IEnumerable<RoomCategoryDto>> GetRoomCategories(DateTime? checkIn, DateTime? checkOut);
            Task<GetRoomDto> GetRoomById(int id);
        Task<GetRoomDto> UpdateRoom(int id, UpdateRoomDto updateRoomDto);
        Task DeleteRoom(int id);
    }
}
