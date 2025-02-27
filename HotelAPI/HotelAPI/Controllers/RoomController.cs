using HotelAPI.DTOs.Room;
using HotelAPI.IRepository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class RoomController : BaseController
    {
        private readonly IBaseRepository<Rooms> _roomRepository;

        public RoomController(IBaseRepository<Rooms> roomRepository)
        {
            _roomRepository = roomRepository; 
        }

        [HttpPost("AddRoom")]
        public async Task<IActionResult> Add(CreateRoomDto createRoomDto)
        {
            var room = new Rooms
            {
                RoomDetails = createRoomDto.RoomDetails,
                RoomID = createRoomDto.ID,
                RoomNumber = createRoomDto.RoomNumber,
                RoomType = createRoomDto.RoomType,
                PricePerNight = createRoomDto.PricePerNight,
                Status = createRoomDto.Status,

            };
            await _roomRepository.AddAsync(room);
            return Ok(room);
        }

        [HttpGet("GetRooms")]
        public async Task<IActionResult> Get()
        {
            var rooms = await _roomRepository.GetAllAsync();
            return Ok(rooms);
        }

        [HttpPost("UpdateRoom")]
        public async Task<IActionResult> Update(int id, UpdateRoomDto updateRoomDto)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null)
            {
                return NotFound("Room with this id is not Found");
            }
            room.RoomDetails = updateRoomDto.RoomDetails;
            room.RoomNumber = updateRoomDto.RoomNumber;
            room.RoomType = updateRoomDto.RoomType;
            room.PricePerNight = updateRoomDto.PricePerNight;
            room.Status = updateRoomDto.Status;

            await _roomRepository.UpdateAsync(room);
            return Ok("User updated Successfully");


        }

        [HttpDelete("DeleteRoom")]
        public async Task<IActionResult> Delete(int id)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null)
            {
                return NotFound("Room with this id is not Found");
            }
            await _roomRepository.DeleteAsync(room);
            return Ok("Room Deleted Successfully");
        }
    }
}
