using AutoMapper;
using HotelAPI.DTOs.Room;
using HotelAPI.IRepository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class RoomController : BaseController
    {
        private readonly IBaseRepository<Rooms> _roomRepository;
        private readonly IMapper _mapper;

        public RoomController(IBaseRepository<Rooms> roomRepository, IMapper mapper)
        {
            _roomRepository = roomRepository; 
            _mapper = mapper;
        }

        [HttpPost("AddRoom")]
        public async Task<IActionResult> Add(CreateRoomDto createRoomDto)
        {
            var room = _mapper.Map<Rooms>(createRoomDto);
            await _roomRepository.AddAsync(room);
            return Ok(room);
        }

        [HttpGet("GetRooms")]
        public async Task<IActionResult> Get()
        {

            var rooms = await _roomRepository.GetAllAsync();
            var roomDto = _mapper.Map<IEnumerable<GetRoomDto>>(rooms);
            return Ok(roomDto);
        }


        [HttpPost("RoomDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null)
            {
                return NotFound("Room with this id is not Found");
            }
            var bookingDto = _mapper.Map<GetRoomDto>(room);
            return Ok(bookingDto);
        }


        [HttpPost("UpdateRoom")]
        public async Task<IActionResult> Update(int id, UpdateRoomDto updateRoomDto)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null)
            {
                return NotFound("Room with this id is not Found");
            }
            _mapper.Map(updateRoomDto, room);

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
