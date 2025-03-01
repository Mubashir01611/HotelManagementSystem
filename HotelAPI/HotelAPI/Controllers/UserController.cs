using AutoMapper;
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
        private readonly IMapper _mapper;

        public UserController(IBaseRepository<Users> userRepository,IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        [HttpPost("RegisterUser")]
        public async Task<IActionResult>Add (CreateUserDto userDto)
        {
            var user = _mapper.Map<Users>(userDto);

            await _userRepository.AddAsync(user);
            return Ok(user);
        }
        
        [HttpGet("GetUsers")]
        public async Task<IActionResult> Get()
        {
            var users = await _userRepository.GetAllAsync();
            //       var userDto = _mapper.Map<IEnumerable<GetUserDto>>(users);
            var userDto = users.Select( user => new GetUserDto
                {
                    Id = user.UserID,
                    FullName = user.FullName,
                    PhoneNumber = user.PhoneNumber,
                    Role = user.Role,
                    Email = user.Email
                }
                );
            return Ok(userDto);
        }

        [HttpPost("UserDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound("User with this id is not Found");
            }
            var userDetail = _mapper.Map<GetUserDto>(user);
            return Ok(userDetail);
        }

        [HttpPut("UpdateUser")]
        public async Task<IActionResult> Update(int id, UpdateUserDto userDto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound("User with this id is not Found");
            }
            _mapper.Map(userDto, user); 
            await _userRepository.UpdateAsync(user);
            return Ok(user);
        }

        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> Delete(int id)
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
