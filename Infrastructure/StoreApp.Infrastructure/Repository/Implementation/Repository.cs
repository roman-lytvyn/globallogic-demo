using System;
using System.Linq;
using System.Threading.Tasks;

namespace StoreApp.Infrastructure.Repository.Implementation
{
    /// <summary>
    /// Class for CRUD operations with entity
    /// </summary>
    /// <typeparam name="TEntity">Type of entity</typeparam>
    /// <typeparam name="TKey">Type of entity`s id</typeparam>
    public abstract class Repository<TEntity, TKey> : IRepository<TEntity, TKey> where TEntity : class, new() where TKey: struct
    {
        private readonly ApplicationContext _dbContext;

        protected Repository(ApplicationContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Get <typeparamref name="TEntity"/> by id
        /// </summary>
        /// <param name="id"><typeparamref name="TEntity"/> id</param>
        /// <returns><typeparamref name="TEntity"/></returns>
        public async Task<TEntity> GetByIdAsync(TKey id)
            => await _dbContext.Set<TEntity>().FindAsync(id);

        /// <summary>
        /// Get all <typeparamref name="TEntity"/>s
        /// </summary>
        /// <returns>Array of <typeparamref name="TEntity"/></returns>
        /// <exception cref="Exception">If <typeparamref name="TEntity"/> couldn't be taken</exception>
        public IQueryable<TEntity> GetAll()
        {
            try
            {
                return _dbContext.Set<TEntity>();
            }
            catch (Exception)
            {
                throw new Exception("Couldn't retrieve entities");
            }
        }

        /// <summary>
        /// Add <typeparamref name="TEntity"/>
        /// </summary>
        /// <param name="entity"><typeparamref name="TEntity"/> object to add</param>
        /// <returns><typeparamref name="TEntity"/></returns>
        /// <exception cref="ArgumentNullException">If <paramref name="entity"/> is null</exception>
        /// <exception cref="Exception">If <typeparamref name="TEntity"/> couldn't be added</exception>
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
            catch (Exception)
            {
                throw new Exception($"{nameof(TEntity)} could not be saved");
            }
        }

        /// <summary>
        /// Update <typeparamref name="TEntity"/>
        /// </summary>
        /// <param name="entity"><typeparamref name="TEntity"/> object to update</param>
        /// <returns><typeparamref name="TEntity"/></returns>
        /// <exception cref="ArgumentNullException">If <paramref name="entity"/> is null</exception>
        /// <exception cref="Exception">If <typeparamref name="TEntity"/> couldn't be updated</exception>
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
            catch (Exception)
            {
                throw new Exception($"{nameof(entity)} could not be updated");
            }
        }

        /// <summary>
        /// Delete <typeparamref name="TEntity"/>
        /// </summary>
        /// <param name="entity"><typeparamref name="TEntity"/> object to delete</param>
        /// <returns><typeparamref name="TEntity"/></returns>
        /// <exception cref="ArgumentNullException">If <paramref name="entity"/> is null</exception>
        /// <exception cref="Exception">If <typeparamref name="TEntity"/> couldn't be deleted</exception>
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
            catch (Exception)
            {
                throw new Exception($"{nameof(entity)} could not be deleted");
            }
        }
    }
}