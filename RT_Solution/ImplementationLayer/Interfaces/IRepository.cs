using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ImplementationLayer.Interfaces
{
    public interface IRepository<T> where T : class
    {
        // Create/Add
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);

        // Read
        Task<T> GetByIdAsync(int id);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        Task<List<T>> GetAllAsync();
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
        IQueryable<T> AsQueryable();

        // Update
        void Update(T entity);
        void UpdateRange(IEnumerable<T> entities);

        // Delete
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);

        // Count & Exist
        Task<int> CountAsync(Expression<Func<T, bool>> predicate = null);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

        // Pagination
        Task<(List<T> Items, int TotalCount)> GetPagedAsync(
            Expression<Func<T, bool>> predicate,
            int pageNumber,
            int pageSize,
            Expression<Func<T, object>> orderBy = null,
            bool ascending = true);
    }
}