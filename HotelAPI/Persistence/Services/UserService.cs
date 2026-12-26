using System.Security.Cryptography;
using System.Text;
using Application.DTOs.Booking;
using Application.DTOs.User;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.IServices;
using AutoMapper;
using HotelAPI.DTOs.User;
using HotelAPI.Enum;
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
            // Email is the sign-in identifier, so it must be unique among active accounts. Names may repeat.
            if (await _userRepository.EmailExists(userDto.Email))
                throw new ConflictException("An account with this email already exists. Sign in instead.");
            var hmac = new HMACSHA512();
            var user = new Users
            {
                FullName = userDto.FullName.ToLower(),
                Email = userDto.Email.Trim().ToLower(),
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(userDto.Password)),//mubashir123
                PasswordSalt = hmac.Key,
                Role = UserRole.Customer,
                PhoneNumber = userDto.PhoneNumber,
             };
            await _userRepository.AddAsync(user);
             var userDtoResult = new GetUserDto
             {
                 FullName = userDto.FullName,
                 Email = userDto.Email,
                 Role = user.Role,
                  //why we are returning token 
                 Token = _tokenService.CreateToken(user)
             };
            return userDtoResult;
        }

        public async Task<GetUserDto> Login(LoginDto loginDto)
         {
            // Older data can hold several accounts with one email; sign in the one whose password matches.
            var candidates = await _userRepository.GetActiveByEmailAsync(loginDto.Email);
            var user = candidates.FirstOrDefault(u => PasswordMatches(u, loginDto.UserPassword))
                ?? throw new BadRequestException("Invalid email or password.");

            return new GetUserDto
            {
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                //why we are returnig token here
                Token = _tokenService.CreateToken(user)
            };
        }

        private static bool PasswordMatches(Users user, string password)
        {
            using var hmac = new HMACSHA512(user.PasswordSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            return CryptographicOperations.FixedTimeEquals(computedHash, user.PasswordHash);
        }

        public async Task<IEnumerable<GetUserDto>> GetAllUsers(bool includeDeleted)
        {
            var users = includeDeleted
                ? await _userRepository.GetAllIncludingDeletedAsync()
                : await _userRepository.GetAllAsync();

              return   users.Select(user => new GetUserDto
            {
                Id = user.UserID,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                Email = user.Email,
                CreatedAt = user.CreatedAt,
                IsDeleted = user.IsDeleted,
                DeletedAt = user.DeletedAt,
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
            if (user == null) throw new NotFoundException("User not found");

            user.IsDeleted = true;
            user.DeletedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
        }

        public async Task<int> CreateGuest(NewGuestDto guest)
        {
            var fullName = guest.FullName.Trim().ToLower();
            var email = guest.Email.Trim().ToLower();
            if (await _userRepository.EmailExists(email))
                throw new ConflictException($"A guest with the email {email} already exists. Choose them under \"Existing guest\" instead.");

            // Staff-created guests get an unguessable password; they cannot log in until a password reset flow exists.
            using var hmac = new HMACSHA512();
            var user = new Users
            {
                FullName = fullName,
                Email = email,
                PhoneNumber = guest.PhoneNumber?.Trim() ?? "",
                Role = UserRole.Customer,
                PasswordHash = hmac.ComputeHash(RandomNumberGenerator.GetBytes(32)),
                PasswordSalt = hmac.Key,
            };
            await _userRepository.AddAsync(user);
            return user.UserID;
        }

        public async Task<int> DeleteUsers(IReadOnlyCollection<int> ids)
        {
            if (ids.Count == 0)
                throw new BadRequestException("Select at least one user to delete.");
            if (ids.Count > 500)
                throw new BadRequestException("You can delete at most 500 users at once.");

            return await _userRepository.SoftDeleteManyAsync(ids, DateTime.UtcNow);
        }

        public async Task RestoreUser(int id)
        {
            var user = await _userRepository.GetByIdIncludingDeletedAsync(id)
                ?? throw new NotFoundException("User not found");
            if (!user.IsDeleted) return;

            // Sign-in looks users up by email, so a restored user must not clash with an active one.
            if (await _userRepository.EmailExists(user.Email))
                throw new ConflictException($"An active account already uses {user.Email}. Delete or change that account first.");

            user.IsDeleted = false;
            user.DeletedAt = null;
            await _userRepository.UpdateAsync(user);
        }
    }
}
