using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelAPI.DTOs.User;

namespace Application.Interfaces.IServices
{
    public interface IUserService
    {
        Task<GetUserDto> AddUser(CreateUserDto userDto);
        Task<IEnumerable<GetUserDto>> GetAllUsers();
        Task<GetUserDto> GetUserById(int id);
        Task<GetUserDto> UpdateUser(int id, UpdateUserDto userDto);
        Task<bool> DeleteUser(int id);
    }
}
