#nullable enable
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StoreApp.Domain;

namespace StoreApp.Infrastructure.Repository.Implementation
{
    /// <inheritdoc cref="IBrandRepository"/>
    public class BrandRepository : Repository<Brand, int>, IBrandRepository
    {
        public BrandRepository(ApplicationContext dbContext) : base(dbContext)
        {
        }

        public async Task<PaginatedList<InventoryBrand>> GetSumOfInventoryForAllBrandsAsync(string? orderBy = null,
            int? pageIndex = null, int? pageSize = null)
        {
            var allBrands = this.GetAll();
            return new PaginatedList<InventoryBrand>
            {
                TotalCount = await allBrands.CountAsync(),
                Items = await allBrands.Select(x => new InventoryBrand
                {
                    Id = x.Id,
                    Name = x.Name,
                    Quantity = x.QuantityHistory.Sum(_ => _.Quantity)
                }).PagedAndOrderedQuery(orderBy ?? "", pageIndex ?? 1, pageSize ?? 20).ToArrayAsync()
            };
        }
    }
}