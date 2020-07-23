using System.Linq;
using System.Threading.Tasks;

namespace StoreApp.Infrastructure.Repository
{
    /// <summary>
    /// Interface for CRUD operations with entity
    /// </summary>
    /// <typeparam name="TEntity">Type of entity</typeparam>
    /// <typeparam name="TKey">Type of entity`s id</typeparam>
    public interface IRepository<TEntity, in TKey> where TEntity : class, new() where TKey: struct
    {
        /// <summary>
        /// Get <typeparamref name="TEntity"/> by id
        /// </summary>
        /// <param name="id"><typeparamref name="TEntity"/> id</param>
        /// <returns><typeparamref name="TEntity"/></returns>
        Task<TEntity> GetByIdAsync(TKey id);
        /// <summary>
        /// Get all <typeparamref name="TEntity"/>s
        /// </summary>
        /// <returns>Array of <typeparamref name="TEntity"/></returns>
        /// <exception cref="Exception">If <typeparamref name="TEntity"/> couldn't be taken</exception>
        IQueryable<TEntity> GetAll();
        /// <summary>
        /// Add <typeparamref name="TEntity"/>
        /// </summary>
        /// <param name="entity"><typeparamref name="TEntity"/> object to add</param>
        /// <returns><typeparamref name="TEntity"/></returns>
        /// <exception cref="ArgumentNullException">If <paramref name="entity"/> is null</exception>
        /// <exception cref="Exception">If <typeparamref name="TEntity"/> couldn't be added</exception>
        Task<TEntity> AddAsync(TEntity entity);
        /// <summary>
        /// Update <typeparamref name="TEntity"/>
        /// </summary>
        /// <param name="entity"><typeparamref name="TEntity"/> object to update</param>
        /// <returns><typeparamref name="TEntity"/></returns>
        /// <exception cref="ArgumentNullException">If <paramref name="entity"/> is null</exception>
        /// <exception cref="Exception">If <typeparamref name="TEntity"/> couldn't be updated</exception>
        Task<TEntity> UpdateAsync(TEntity entity);
        /// <summary>
        /// Delete <typeparamref name="TEntity"/>
        /// </summary>
        /// <param name="entity"><typeparamref name="TEntity"/> object to delete</param>
        /// <returns><typeparamref name="TEntity"/></returns>
        /// <exception cref="ArgumentNullException">If <paramref name="entity"/> is null</exception>
        /// <exception cref="Exception">If <typeparamref name="TEntity"/> couldn't be deleted</exception>
        Task<TEntity> DeleteAsync(TEntity entity);
    }
}