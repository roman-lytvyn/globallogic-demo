using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using StoreApp.Domain;
using StoreApp.Infrastructure.Repository.Implementation;

namespace StoreApp.Infrastructure.Tests
{
    public class BrandRepositoryTests
    {
        private BrandRepository CreateBrandRepository(params Brand[] brands)
        {
            var options = new DbContextOptionsBuilder<ApplicationContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            
            var dbContext = new ApplicationContext(options);
            
            dbContext.AddRange(brands);
            dbContext.SaveChanges();
            
            return new BrandRepository(dbContext);
        }
        private static Brand CreateBrand(int id, string name, params BrandQuantity[] quantity)
            => new Brand{ Id = id, Name = name, QuantityHistory = quantity};

        private static BrandQuantity CreateBrandQuantity(int id, int quantity, DateTime timeReceived)
            => new BrandQuantity {Id = id, Quantity = quantity, TimeReceived = timeReceived};

        private static InventoryBrand CreateInventoryBrand(int id, string name, int quantity)
            => new InventoryBrand {Id = id, Name = name, Quantity = quantity};

        private static InventoryBrand ToInventoryBrand(Brand brand)
            => CreateInventoryBrand(brand.Id, brand.Name, brand.QuantityHistory.Sum(x => x.Quantity));

        [Test]
        public async Task when_GetSumOfInventoryForAllBrands_ordered_by_desc_name_then_should_return_brands_ordered_by_desc_name()
        {
            // arrange
            var a1 = CreateBrand(1, "a");
            var b2 = CreateBrand(2, "b");
            var brands = new[] {a1, b2};
            var repository = CreateBrandRepository(brands);
            // act
            var orderedList = await repository.GetSumOfInventoryForAllBrandsAsync("name desc");
            // assert
            Assert.That(orderedList.TotalCount, Is.EqualTo(2));
            Assert.That(orderedList.Items, Is.EqualTo(new[] {ToInventoryBrand(b2), ToInventoryBrand(a1)}));
        }
        
        [Test]
        public async Task when_GetSumOfInventoryForAllBrands_with_pageIndex_2_and_pageSize_2_then_should_return_paged_brands()
        {
            // arrange
            var page1Brand1 = CreateBrand(1, "a");
            var page1Brand2 = CreateBrand(2, "b");
            var page2Brand1 = CreateBrand(3, "c");
            var page2Brand2 = CreateBrand(4, "d");

            var brands = new[] {page1Brand1, page1Brand2, page2Brand1, page2Brand2};
            var repository = CreateBrandRepository(brands);
            // act
            var orderedList = await repository.GetSumOfInventoryForAllBrandsAsync(null, 2, 2);
            // assert
            Assert.That(orderedList.TotalCount, Is.EqualTo(4));
            Assert.That(orderedList.Items,
                Is.EqualTo(new[] {ToInventoryBrand(page2Brand1), ToInventoryBrand(page2Brand2)}));
        }
        
        [Test]
        public async Task when_GetSumOfInventoryForAllBrands_with_paging_and_sorting_then_should_return_paged_and_sorted_brands()
        {
            // arrange
            var page1Brand1 = CreateBrand(1, "a");
            var page1Brand2 = CreateBrand(2, "b");
            var page2Brand1 = CreateBrand(3, "c");
            var page2Brand2 = CreateBrand(4, "d");

            var brands = new[] {page1Brand1, page1Brand2, page2Brand1, page2Brand2};
            var repository = CreateBrandRepository(brands);
            // act
            var orderedList = await repository.GetSumOfInventoryForAllBrandsAsync("name desc", 2, 2);
            // assert
            Assert.That(orderedList.TotalCount, Is.EqualTo(4));
            Assert.That(orderedList.Items,
                Is.EqualTo(new[] {ToInventoryBrand(page1Brand2), ToInventoryBrand(page1Brand1)}));
        }
        
        [Test]
        public async Task when_GetSumOfInventoryForAllBrands_with_pageSize_equals_2_then_should_return_first_2_brands()
        {
            // arrange
            var a = CreateBrand(1, "a");
            var b = CreateBrand(2, "b");
            var c = CreateBrand(3, "c");

            var brands = new[] {a, b, c};
            var repository = CreateBrandRepository(brands);
            // act
            var orderedList = await repository.GetSumOfInventoryForAllBrandsAsync(pageSize: 2);
            // assert
            Assert.That(orderedList.TotalCount, Is.EqualTo(3));
            Assert.That(orderedList.Items,
                Is.EqualTo(new[] {ToInventoryBrand(a), ToInventoryBrand(b)}));
        }
        
        [Test]
        public async Task when_GetSumOfInventoryForAllBrands_without_paging_and_sorting_then_should_return_all_brands()
        {
            // arrange
            var a = CreateBrand(1, "a");
            var b = CreateBrand(2, "b");
            var c = CreateBrand(3, "c");

            var brands = new[] {a, b, c};
            var repository = CreateBrandRepository(brands);
            // act
            var orderedList = await repository.GetSumOfInventoryForAllBrandsAsync();
            // assert
            Assert.That(orderedList.TotalCount, Is.EqualTo(3));
            Assert.That(orderedList.Items,
                Is.EqualTo(new[] {ToInventoryBrand(a), ToInventoryBrand(b), ToInventoryBrand(c)}));
        }
    }
}