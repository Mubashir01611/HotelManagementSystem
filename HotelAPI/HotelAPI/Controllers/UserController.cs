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
    }
}
