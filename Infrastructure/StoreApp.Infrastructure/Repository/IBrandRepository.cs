#nullable enable
using System.Threading.Tasks;
using StoreApp.Domain;

namespace StoreApp.Infrastructure.Repository
{
    /// <summary>
    /// Brand repository
    /// </summary>
    public interface IBrandRepository : IRepository<Brand, int>
    {
        /// <summary>
        /// Get sum of inventory for all brands
        /// </summary>
        /// <param name="orderBy">String with field name and sort direction. Example: "name desc"</param>
        /// <param name="pageIndex">Current page number</param>
        /// <param name="pageSize">Size of page</param>
        /// <returns>Returns sorted and paged list of items</returns>
        Task<PaginatedList<InventoryBrand>> GetSumOfInventoryForAllBrandsAsync(string? orderBy = null, int? pageIndex = null, int? pageSize = null);
    }
}