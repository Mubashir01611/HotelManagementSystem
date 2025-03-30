using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using AutoMapper;
using HotelAPI.DTOs.User;
using HotelAPI.IRepository.User;

namespace Persistence.Services
{
    public class UserService: IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository,IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<GetUserDto>  AddUser(CreateUserDto userDto)
        {
            var user = _mapper.Map<Users>(userDto);
            await _userRepository.AddAsync(user);
             var user2 = _mapper.Map<GetUserDto>(user);
            return user2;
        }

        public async Task<IEnumerable<GetUserDto>> GetAllUsers()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<GetUserDto>>(users);

            //users.Select(user => new GetUserDto
            //{
            //    Id = user.UserID,
            //    FullName = user.FullName,
            //    PhoneNumber = user.PhoneNumber,
            //    Role = user.Role,
            //    Email = user.Email
            //}
            //    );
        }

        public async Task<GetUserDto> GetUserById(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return null;
            }
            return _mapper.Map<GetUserDto>(user);
        }

        public async Task<GetUserDto> UpdateUser(int id, UpdateUserDto userDto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return null;
            }
            _mapper.Map(userDto, user);
            await _userRepository.UpdateAsync(user);
            return _mapper.Map<GetUserDto>(user);
        }


        public async Task<bool> DeleteUser(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return false;
            }
            await _userRepository.DeleteAsync(user);
            return true;
        }
    }
}
