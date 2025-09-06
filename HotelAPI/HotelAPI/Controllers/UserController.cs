using Application.DTOs.User;
using Application.Features.UserFeatures.Command;
using Application.Features.UserFeatures.Query;
using Application.Interfaces;
using Application.Interfaces.IServices;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Persistence.Services;

namespace HotelAPI.Controllers
{
    [Authorize]
    public class UserController : BaseController
    {
        private readonly ITokenService _tokenService;
        private readonly IMediator _mediator;
        private readonly IUserService _userService;

        public UserController(IMediator mediator,IUserService userService,ITokenService tokenService)
        {
            _tokenService = tokenService;
            _mediator = mediator;
            _userService = userService;
        }
        [AllowAnonymous]
        [HttpPost("RegisterUser")]
        public async Task<IActionResult>Add (CreateUserDto userDto)
        {
            //var command = new CreateUserCommand(userDto);
            //var user =await _mediator.Send(command);
            // Generate JWT token for the new user
            //   var token = _tokenService.CreateToken(userdt);

            // Return the token (and optionally user info)

            var user = await _userService.AddUser(userDto);
            return Ok(user);
        }
        [AllowAnonymous]
        [HttpPost("UserLogin")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var query = new LoginQuery(loginDto);
            var user = await _mediator.Send(query);
            return Ok(user);
        }
        [HttpGet("GetUsers")]
        public async Task<IActionResult> Get()
        {
            var query = new GetAllUsersQuery();
            var users = await _mediator.Send(query);
            return Ok(users);
        }

        [HttpPost("UserDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetUserByIdQuery(id);
            var user = await _mediator.Send(query);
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
            await _mediator.Send(id);
            return Ok("User Deleted Successfully");
        }
    }
}
