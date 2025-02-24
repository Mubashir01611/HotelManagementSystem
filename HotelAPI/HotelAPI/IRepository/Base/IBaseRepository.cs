using System.Linq.Expressions;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace HotelAPI.IRepository.Base
{
    public interface IBaseRepository<T> where T :class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
    }
}
