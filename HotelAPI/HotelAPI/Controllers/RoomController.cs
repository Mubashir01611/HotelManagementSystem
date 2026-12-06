 using Application.Features.RoomFeatures.Command;
using Application.Features.RoomFeatures.Query;
 using HotelAPI.DTOs.Room;
  using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{
  
    public class RoomController : BaseController
    {
        private readonly IMediator _mediator;
       
        public RoomController(IMediator mediator)
        {
            _mediator = mediator;
            
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("AddRoom")]
        public async Task<IActionResult> AddRoom(CreateRoomDto createRoomDto)
        {
            var command = new CreateRoomCommand(createRoomDto);
            var room =   await _mediator.Send(command);
            return Ok(room);
        }
        [AllowAnonymous]
        [HttpGet("GetRooms")]
        public async Task<IActionResult> GetAllRooms()
        {

            var query = new GetAllRoomsQuery();
             var roomDto = await _mediator.Send(query);

            return Ok(roomDto);
        }

        [AllowAnonymous]
        [HttpGet("Available")]
        public async Task<IActionResult> GetAvailableRooms([FromQuery] DateTime checkIn, [FromQuery] DateTime checkOut)
        {
            var rooms = await _mediator.Send(new GetAvailableRoomsQuery(checkIn, checkOut));
            return Ok(rooms);
        }

        [AllowAnonymous]
        [HttpGet("Categories")]
        public async Task<IActionResult> GetCategories([FromQuery] DateTime? checkIn, [FromQuery] DateTime? checkOut)
        {
            var categories = await _mediator.Send(new GetRoomCategoriesQuery(checkIn, checkOut));
            return Ok(categories);
        }

        [AllowAnonymous]
        [HttpPost("RoomDetail")]
        public async Task<IActionResult> GetByIdRoom(int id)
        {
            var query = new GetRoomByIdQuery(id);
            
            var bookingDto = await _mediator.Send(query);
            return Ok(bookingDto);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("UpdateRoom")]
        public async Task<IActionResult> UpdateRoom(int id, UpdateRoomDto updateRoomDto)
        {
            var command = new UpdateRoomCommand(updateRoomDto, id);
              await _mediator.Send(command);
            return Ok("Room updated Successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteRoom")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteRoomCommand(id);
            
            await _mediator.Send(command);
            return Ok("Room Deleted Successfully");
        }
    }
}
