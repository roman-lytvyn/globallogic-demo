using System.Linq;
using System.Threading.Tasks;

namespace StoreApp.Infrastructure.Repository
{
    /// <summary>
    /// Generic repository
    /// </summary>
    /// <typeparam name="TEntity">Type of entity</typeparam>
    /// <typeparam name="TKey">Type of entity`s id</typeparam>
    public interface IRepository<TEntity, in TKey> where TEntity : class, new() where TKey: struct
    {
        /// <summary>
        /// Get entity by id
        /// </summary>
        /// <param name="id">Entity id</param>
        /// <returns>Returns the entity</returns>
        Task<TEntity> GetByIdAsync(TKey id);
        /// <summary>
        /// Get all entities
        /// </summary>
        /// <returns>Entities array</returns>
        IQueryable<TEntity> GetAll();
        /// <summary>
        /// Add entity
        /// </summary>
        /// <param name="entity">Entity to add</param>
        /// <returns>Returns the entity</returns>
        Task<TEntity> AddAsync(TEntity entity);
        /// <summary>
        /// Update entity
        /// </summary>
        /// <param name="entity">Entity to update</param>
        /// <returns>Returns the entity</returns>
        Task<TEntity> UpdateAsync(TEntity entity);
        /// <summary>
        /// Delete entity
        /// </summary>
        /// <param name="entity">Entity to delete</param>
        /// <returns>Returns the entity</returns>
        Task<TEntity> DeleteAsync(TEntity entity);
    }
}