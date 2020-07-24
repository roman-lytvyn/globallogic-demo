using StoreApp.Domain;

namespace StoreApp.Infrastructure.Repository.Implementation
{
    /// <inheritdoc cref="IBrandQuantityRepository"/>
    public class BrandQuantityRepository : Repository<BrandQuantity, int>, IBrandQuantityRepository
    {
        public BrandQuantityRepository(ApplicationContext dbContext) : base(dbContext)
        {
        }
    }
}