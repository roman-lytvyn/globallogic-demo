using System;
using System.Linq;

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

        public TEntity GetById(TKey id) => _dbContext.Set<TEntity>().Find(id);

        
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

        public TEntity Add(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException($"{nameof(TEntity)} entity must not be null");

            try
            {
                _dbContext.Add(entity);
                _dbContext.SaveChanges();

                return entity;
            }
            catch (Exception e)
            {
                throw new Exception($"{nameof(TEntity)} could not be saved", e);
            }
        }

        public TEntity Update(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException($"{nameof(TEntity)} entity must not be null");

            try
            {
                _dbContext.Update(entity);
                _dbContext.SaveChanges();

                return entity;
            }
            catch (Exception e)
            {
                throw new Exception($"{nameof(entity)} could not be updated", e);
            }
        }

        public TEntity Delete(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException($"{nameof(TEntity)} entity must not be null");
            
            try
            {
                _dbContext.Remove(entity);
                _dbContext.SaveChanges();

                return entity;
            }
            catch (Exception e)
            {
                throw new Exception($"{nameof(entity)} could not be deleted", e);
            }
        }
    }
}