using Application.Features.UserFeatures.Command;
using Application.Interfaces.IServices;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{
    public class UserController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly IUserService _userService;

        public UserController(IMediator mediator,IUserService userService)
        {
            _mediator = mediator;
            _userService = userService;
        }

        [HttpPost("RegisterUser")]
        public async Task<IActionResult>Add (CreateUserDto userDto)
        {
            var command = new CreateUserCommand(userDto);
            var user =await _mediator.Send(command);
            return Ok(user);
        }
        
        [HttpGet("GetUsers")]
        public async Task<IActionResult> Get()
        {
            var users =await _userService.GetAllUsers();
            return Ok(users);
        }

        [HttpPost("UserDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetUserById(id);
            return Ok(user);
        }

        [HttpPut("UpdateUser")]
        public async Task<IActionResult> Update(int id, UpdateUserDto userDto)
        {
            var command = new UpdateUserCommand(userDto, id);
            var user = await _mediator.Send(command);
            return Ok(user);
        }

        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> Delete(int id)
        {

            var user = await _mediator.Send(id);
            return Ok("User Deleted Successfully");
        }
    }
}
