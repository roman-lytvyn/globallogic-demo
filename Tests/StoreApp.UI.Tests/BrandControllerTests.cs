using System;
using System.Threading.Tasks;
using DeepEqual.Syntax;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using StoreApp.Domain;
using StoreApp.UI.Controllers;
using StoreApp.UI.Models;

namespace StoreApp.UI.Tests
{
    public class BrandControllerTests
    {
        private static BrandsController CreateBrandsController(params Brand[] brands)
        {
            var dbContext = Setup.CreateDbContext();
            
            dbContext.AddRange(brands);
            dbContext.SaveChanges();

            return new BrandsController(Setup.Brands.CreateBrandRepository(dbContext),
                Setup.Brands.CreateBrandQuantityRepository(dbContext));
        }
        [Test]
        public async Task when_CreateBrand_then_should_return_created_brand()
        {
            // arrange
            var brand = Setup.Brands.CreateBrandDto(0, name: "some name", quantity: new[]
            {
                Setup.Brands.CreateQuantityHistoryDto(0, 1, new DateTime(2020, 7, 25, 13, 8, 0)),
                Setup.Brands.CreateQuantityHistoryDto(0, 2, new DateTime(2020, 7, 25, 13, 9, 0))
            });
            var controller = CreateBrandsController();
            // act
            var result = await controller.CreateBrand(brand);
            // assert
            brand.Id = 1;
            brand.QuantityHistory[0].Id = 1;
            brand.QuantityHistory[1].Id = 2;
            
            result.Value.ShouldDeepEqual(brand);
        }
        
        [Test]
        public async Task when_CreateBrand_with_nullable_brand_then_should_return_BadRequest()
        {
            // arrange
            var controller = CreateBrandsController();
            // act
            var result = await controller.CreateBrand(null);
            // assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestResult>());
        }
        
        [Test]
        public async Task when_UpdateBrand_and_brand_not_found_then_should_return_NotFoundResult()
        {
            // arrange
            var controller = CreateBrandsController();
            // act
            var result = await controller.UpdateBrand(1,null);
            // assert
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }
        
        [Test]
        public async Task when_UpdateBrand_with_id_not_equal_id_from_query_then_should_return_BadRequest()
        {
            // arrange
            var brand = Setup.Brands.CreateBrand(1);
            var controller = CreateBrandsController(brand);
            // act
            var result = await controller.UpdateBrand(1, Setup.Brands.CreateBrandDto(2));
            // assert
            Assert.That(result, Is.InstanceOf<BadRequestResult>());
        }
        
        [Test]
        public async Task when_UpdateBrand_then_should_return_NoContentResult()
        {
            // arrange
            var brand = Setup.Brands.CreateBrand(1, name: "some name", quantity: new[]
            {
                Setup.Brands.CreateBrandQuantity(2, 1, new DateTime(2020, 7, 25, 13, 8, 0)),
                Setup.Brands.CreateBrandQuantity(3, 2, new DateTime(2020, 7, 25, 13, 9, 0))
            });
            var controller = CreateBrandsController(brand);
            // act
            var result = await controller.UpdateBrand(1, Setup.Brands.ToBrandDto(brand));
            // assert
            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }
        
        [Test]
        public async Task when_GetSumOfInventoryForAllBrands()
        {
            // arrange
            var brand1 = Setup.Brands.CreateBrand(1, name: "nike", quantity: new[]
            {
                Setup.Brands.CreateBrandQuantity(0, 1, new DateTime(2020, 7, 25, 13, 8, 0)),
                Setup.Brands.CreateBrandQuantity(0, 2, new DateTime(2020, 7, 25, 13, 9, 0))
            });
            var brand2 = Setup.Brands.CreateBrand(2, name: "polo", quantity: new[]
            {
                Setup.Brands.CreateBrandQuantity(0, 3, new DateTime(2020, 7, 25, 13, 8, 0)),
                Setup.Brands.CreateBrandQuantity(0, 4, new DateTime(2020, 7, 25, 13, 9, 0))
            });
            var controller = CreateBrandsController(brand1, brand2);
            // act
            var result = await controller.Get(null, null, null);
            // assert
            var list = new InventoryBrandsDto
            {
                TotalCount = 2,
                Items = new[] {Setup.Brands.ToInventoryBrandDto(brand1), Setup.Brands.ToInventoryBrandDto(brand2)}
            };

            result.Value.ShouldDeepEqual(list);
        }
        
        [Test]
        public async Task when_GetBrandById_then_should_return_brand_with_quantity_history()
        {
            // arrange
            var brand = Setup.Brands.CreateBrand(1, name: "some name", quantity: new[]
            {
                Setup.Brands.CreateBrandQuantity(1, 1, new DateTime(2020, 7, 25, 13, 8, 0)),
                Setup.Brands.CreateBrandQuantity(2, 2, new DateTime(2020, 7, 25, 13, 9, 0))
            });
            var controller = CreateBrandsController(brand);
            // act
            var result = await controller.GetBrand(1);
            // assert
            Setup.Brands.ToBrand(result.Value).ShouldDeepEqual(brand);
        }
        
        [Test]
        public async Task when_DeleteBrand_and_brand_not_found_then_should_return_NotFound()
        {
            // arrange
            var controller = CreateBrandsController(Setup.Brands.CreateBrand(1), Setup.Brands.CreateBrand(2));
            // act
            var result = await controller.DeleteBrand(3);
            // assert
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }
        
        [Test]
        public async Task when_DeleteBrand_then_should_return_NoContent()
        {
            // arrange
            var deletedBrand = Setup.Brands.CreateBrand(2);
            var controller = CreateBrandsController(Setup.Brands.CreateBrand(1), deletedBrand);
            // act
            var result = await controller.DeleteBrand(1);
            // assert
            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }
    }
}