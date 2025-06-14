using System.Security.Cryptography;
using System.Text;
using Application.DTOs.User;
using Application.Interfaces;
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
        private readonly ITokenService _tokenService;

        public UserService(IUserRepository userRepository,IMapper mapper , ITokenService tokenService)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _tokenService = tokenService;
        }

        public async Task<GetUserDto>  AddUser(CreateUserDto userDto)
        {
            var userExists = await _userRepository.UserExists(userDto.FullName);
            if (userExists)   throw new Exception("User already exists");
            var hmac = new HMACSHA512();
            var user = new Users
            {
                FullName = userDto.FullName.ToLower(),
                Email = userDto.Email.ToLower(),
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(userDto.Password)),
                PasswordSalt = hmac.Key,
                Role = userDto.Role,
                PhoneNumber = userDto.PhoneNumber,
             };
            await _userRepository.AddAsync(user);
             var userDtoResult = new GetUserDto
             {
                 FullName = userDto.FullName,
                 Email = userDto.Email,
                 Role = userDto.Role,
                  //why we are returning token 
                 Token = _tokenService.CreateToken(user)
             };
            return userDtoResult;
        }

        public async Task<GetUserDto> Login(LoginDto loginDto)
         {
            var user = await _userRepository.GetbyName(loginDto.UserName);
            if (user == null) throw new Exception("User not found");
            var email = await _userRepository.GetbyEmail(loginDto.UserEmail);
            if (email == null) throw new Exception("Incorrect Email");

            using var hmac = new HMACSHA512(user.PasswordSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.UserPassword));
            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != user.PasswordHash[i]) throw new Exception("Wrong Password");
            }
            return new GetUserDto
            {
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                //why we are returnig token here
                Token = _tokenService.CreateToken(user)
             };
        }

        public async Task<IEnumerable<GetUserDto>> GetAllUsers()
        {
            var users = await _userRepository.GetAllAsync();
           // return _mapper.Map<IEnumerable<GetUserDto>>(users);

              return   users.Select(user => new GetUserDto
            {
               // Id = user.UserID,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                Email = user.Email,
                CreatedAt = user.CreatedAt,
                Token = _tokenService.CreateToken(user)
            });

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


        public async Task DeleteUser(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) throw new Exception("User not found");
              await _userRepository.DeleteAsync(user);
            
        }
    }
}
