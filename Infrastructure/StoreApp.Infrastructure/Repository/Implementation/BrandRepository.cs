using System;
using System.Collections.Generic;
using StoreApp.Domain;

namespace StoreApp.Infrastructure.Repository.Implementation
{
    /// <inheritdoc cref="IBrandRepository"/>
    public class BrandRepository : Repository<Brand, int>, IBrandRepository
    {
        public BrandRepository(ApplicationContext dbContext) : base(dbContext)
        {
        }
    }
}