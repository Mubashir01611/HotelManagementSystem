using System.Linq.Expressions;
using HotelAPI.DBC;
using HotelAPI.IRepository.Base;
using Microsoft.EntityFrameworkCore;

namespace HotelAPI.Repository.Base
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        private readonly DataContext _context;
        private DbSet<T> _entities;

        protected virtual DbSet<T> Entities
        {
            get
            {
                _entities ??= _context.Set<T>();
                return _entities;
            }
        }
        public BaseRepository(DataContext context)
        {
            _context = context;
        }

        public async Task AddAsync(T entity)
        {
            await Entities.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            try
            {
                Entities.Remove(entity);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw new ApplicationException("Failed to delete");
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var entities = await Entities.ToListAsync();
            return entities;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await Entities.FindAsync(id);
        }

        public async Task UpdateAsync(T entity)
        {
            Entities.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await Entities.Where(predicate).ToListAsync();
        }

        public async Task<bool> UserExists(string username)
        {
            return await _context.Users.AnyAsync(x => x.FullName == username.ToLower());

        }
    }
}
