using Chattrix.Domain.Abstractions;
using Chattrix.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace TLAB.Infrastructure.Repositories
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        protected readonly ChattrixDbContext _dbContext;
        public BaseRepository(ChattrixDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        #region add, update and remove method

        public void Add(TEntity entity)
        {
            _dbContext.Add(entity);
        }

        public async Task AddAsync(TEntity entity)
        {
            await _dbContext.AddAsync(entity);
        }

        public async Task AddAsync(List<TEntity> entities)
        {
            await _dbContext.AddRangeAsync(entities);
        }

        public void Update(TEntity entity)
        {
            _dbContext.Update(entity);
        }

        public void UpdateRange(TEntity[] entity)
        {
            _dbContext.UpdateRange(entity);
        }

        public void Remove(TEntity entity)
        {
            _dbContext.Remove(entity);
        }

        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            _dbContext.RemoveRange(entities);
        }

        public async Task<bool> IsExist(Expression<Func<TEntity, bool>> filter)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();

            return await query.AnyAsync(filter);
        }

        #endregion

        #region Single result methods
        public async Task<TEntity> FindById(int id)
        {
            var entity = await _dbContext.Set<TEntity>().FindAsync(id);

            if (entity == null)
                throw new InvalidOperationException($"Entity {nameof(TEntity)} with id = {id} not found.");

            return entity;
        }

        public async Task<TEntity> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();

            if (filter != null)
                query = query.Where(filter);

            return await query.FirstOrDefaultAsync();
        }

        public async Task<TEntity> GetFirstOrDefaultAsync(IEnumerable<string> includes, Expression<Func<TEntity, bool>>? filter = null)
        {
            var query = _dbContext.Set<TEntity>().AsQueryable();

            foreach (var include in includes)
                query = query.Include(include);

            if (filter != null)
                query = query.Where(filter);

            return await query.FirstOrDefaultAsync();
        }

        public async Task<TEntity> GetSingleOrDefaultAsync(Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();
            if (filter != null)
                query = query.Where(filter);

            return await query.SingleOrDefaultAsync();
        }

        public async Task<TEntity> GetSingleOrDefaultAsync(IEnumerable<string> includes, Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();

            foreach (var include in includes)
                query = query.Include(include);

            if (filter != null)
                query = query.Where(filter);

            return await query.SingleOrDefaultAsync();
        }

        public async Task<TEntity> GetFirstAsync(Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();
            if (filter != null)
                query = query.Where(filter);

            return await query.FirstAsync();
        }

        public async Task<TEntity> GetFirstAsync(IEnumerable<string> includes, Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();

            foreach (var include in includes)
                query = query.Include(include);

            if (filter != null)
                query = query.Where(filter);

            return await query.FirstAsync();
        }

        public async Task<TEntity> GetSingleAsync(Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();
            if (filter != null)
                query = query.Where(filter);

            return await query.SingleAsync();
        }

        public async Task<TEntity> GetSingleAsync(IEnumerable<string> includes, Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();

            foreach (var include in includes)
                query = query.Include(include);

            if (filter != null)
                query = query.Where(filter);

            return await query.SingleAsync();
        }

        #endregion

        #region Multi result methods

        public async Task<IEnumerable<TEntity>> ListAsync(Expression<Func<TEntity, bool>>? predicate = null)
        {
            var query = _dbContext.Set<TEntity>().AsQueryable();

            if (predicate != null)
                query = query.Where(predicate);


            await query.AsNoTracking().ToListAsync();
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<TEntity>> ListAsync(IEnumerable<string> includes)
        {
            var query = _dbContext.Set<TEntity>().AsQueryable();

            foreach (var include in includes)
                query = query.Include(include);

            var data = await query.AsNoTracking().ToListAsync();
            return data;
        }

        public async Task<IEnumerable<TEntity>> ListAsync(IEnumerable<string> includes, Expression<Func<TEntity, bool>> predicate)
        {
            var query = _dbContext.Set<TEntity>().AsQueryable();

            foreach (var include in includes)
                query = query.Include(include);

            query = query.Where(predicate);

            var data = await query.AsNoTracking().ToListAsync();
            return data;
        }

        public async Task<IEnumerable<TEntity>> PageListAsync(Expression<Func<TEntity, bool>>? filter = null, Func<IQueryable<TEntity>,
            IOrderedQueryable<TEntity>>? orderBy = null, string includeProperties = "", int skip = 0, int take = 0)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();
            if (filter != null)
                query = query.Where(filter);

            query = includeProperties.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Aggregate(query, (current, includeProperty) => current.Include(includeProperty));

            if (orderBy != null)
                query = orderBy(query);

            if (skip != 0 && query.Count() > skip)
                query = query.Skip(skip);

            if (take != 0)
                query = query.Take(take);

            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<IAsyncEnumerable<TEntity>> EnumerableAsnyc(Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();
            if (filter != null)
                query = query.Where(filter);

            return query.AsNoTracking().AsAsyncEnumerable();
        }

        public async Task<IAsyncEnumerable<TEntity>> EnumerableAsnyc(IEnumerable<string> includes, Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();

            foreach (var include in includes)
                query = query.Include(include);

            if (filter != null)
                query = query.Where(filter);

            return query.AsNoTracking().AsAsyncEnumerable();
        }

        public IQueryable<TEntity> GetAsQueryable(Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();
            if (filter != null)
                query = query.Where(filter);

            return query.AsNoTracking().AsQueryable();
        }

        public IQueryable<TEntity> GetAsQueryable(IEnumerable<string> includes, Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();

            foreach (var include in includes)
                query = query.Include(include);

            if (filter != null)
                query = query.Where(filter);

            return query.AsNoTracking().AsQueryable();
        }

        public IQueryable<TEntity> GetAsQueryable(Expression<Func<TEntity, bool>>? filter = null, Func<IQueryable<TEntity>,
           IOrderedQueryable<TEntity>>? orderBy = null, string includeProperties = "")
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();
            if (filter != null)
                query = query.Where(filter);

            query = includeProperties.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Aggregate(query, (current, includeProperty) => current.Include(includeProperty));

            if (orderBy != null)
                query = orderBy(query);

            return query.AsNoTracking().AsQueryable();
        }

        #endregion
    }
}
