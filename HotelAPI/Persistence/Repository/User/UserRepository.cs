using HotelAPI.DBC;
using HotelAPI.DTOs.User;
using HotelAPI.IRepository.User;
using HotelAPI.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace HotelAPI.Repository.User
{
    public class UserRepository : BaseRepository<Users>, IUserRepository
    {
        private readonly DataContext _context;
        public UserRepository(DataContext context) : base(context)
        {
            _context = context;
        }
      

        public async Task<bool> UserExists(string username)
        {
            return await _context.Users.AnyAsync(x => x.FullName == username.ToLower());

        }

        public async Task<Users> GetbyName(string fullName)
        {
            return await _context.Users.SingleOrDefaultAsync(x => x.FullName.ToLower() == fullName.ToLower());
        }
        public async Task<Users> GetbyEmail(string fullEmail)
        {
            return await _context.Users.SingleOrDefaultAsync(x => x.Email.ToLower() == fullEmail.ToLower());
        }

        public async Task<IEnumerable<Users>> GetAllIncludingDeletedAsync()
        {
            return await _context.Users.IgnoreQueryFilters().ToListAsync();
        }

        public async Task<Users?> GetByIdIncludingDeletedAsync(int id)
        {
            return await _context.Users.IgnoreQueryFilters().SingleOrDefaultAsync(u => u.UserID == id);
        }

        // One UPDATE statement, so the whole selection is deleted together; already-deleted users are skipped by the query filter.
        public async Task<int> SoftDeleteManyAsync(IReadOnlyCollection<int> ids, DateTime deletedAt)
        {
            return await _context.Users
                .Where(u => ids.Contains(u.UserID))
                .ExecuteUpdateAsync(set => set
                    .SetProperty(u => u.IsDeleted, true)
                    .SetProperty(u => u.DeletedAt, deletedAt));
        }
    }
}
