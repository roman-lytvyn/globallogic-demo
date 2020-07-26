using System;
using System.Linq;
using System.Threading.Tasks;

namespace StoreApp.Infrastructure.Repository.Implementation
{
    /// <inheritdoc/>
    public class Repository<TEntity, TKey> : IRepository<TEntity, TKey> where TEntity : class, new() where TKey: struct
    {
        private readonly ApplicationContext _dbContext;

        protected Repository(ApplicationContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TEntity> GetByIdAsync(TKey id) => await _dbContext.Set<TEntity>().FindAsync(id);

        
        public IQueryable<TEntity> GetAll()
        {
            try
            {
                return _dbContext.Set<TEntity>();
            }
            catch (Exception e)
            {
                throw new Exception("Couldn't retrieve entities", e);
            }
        }

        public async Task<TEntity> AddAsync(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException($"{nameof(TEntity)} entity must not be null");

            try
            {
                await _dbContext.AddAsync(entity);
                await _dbContext.SaveChangesAsync();

                return entity;
            }
            catch (Exception e)
            {
                throw new Exception($"{nameof(TEntity)} could not be saved", e);
            }
        }

        public async Task<TEntity> UpdateAsync(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException($"{nameof(TEntity)} entity must not be null");

            try
            {
                _dbContext.Update(entity);
                await _dbContext.SaveChangesAsync();

                return entity;
            }
            catch (Exception e)
            {
                throw new Exception($"{nameof(entity)} could not be updated", e);
            }
        }

        public async Task<TEntity> DeleteAsync(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException($"{nameof(TEntity)} entity must not be null");
            
            try
            {
                _dbContext.Remove(entity);
                await _dbContext.SaveChangesAsync();

                return entity;
            }
            catch (Exception e)
            {
                throw new Exception($"{nameof(entity)} could not be deleted", e);
            }
        }
    }
}