using HotelAPI.IRepository.Base;

namespace HotelAPI.IRepository.User
{
    public interface IUserRepository : IBaseRepository<Users>
    {
        /// <summary>True when an active (not deleted) account uses this email, ignoring case.</summary>
        Task<bool> EmailExists(string email);
        /// <summary>Active accounts with this email. Older data can hold more than one.</summary>
        Task<List<Users>> GetActiveByEmailAsync(string email);
        Task<IEnumerable<Users>> GetAllIncludingDeletedAsync();
        Task<Users?> GetByIdIncludingDeletedAsync(int id);
        Task<int> SoftDeleteManyAsync(IReadOnlyCollection<int> ids, DateTime deletedAt);
    }
}
