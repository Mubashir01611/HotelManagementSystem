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
    public class UserController : BaseController
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [AllowAnonymous]
        [HttpPost("RegisterUser")]
        public async Task<IActionResult>Add (CreateUserDto userDto)
        {
            var command = new CreateUserCommand(userDto);
            var user = await _mediator.Send(command);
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
        [Authorize(Roles ="Admin")]
        [HttpGet("GetUsers")]
        public async Task<IActionResult> Get([FromQuery] bool includeDeleted = false)
        {
            var query = new GetAllUsersQuery { IncludeDeleted = includeDeleted };
            var users = await _mediator.Send(query);
            return Ok(users);
        }

        [HttpPost("UserDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            if (!IsAdmin && id != CurrentUserId) return Forbid();
            var query = new GetUserByIdQuery(id);
            var user = await _mediator.Send(query);
            return Ok(user);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateUser")]
        public async Task<IActionResult> Update(int id, UpdateUserDto userDto)
        {
            var command = new UpdateUserCommand(userDto, id);
            var user = await _mediator.Send(command);
            return Ok(user);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == CurrentUserId) return BadRequest("You cannot delete your own account.");
            await _mediator.Send(new DeleteUserCommand { Id = id });
            return Ok("User Deleted Successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("DeleteUsers")]
        public async Task<IActionResult> DeleteMany(DeleteUsersDto dto)
        {
            var ids = dto.Ids.Distinct().ToList();
            if (ids.Contains(CurrentUserId)) return BadRequest("You cannot delete your own account.");
            var deleted = await _mediator.Send(new DeleteUsersCommand { Ids = ids });
            return Ok(new { deleted });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("RestoreUser")]
        public async Task<IActionResult> Restore(int id)
        {
            await _mediator.Send(new RestoreUserCommand { Id = id });
            return Ok("User restored");
        }
    }
}
