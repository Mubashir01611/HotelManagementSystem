using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Exceptions;
using Application.Interfaces.IServices;
using AutoMapper;
using HotelAPI.DTOs.Room;
using HotelAPI.Enum;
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
            RejectLegacyBookedStatus(createRoomDto.Status);
            var room = _mapper.Map<Rooms>(createRoomDto);
            await _roomRepository.AddAsync(room);
            var roomDto = _mapper.Map<GetRoomDto>(room);
            return (roomDto);
        }

         public async Task<IEnumerable<GetRoomDto>> GetAllRooms()
        {

            var rooms = await _roomRepository.GetAllAsync();
            return rooms.Select(ToDto).ToList();
        }

        public async Task<IEnumerable<GetRoomDto>> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            if (checkOut.Date <= checkIn.Date)
                throw new BadRequestException("Check-out date must be after check-in date.");
            if (checkIn.Date < DateTime.Today)
                throw new BadRequestException("Check-in date cannot be in the past.");

            var rooms = await _roomRepository.GetAvailableRoomsAsync(checkIn.Date, checkOut.Date);
            return rooms.Select(ToDto).ToList();
        }

        // Bookings now block rooms by date; Booked is kept in the enum only so stored ints keep their meaning.
        private static void RejectLegacyBookedStatus(RoomStatus status)
        {
            if (status == RoomStatus.Booked)
                throw new BadRequestException("Room status must be Available or UnderMaintenance.");
        }

        private static GetRoomDto ToDto(Rooms room) => new()
        {
            Id = room.RoomID,
            RoomNumber = room.RoomNumber,
            RoomType = room.RoomType,
            PricePerNight = room.PricePerNight,
            Status = room.Status,
            RoomDetails = room.RoomDetails,
            CreatedAt = room.CreatedAt
        };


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
            RejectLegacyBookedStatus(updateRoomDto.Status);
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
            if (room == null) throw new NotFoundException("Room with this id is not Found");
            try
            {
                await _roomRepository.DeleteAsync(room);
            }
            catch (ApplicationException)
            {
                throw new ConflictException("This room has bookings and cannot be deleted. Set it under maintenance instead.");
            }
        }

    }
}
