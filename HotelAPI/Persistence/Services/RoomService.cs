using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using AutoMapper;
using HotelAPI.DTOs.Room;
using HotelAPI.IRepository.Room;

namespace Persistence.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IMapper _mapper;

        public RoomService(IMapper mapper,IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
            _mapper = mapper;
        }

        public async Task<GetRoomDto> AddRoom(CreateRoomDto createRoomDto)
        {
            var room = _mapper.Map<Rooms>(createRoomDto);
            await _roomRepository.AddAsync(room);
            var roomDto = _mapper.Map<GetRoomDto>(room);
            return (roomDto);
        }

         public async Task<IEnumerable<GetRoomDto>> GetAllRooms()
        {

            var rooms = await _roomRepository.GetAllAsync();
            var roomDto = rooms.Select(room => new GetRoomDto
            {
                Id = room.RoomID,
                RoomNumber = room.RoomNumber,
                RoomType = room.RoomType,
                PricePerNight = room.PricePerNight,
                Status = room.Status,
                RoomDetails = room.RoomDetails,
                CreatedAt = room.CreatedAt

            }).ToList();

            var roomResult = _mapper.Map<GetRoomDto>(rooms);

            return roomResult;
        }


         public async Task<GetRoomDto> GetRoomById(int id)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null)
            {
                throw new Exception("Room with this id is not Found");
            }
            var bookingDto = _mapper.Map<GetRoomDto>(room);
            return bookingDto;
        }


         public async Task<GetRoomDto> UpdateRoom(int id, UpdateRoomDto updateRoomDto)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null)
            {
                throw new Exception("Room with this id is not Found");
            }
            _mapper.Map(updateRoomDto, room);

            await _roomRepository.UpdateAsync(room);
            var roomResult = _mapper.Map<GetRoomDto>(room);
            return roomResult;


        }

         public async Task DeleteRoom(int id)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null)  throw new Exception("Room with this id is not Found");
             await  _roomRepository.DeleteAsync(room);
        }

    }
}
