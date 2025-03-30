using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{
    public class UserController : BaseController
    {
         
        private readonly IUserService _userService;

        public UserController( IUserService userService)
        { 
            _userService = userService;
        }

        [HttpPost("RegisterUser")]
        public async Task<IActionResult>Add (CreateUserDto userDto)
        {
            var user =await _userService.AddUser(userDto);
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
            var user = await _userService.UpdateUser(id, userDto);
            return Ok(user);
        }

        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userService.DeleteUser(id);
            return Ok("User Deleted Successfully");
        }
    }
}
