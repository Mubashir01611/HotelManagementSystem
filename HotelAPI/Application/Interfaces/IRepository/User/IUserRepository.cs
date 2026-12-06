using HotelAPI.IRepository.Base;

namespace HotelAPI.IRepository.User
{
    public interface IUserRepository : IBaseRepository<Users>
    {
        Task<bool> UserExists(string username);
        Task<Users> GetbyName(string fullName);
        Task<Users> GetbyEmail(string fullEmail);
        Task<IEnumerable<Users>> GetAllIncludingDeletedAsync();
        Task<Users?> GetByIdIncludingDeletedAsync(int id);
        Task<int> SoftDeleteManyAsync(IReadOnlyCollection<int> ids, DateTime deletedAt);
    }
}
