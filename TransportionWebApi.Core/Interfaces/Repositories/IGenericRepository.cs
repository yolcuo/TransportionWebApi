using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Models.Pagination;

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
        Task<PagedResult<TEntity>> GetPagedAsync(
    PaginationRequest pagination,
    Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy,
    Expression<Func<TEntity, bool>>? predicate = null,
    CancellationToken cancellationToken = default);

        Task<Dictionary<TKey, int>> GetGroupedCountsAsync<TKey>(
    Expression<Func<TEntity, TKey>> keySelector,
    Expression<Func<TEntity, bool>>? predicate = null,
    CancellationToken cancellationToken = default)
    where TKey : notnull;

        Task<List<TResult>> GetTopAsync<TResult>(
    int limit,
    Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy,
    Expression<Func<TEntity, TResult>> selector,
    Expression<Func<TEntity, bool>>? predicate = null,
    CancellationToken cancellationToken = default);
    }
}
