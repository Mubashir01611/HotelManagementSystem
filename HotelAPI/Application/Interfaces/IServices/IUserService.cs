using Application.DTOs.User;
using HotelAPI.DTOs.User;

namespace Application.Interfaces.IServices
{
    public interface IUserService
    {
        Task<GetUserDto> AddUser(CreateUserDto userDto);
        Task<GetUserDto> Login(LoginDto loginDto);
        Task<IEnumerable<GetUserDto>> GetAllUsers();
        Task<GetUserDto> GetUserById(int id);
        Task<GetUserDto> UpdateUser(int id, UpdateUserDto userDto);
        Task DeleteUser(int id);
    }
}
