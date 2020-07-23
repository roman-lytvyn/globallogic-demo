using System;
using System.Collections.Generic;
using StoreApp.Domain;

namespace StoreApp.Infrastructure.Repository.Implementation
{
    /// <summary>
    /// <typeparamref name="Brand"/> repository for CRUD operations
    /// </summary>
    public class BrandRepository : Repository<Brand, int>, IBrandRepository
    {
        public BrandRepository(ApplicationContext dbContext) : base(dbContext)
        {
        }

        public IEnumerable<Brand> GetSumOfInventory()
        {
            throw new NotImplementedException();
        }
    }
}