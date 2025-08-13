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

        [HttpPost("AddRoom")]
        public async Task<IActionResult> Add(CreateRoomDto createRoomDto)
        {
            var command = new CreateRoomCommand(createRoomDto);
            var room =   await _mediator.Send(command);
            return Ok(room);
        }
        [AllowAnonymous]
        [HttpGet("GetRooms")]
        public async Task<IActionResult> Get()
        {

            var query = new GetAllRoomsQuery();
             var roomDto = await _mediator.Send(query);

            return Ok(roomDto);
        }


        [HttpPost("RoomDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetRoomByIdQuery(id);
            
            var bookingDto = await _mediator.Send(query);
            return Ok(bookingDto);
        }


        [HttpPost("UpdateRoom")]
        public async Task<IActionResult> Update(int id, UpdateRoomDto updateRoomDto)
        {
            var command = new UpdateRoomCommand(updateRoomDto, id);
              await _mediator.Send(command);
            return Ok("Room updated Successfully");


        }

        [HttpDelete("DeleteRoom")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteRoomCommand(id);
            
            await _mediator.Send(command);
            return Ok("Room Deleted Successfully");
        }
    }
}
