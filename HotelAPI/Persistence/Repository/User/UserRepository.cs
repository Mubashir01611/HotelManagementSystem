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
      

        public async Task<bool> EmailExists(string email)
        {
            var normalized = email.Trim().ToLower();
            return await _context.Users.AnyAsync(x => x.Email.ToLower() == normalized);
        }

        public async Task<List<Users>> GetActiveByEmailAsync(string email)
        {
            var normalized = email.Trim().ToLower();
            return await _context.Users.Where(x => x.Email.ToLower() == normalized).ToListAsync();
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
