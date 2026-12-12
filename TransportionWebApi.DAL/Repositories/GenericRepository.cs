using TransportionWebApi.Core.Constants;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.DAL.Context;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Repositories
{
    public class GenericRepository<TEntity>
        : IGenericRepository<TEntity>
        where TEntity : BaseEntity
    {
        protected readonly TransportionDbContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public GenericRepository(TransportionDbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        public async Task<TEntity?> GetByIdAsync(Guid id)
        {
            return await _dbSet
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<List<TEntity>> GetAllAsync(
            Expression<Func<TEntity, bool>> predicate)
        {
            return await _dbSet
                .Where(predicate)
                .ToListAsync();
        }

        public async Task<TEntity?> GetAsync(
            Expression<Func<TEntity, bool>> predicate)
        {
            return await _dbSet
                .FirstOrDefaultAsync(predicate);
        }

        public async Task AddAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public async Task AddRangeAsync(
            IEnumerable<TEntity> entities)
        {
            await _dbSet.AddRangeAsync(entities);
        }

        public void Update(TEntity entity)
        {


            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Update(entity);
            }
        }

        public void Delete(TEntity entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }

            entity.IsDeleted = true;


            _context.Entry(entity)
                .Property(x => x.IsDeleted)
                .IsModified = true;

            _context.Entry(entity)
                .Property(x => x.UpdatedDate)
                .IsModified = true;
        }

        public void DeleteRange(IEnumerable<TEntity> entities)
        {
            foreach (var entity in entities)
            {
                Delete(entity);
            }
        }

        public async Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }

        public async Task<int> CountAsync(
            Expression<Func<TEntity, bool>>? predicate = null)
        {
            IQueryable<TEntity> query = _dbSet;

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            return await query.CountAsync();
        }

        public async Task<PagedResult<TEntity>> GetPagedAsync(
    PaginationRequest pagination,
    Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy,
    Expression<Func<TEntity, bool>>? predicate = null,
    CancellationToken cancellationToken = default)
        {
            if (pagination.PageNumber < 1)
            {
                throw new ValidationException(
                    ApiMessageKeys.PageNumberInvalid);
            }

            if (pagination.PageSize < 1 ||
                pagination.PageSize > 100)
            {
                throw new ValidationException(
                    ApiMessageKeys.PageSizeInvalid);
            }

            var skip = ((long)pagination.PageNumber - 1)
                * pagination.PageSize;

            if (skip > int.MaxValue)
            {
                throw new ValidationException(
                    ApiMessageKeys.RequestedPageTooLarge);
            }

            IQueryable<TEntity> query = _dbSet
                .AsNoTracking()
                .Where(x => !x.IsDeleted);

            // Filtering
            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            // Total count
            var totalCount = await query.CountAsync(
                cancellationToken);

            // Sorting and pagination
            var items = await orderBy(query)
                .ThenBy(x => x.Id)
                .Skip((int)skip)
                .Take(pagination.PageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<TEntity>
            {
                Items = items,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize,
                TotalCount = totalCount
            };
        }
        public async Task<Dictionary<TKey, int>> GetGroupedCountsAsync<TKey>(
    Expression<Func<TEntity, TKey>> keySelector,
    Expression<Func<TEntity, bool>>? predicate = null,
    CancellationToken cancellationToken = default)
    where TKey : notnull
        {
            var query = _dbSet
                .AsNoTracking()
                .Where(x => !x.IsDeleted);

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            return await query
                .GroupBy(keySelector)
                .Select(group => new
                {
                    Key = group.Key,
                    Count = group.Count()
                })
                .ToDictionaryAsync(
                    x => x.Key,
                    x => x.Count,
                    cancellationToken);
        }

        public async Task<List<TResult>> GetTopAsync<TResult>(
    int limit,
    Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy,
    Expression<Func<TEntity, TResult>> selector,
    Expression<Func<TEntity, bool>>? predicate = null,
    CancellationToken cancellationToken = default)
        {
            if (limit <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(limit));
            }

            var query = _dbSet
                .AsNoTracking()
                .Where(x => !x.IsDeleted);

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            return await orderBy(query)
                .Take(limit)
                .Select(selector)
                .ToListAsync(cancellationToken);
        }
    }
}