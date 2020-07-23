using System.Collections.Generic;
using StoreApp.Domain;

namespace StoreApp.Infrastructure.Repository
{
    /// <summary>
    /// Interface of <see name="Brand"/> repository for CRUD operations
    /// </summary>
    public interface IBrandRepository : IRepository<Brand, int>
    {
        /// <summary>
        /// Get sum of inventory for all brands
        /// </summary>
        /// <returns></returns>
        IEnumerable<Brand> GetSumOfInventory();
    }
}