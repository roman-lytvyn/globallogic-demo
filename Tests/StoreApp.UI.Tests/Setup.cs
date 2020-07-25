using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using StoreApp.Domain;
using StoreApp.Infrastructure.Repository;
using StoreApp.Infrastructure.Repository.Implementation;
using StoreApp.UI.Models;

namespace StoreApp.UI.Tests
{
    public static class Setup
    {
        public static BrandsHelper Brands { get; } = new BrandsHelper();
        
        public class BrandsHelper
        {
            public IBrandRepository CreateBrandRepository(ApplicationContext dbContext) =>
                new BrandRepository(dbContext ?? CreateDbContext());

            public IBrandQuantityRepository CreateBrandQuantityRepository(ApplicationContext dbContext) =>
                new BrandQuantityRepository(dbContext ?? Setup.CreateDbContext());
            
            public Brand CreateBrand(int id = 0, string name = null, params BrandQuantity[] quantity)
                => new Brand{ Id = id, Name = name ?? Guid.NewGuid().ToString(), QuantityHistory = quantity};

            public BrandQuantity CreateBrandQuantity(int id, int quantity, DateTime timeReceived)
                => new BrandQuantity {Id = id, Quantity = quantity, TimeReceived = timeReceived};

            public InventoryBrandDto CreateInventoryBrandDto(int id, string name, int quantity)
                => new InventoryBrandDto {Id = id, Name = name, Quantity = quantity};

            public InventoryBrandDto ToInventoryBrandDto(Brand brand)
                => CreateInventoryBrandDto(brand.Id, brand.Name, brand.QuantityHistory.Sum(x => x.Quantity));

            public Brand ToBrand(BrandDto brand)
                => CreateBrand(brand.Id, brand.Name,
                    brand.QuantityHistory.Select(x => CreateBrandQuantity(x.Id, x.Quantity, x.TimeReceived)).ToArray());
            public BrandDto CreateBrandDto(int id = 0, string name = null, params QuantityHistoryDto[] quantity)
                => new BrandDto{ Id = id, Name = name ?? Guid.NewGuid().ToString(), QuantityHistory = quantity};
            
            public QuantityHistoryDto CreateQuantityHistoryDto(int id, int quantity, DateTime timeReceived)
                => new QuantityHistoryDto {Id = id, Quantity = quantity, TimeReceived = timeReceived};

            public BrandDto ToBrandDto(Brand brand)
                => CreateBrandDto(brand.Id, brand.Name,
                    brand.QuantityHistory.Select(x => CreateQuantityHistoryDto(x.Id, x.Quantity, x.TimeReceived)).ToArray());
        }

        public static ApplicationContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            
            return new ApplicationContext(options);
        }
    }
}