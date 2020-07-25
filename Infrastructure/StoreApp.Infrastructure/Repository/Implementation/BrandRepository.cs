#nullable enable
using System.Linq;
using StoreApp.Domain;

namespace StoreApp.Infrastructure.Repository.Implementation
{
    /// <inheritdoc cref="IBrandRepository"/>
    public class BrandRepository : Repository<Brand, int>, IBrandRepository
    {
        public BrandRepository(ApplicationContext dbContext) : base(dbContext)
        {
        }

        public PaginatedList<InventoryBrand> GetSumOfInventoryForAllBrands(string? orderBy = null, int? pageIndex = null, int? pageSize = null)
        {
            var filteredBrands = this.GetAll().Select(x => new InventoryBrand
            {
                Id = x.Id,
                Name = x.Name,
                Quantity = x.QuantityHistory.Sum(_ => _.Quantity)
            });
            
            return PaginatedList<InventoryBrand>.Create(filteredBrands, orderBy, pageIndex, pageSize);
        }
    }
}