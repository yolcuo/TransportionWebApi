using System;
using System.Collections.Generic;
using System.Text;
using TransportionWebApi.Core.Interfaces;

namespace TransportionWebApi.Core.Interfaces.Repositories
{
    public interface IGenericRepository<TEntity>
        where TEntity : class, IEntity<Guid>
    {
        Task<TEntity?> GetByIdAsync(Guid id);

        Task<List<TEntity>> GetAllAsync();

        Task<List<TEntity>> GetAllAsync(
            System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate);

        Task<TEntity?> GetAsync(
            System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate);

        Task AddAsync(TEntity entity);

        Task AddRangeAsync(IEnumerable<TEntity> entities);

        void Update(TEntity entity);

        void Delete(TEntity entity);

        void DeleteRange(IEnumerable<TEntity> entities);

        Task<bool> AnyAsync(
            System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate);

        Task<int> CountAsync(
            System.Linq.Expressions.Expression<Func<TEntity, bool>>? predicate = null);
    }
}
