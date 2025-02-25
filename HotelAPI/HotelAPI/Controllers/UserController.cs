using HotelAPI.DTOs.User;
using HotelAPI.IRepository.Base;
using HotelAPI.Repository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{
    public class UserController : BaseController
    {
        private readonly IBaseRepository<Users> _userRepository;

        public UserController(IBaseRepository<Users> userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpPost("RegisterUser")]
        public async Task<IActionResult>Add (CreateUserDto userDto)
        {
            var user = new Users
            {
                FullName = userDto.FullName,
                Email = userDto.Email,
                PhoneNumber = userDto.PhoneNumber,
                Password = userDto.Password,
                Role = userDto.Role,
                CreatedAt = DateTime.Now
            };

            await _userRepository.AddAsync(user);
            return Ok(user);
        }
        
        [HttpGet("GetUsers")]
        public async Task<ActionResult<IEnumerable<GetUserDto>>> Get ()
        {
            var users = await _userRepository.GetAllAsync();
            return Ok(users);
        }

        [HttpPost("UserDetail")]
        public async Task<ActionResult<DetailUserDto>> GetById(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound("User with this id is not Found");
            }
            return Ok(user);
        }

        [HttpPut("UpdateUser")]
        public async Task<ActionResult> Update(int id, UpdateUserDto userDto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound("User with this id is not Found");
            }
            user.FullName = userDto.FullName;
            user.Email = userDto.Email;
            user.PhoneNumber = userDto.PhoneNumber;
            user.Password = userDto.Password;
            user.Role = userDto.Role;
            await _userRepository.UpdateAsync(user);
            return Ok(user);
        }

        [HttpDelete("DeleteUser")]
        public async Task<ActionResult> Delete(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound("User with this id is not Found");
            }
            await _userRepository.DeleteAsync(user);
            return Ok("User Deleted Successfully");
        }
    }
}
